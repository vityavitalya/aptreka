using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacyApp.Data;
using PharmacyApp.Models;

namespace PharmacyApp.Controllers;

[ApiController]
[Route("api/reports")]
public class ReportsController : ControllerBase
{
    private readonly PharmacyDbContext _db;

    public ReportsController(PharmacyDbContext db)
    {
        _db = db;
    }

    // GET: api/reports/summary
    [HttpGet("summary")]
    public async Task<ActionResult<SummaryReportDto>> GetSummary()
    {
        var totalMedicines = await _db.Medicines.CountAsync();
        var batches = await _db.Batches.Include(b => b.Medicine).ToListAsync();

        int totalUnits = 0;
        decimal totalValue = 0m;
        int expiringCount = 0;
        int expiredCount = 0;
        decimal expiredValue = 0m;

        foreach (var b in batches)
        {
            if (b.Medicine == null) continue;
            var (_, code, _) = BatchesController.EvaluateExpiry(b.ExpiryDate);
            decimal cost = b.Quantity * b.Medicine.Price;

            totalUnits += b.Quantity;
            totalValue += cost;

            if (code == "expiring")
                expiringCount++;
            else if (code == "expired")
            {
                expiredCount++;
                expiredValue += cost;
            }
        }

        return Ok(new SummaryReportDto
        {
            TotalMedicines = totalMedicines,
            TotalBatches = batches.Count,
            TotalUnits = totalUnits,
            TotalValue = totalValue,
            ExpiringCount = expiringCount,
            ExpiredCount = expiredCount,
            ExpiredValue = expiredValue
        });
    }

    // GET: api/reports/export-csv
    [HttpGet("export-csv")]
    public async Task<IActionResult> ExportCsv()
    {
        var batches = await _db.Batches
            .Include(b => b.Medicine)
            .OrderBy(b => b.ExpiryDate)
            .ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("Наименование;Форма выпуска;Дозировка;Производитель;Серия;Остаток (уп.);Цена (руб.);Сумма (руб.);Годен до;Осталось дней;Статус");

        foreach (var b in batches)
        {
            if (b.Medicine == null) continue;
            var (daysLeft, _, label) = BatchesController.EvaluateExpiry(b.ExpiryDate);
            decimal cost = b.Quantity * b.Medicine.Price;

            sb.AppendLine(string.Join(";",
                EscapeCsv(b.Medicine.Name),
                EscapeCsv(b.Medicine.Form),
                EscapeCsv(b.Medicine.Dosage),
                EscapeCsv(b.Medicine.Manufacturer),
                EscapeCsv(b.BatchNumber),
                b.Quantity,
                b.Medicine.Price.ToString("F2"),
                cost.ToString("F2"),
                b.ExpiryDate.ToString("dd.MM.yyyy"),
                daysLeft,
                EscapeCsv(label)
            ));
        }

        var preamble = Encoding.UTF8.GetPreamble();
        var body = Encoding.UTF8.GetBytes(sb.ToString());
        var bytes = preamble.Concat(body).ToArray();

        string fileName = $"vedomost_apteka_{DateTime.Today:yyyy-MM-dd}.csv";
        return File(bytes, "text/csv; charset=utf-8", fileName);
    }

    private static string EscapeCsv(string value)
    {
        return $"\"{value.Replace("\"", "\"\"")}\"";
    }
}
