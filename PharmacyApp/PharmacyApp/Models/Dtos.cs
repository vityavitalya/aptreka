using System.ComponentModel.DataAnnotations;

namespace PharmacyApp.Models;

public class MedicineDto
{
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

    [Range(0.01, 1000000, ErrorMessage = "Цена должна быть больше нуля")]
    public decimal Price { get; set; }
}

public class BatchCreateDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Выберите препарат из справочника")]
    public int MedicineId { get; set; }

    [Required(ErrorMessage = "Укажите номер серии (партии)")]
    [MaxLength(50)]
    public string BatchNumber { get; set; } = string.Empty;

    [Range(1, 100000, ErrorMessage = "Количество упаковок должно быть больше нуля")]
    public int Quantity { get; set; }

    [Required(ErrorMessage = "Укажите срок годности")]
    public DateTime ExpiryDate { get; set; }

    public DateTime? ArrivalDate { get; set; }
}

public class SellBatchDto
{
    [Range(1, 100000, ErrorMessage = "Количество для отпуска должно быть не менее 1")]
    public int Quantity { get; set; }
}

public class BatchViewDto
{
    public int Id { get; set; }
    public int MedicineId { get; set; }
    public string MedicineName { get; set; } = string.Empty;
    public string Form { get; set; } = string.Empty;
    public string Dosage { get; set; } = string.Empty;
    public string Manufacturer { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string BatchNumber { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string ExpiryDate { get; set; } = string.Empty;
    public string ArrivalDate { get; set; } = string.Empty;
    public int DaysLeft { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public string StatusLabel { get; set; } = string.Empty;
    public decimal TotalCost { get; set; }
}

public class SummaryReportDto
{
    public int TotalMedicines { get; set; }
    public int TotalBatches { get; set; }
    public int TotalUnits { get; set; }
    public decimal TotalValue { get; set; }
    public int ExpiringCount { get; set; }
    public int ExpiredCount { get; set; }
    public decimal ExpiredValue { get; set; }
}
