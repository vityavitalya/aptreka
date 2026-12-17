using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmacyApp.Models;

public class Medicine
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Укажите наименование препарата")]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажите лекарственную форму")]
    [MaxLength(50)]
    public string Form { get; set; } = string.Empty;

    [MaxLength(50)]
    public string Dosage { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Manufacturer { get; set; } = string.Empty;

    [Column(TypeName = "decimal(10,2)")]
    [Range(0.01, 1000000, ErrorMessage = "Цена должна быть больше 0")]
    public decimal Price { get; set; }

    public List<Batch> Batches { get; set; } = new();
}
