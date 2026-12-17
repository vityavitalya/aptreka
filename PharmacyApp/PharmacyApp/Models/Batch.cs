using System.ComponentModel.DataAnnotations;

namespace PharmacyApp.Models;

public class Batch
{
    public int Id { get; set; }

    public int MedicineId { get; set; }

    public Medicine? Medicine { get; set; }

    [Required(ErrorMessage = "Укажите номер серии (партии)")]
    [MaxLength(50)]
    public string BatchNumber { get; set; } = string.Empty;

    [Range(0, 100000, ErrorMessage = "Количество не может быть отрицательным")]
    public int Quantity { get; set; }

    public DateTime ExpiryDate { get; set; }

    public DateTime ArrivalDate { get; set; } = DateTime.Today;
}
