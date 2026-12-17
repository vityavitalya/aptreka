using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacyApp.Data;
using PharmacyApp.Models;

namespace PharmacyApp.Controllers;

[ApiController]
[Route("api/medicines")]
public class MedicinesController : ControllerBase
{
    private readonly PharmacyDbContext _db;

    public MedicinesController(PharmacyDbContext db)
    {
        _db = db;
    }

    // GET: api/medicines?search=нурофен
    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> GetMedicines([FromQuery] string? search)
    {
        var query = _db.Medicines
            .Include(m => m.Batches)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(m =>
                m.Name.ToLower().Contains(term) ||
                m.Manufacturer.ToLower().Contains(term) ||
                m.Form.ToLower().Contains(term));
        }

        var list = await query
            .OrderBy(m => m.Name)
            .Select(m => new
            {
                m.Id,
                m.Name,
                m.Form,
                m.Dosage,
                m.Manufacturer,
                m.Price,
                TotalStock = m.Batches.Sum(b => b.Quantity),
                BatchesCount = m.Batches.Count
            })
            .ToListAsync();

        return Ok(list);
    }

    // GET: api/medicines/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Medicine>> GetMedicine(int id)
    {
        var med = await _db.Medicines.FindAsync(id);
        if (med == null)
            return NotFound(new { message = "Препарат не найден" });

        return Ok(med);
    }

    // POST: api/medicines
    [HttpPost]
    public async Task<ActionResult<Medicine>> CreateMedicine([FromBody] MedicineDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var medicine = new Medicine
        {
            Name = dto.Name.Trim(),
            Form = dto.Form.Trim(),
            Dosage = dto.Dosage.Trim(),
            Manufacturer = dto.Manufacturer.Trim(),
            Price = dto.Price
        };

        _db.Medicines.Add(medicine);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetMedicine), new { id = medicine.Id }, medicine);
    }

    // PUT: api/medicines/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateMedicine(int id, [FromBody] MedicineDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var medicine = await _db.Medicines.FindAsync(id);
        if (medicine == null)
            return NotFound(new { message = "Препарат не найден" });

        medicine.Name = dto.Name.Trim();
        medicine.Form = dto.Form.Trim();
        medicine.Dosage = dto.Dosage.Trim();
        medicine.Manufacturer = dto.Manufacturer.Trim();
        medicine.Price = dto.Price;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/medicines/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteMedicine(int id)
    {
        var medicine = await _db.Medicines
            .Include(m => m.Batches)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (medicine == null)
            return NotFound(new { message = "Препарат не найден" });

        if (medicine.Batches.Any())
            return BadRequest(new { message = "Нельзя удалить препарат: на складе числятся активные партии" });

        _db.Medicines.Remove(medicine);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
