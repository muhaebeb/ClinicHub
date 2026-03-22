using System.ComponentModel.DataAnnotations;

namespace ClinicHub.Models;

public class Clinic
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(500)]
    public string Address { get; set; } = string.Empty;

    /// <summary>
    /// Рейтинг клиники (0.0 – 5.0)
    /// </summary>
    [Range(0, 5)]
    public double Rating { get; set; }

    /// <summary>
    /// Тарифный план: Free, Standard (1990 руб.), Premium (4990 руб.)
    /// </summary>
    [Required, MaxLength(50)]
    public string TariffPlan { get; set; } = "Free";

    // 1 Clinic -> many Doctors
    public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
}
