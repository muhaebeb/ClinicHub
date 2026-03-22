using System.ComponentModel.DataAnnotations;

namespace ClinicHub.Models;

public class Doctor
{
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Specialization { get; set; } = string.Empty;

    /// <summary>
    /// Стаж работы (в годах)
    /// </summary>
    [Range(0, 100)]
    public int ExperienceYears { get; set; }

    /// <summary>
    /// Стоимость приёма (руб.)
    /// </summary>
    [Range(0, double.MaxValue)]
    public decimal AppointmentPrice { get; set; }

    // FK -> Clinic (many Doctors -> 1 Clinic)
    public int ClinicId { get; set; }
    public Clinic Clinic { get; set; } = null!;

    // 1 Doctor -> many Appointments
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
