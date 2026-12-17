using Microsoft.EntityFrameworkCore;
using PharmacyApp.Models;

namespace PharmacyApp.Data;

public class PharmacyDbContext : DbContext
{
    public PharmacyDbContext(DbContextOptions<PharmacyDbContext> options)
        : base(options)
    {
    }

    public DbSet<Medicine> Medicines => Set<Medicine>();
    public DbSet<Batch> Batches => Set<Batch>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Batch>()
            .HasOne(b => b.Medicine)
            .WithMany(m => m.Batches)
            .HasForeignKey(b => b.MedicineId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    public static void SeedData(PharmacyDbContext db)
    {
        if (db.Medicines.Any())
            return;

        var medicines = new List<Medicine>
        {
            new() { Name = "Амоксициллин", Form = "Капсулы", Dosage = "500 мг №20", Manufacturer = "Хемофарм", Price = 245.00m },
            new() { Name = "Нурофен", Form = "Таблетки", Dosage = "200 мг №20", Manufacturer = "Рекитт Бенкизер", Price = 198.50m },
            new() { Name = "Парацетамол", Form = "Таблетки", Dosage = "500 мг №20", Manufacturer = "Фармстандарт", Price = 42.00m },
            new() { Name = "Супрастин", Form = "Таблетки", Dosage = "25 мг №20", Manufacturer = "Эгис", Price = 165.00m },
            new() { Name = "Омепразол", Form = "Капсулы", Dosage = "20 мг №30", Manufacturer = "Озон", Price = 89.00m },
            new() { Name = "Мирамистин", Form = "Раствор", Dosage = "0.01% 150 мл", Manufacturer = "Инфамед", Price = 430.00m },
            new() { Name = "Азитромицин", Form = "Таблетки", Dosage = "500 мг №3", Manufacturer = "Вертекс", Price = 215.00m },
            new() { Name = "Панкреатин", Form = "Таблетки", Dosage = "25 ЕД №60", Manufacturer = "Биосинтез", Price = 112.00m }
        };

        db.Medicines.AddRange(medicines);
        db.SaveChanges();

        var today = DateTime.Today;
        var batches = new List<Batch>
        {
            new() { MedicineId = medicines[0].Id, BatchNumber = "S-402", Quantity = 18, ExpiryDate = today.AddDays(-6), ArrivalDate = today.AddDays(-180) },
            new() { MedicineId = medicines[1].Id, BatchNumber = "N-118", Quantity = 45, ExpiryDate = today.AddDays(12), ArrivalDate = today.AddDays(-95) },
            new() { MedicineId = medicines[3].Id, BatchNumber = "C-310", Quantity = 34, ExpiryDate = today.AddDays(24), ArrivalDate = today.AddDays(-70) },
            new() { MedicineId = medicines[2].Id, BatchNumber = "P-904", Quantity = 120, ExpiryDate = today.AddDays(380), ArrivalDate = today.AddDays(-15) },
            new() { MedicineId = medicines[4].Id, BatchNumber = "O-512", Quantity = 95, ExpiryDate = today.AddDays(290), ArrivalDate = today.AddDays(-20) },
            new() { MedicineId = medicines[5].Id, BatchNumber = "M-771", Quantity = 32, ExpiryDate = today.AddDays(510), ArrivalDate = today.AddDays(-10) },
            new() { MedicineId = medicines[6].Id, BatchNumber = "A-109", Quantity = 28, ExpiryDate = today.AddDays(195), ArrivalDate = today.AddDays(-30) },
            new() { MedicineId = medicines[7].Id, BatchNumber = "K-654", Quantity = 60, ExpiryDate = today.AddDays(410), ArrivalDate = today.AddDays(-12) },
            new() { MedicineId = medicines[1].Id, BatchNumber = "N-209", Quantity = 70, ExpiryDate = today.AddDays(450), ArrivalDate = today.AddDays(-5) }
        };

        db.Batches.AddRange(batches);
        db.SaveChanges();
    }
}
