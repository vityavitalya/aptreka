using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacyApp.Data;
using PharmacyApp.Models;

namespace PharmacyApp.Controllers;

[ApiController]
[Route("api/batches")]
public class BatchesController : ControllerBase
{
    private readonly PharmacyDbContext _db;

    public BatchesController(PharmacyDbContext db)
    {
        _db = db;
    }

    public static (int daysLeft, string code, string label) EvaluateExpiry(DateTime expiryDate)
    {
        var today = DateTime.Today;
        int daysLeft = (expiryDate.Date - today).Days;

        if (daysLeft <= 0)
            return (daysLeft, "expired", "Просрочено");
        if (daysLeft <= 30)
            return (daysLeft, "expiring", "Истекает скоро");

        return (daysLeft, "ok", "В норме");
    }

    // GET: api/batches?search=S-402&status=expired
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BatchViewDto>>> GetBatches(
        [FromQuery] string? search,
        [FromQuery] string? status)
    {
        var batches = await _db.Batches
            .Include(b => b.Medicine)
            .ToListAsync();

        var result = batches
            .Where(b => b.Medicine != null)
            .Select(b =>
            {
                var (daysLeft, code, label) = EvaluateExpiry(b.ExpiryDate);
                return new BatchViewDto
                {
                    Id = b.Id,
                    MedicineId = b.MedicineId,
                    MedicineName = b.Medicine!.Name,
                    Form = b.Medicine.Form,
                    Dosage = b.Medicine.Dosage,
                    Manufacturer = b.Medicine.Manufacturer,
                    Price = b.Medicine.Price,
                    BatchNumber = b.BatchNumber,
                    Quantity = b.Quantity,
                    ExpiryDate = b.ExpiryDate.ToString("yyyy-MM-dd"),
                    ArrivalDate = b.ArrivalDate.ToString("yyyy-MM-dd"),
                    DaysLeft = daysLeft,
                    StatusCode = code,
                    StatusLabel = label,
                    TotalCost = b.Quantity * b.Medicine.Price
                };
            })
            .AsEnumerable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            result = result.Where(x =>
                x.MedicineName.ToLower().Contains(term) ||
                x.Manufacturer.ToLower().Contains(term) ||
                x.BatchNumber.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(status) && status != "all")
        {
            result = result.Where(x => x.StatusCode == status);
        }

        // Сортировка по принципу FEFO (первым истекает - первым отпускается)
        return Ok(result.OrderBy(x => x.DaysLeft).ToList());
    }

    // POST: api/batches (регистрация прихода партии)
    [HttpPost]
    public async Task<ActionResult<Batch>> CreateBatch([FromBody] BatchCreateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var medicine = await _db.Medicines.FindAsync(dto.MedicineId);
        if (medicine == null)
            return BadRequest(new { message = "Указанный препарат не найден в справочнике" });

        var batch = new Batch
        {
            MedicineId = dto.MedicineId,
            BatchNumber = dto.BatchNumber.Trim(),
            Quantity = dto.Quantity,
            ExpiryDate = dto.ExpiryDate.Date,
            ArrivalDate = (dto.ArrivalDate ?? DateTime.Today).Date
        };

        _db.Batches.Add(batch);
        await _db.SaveChangesAsync();

        return Ok(batch);
    }

    // POST: api/batches/5/sell (отпуск / продажа упаковок)
    [HttpPost("{id:int}/sell")]
    public async Task<IActionResult> SellBatch(int id, [FromBody] SellBatchDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var batch = await _db.Batches.FindAsync(id);
        if (batch == null)
            return NotFound(new { message = "Партия не найдена" });

        var (daysLeft, _, _) = EvaluateExpiry(batch.ExpiryDate);
        if (daysLeft <= 0)
            return BadRequest(new { message = "Отпуск запрещен: срок годности данной партии истек" });

        if (dto.Quantity > batch.Quantity)
            return BadRequest(new { message = $"Недостаточный остаток в партии (доступно: {batch.Quantity} уп.)" });

        batch.Quantity -= dto.Quantity;
        if (batch.Quantity == 0)
            _db.Batches.Remove(batch);

        await _db.SaveChangesAsync();
        return Ok(new { message = "Отпуск препарата успешно оформлен" });
    }

    // DELETE: api/batches/5 (списание партии)
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> WriteOffBatch(int id)
    {
        var batch = await _db.Batches.FindAsync(id);
        if (batch == null)
            return NotFound(new { message = "Партия не найдена" });

        _db.Batches.Remove(batch);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
