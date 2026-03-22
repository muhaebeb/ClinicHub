using System.ComponentModel.DataAnnotations;

namespace ClinicHub.Models;

public class User
{
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? Phone { get; set; }

    /// <summary>
    /// Роль в системе: Patient, Admin
    /// </summary>
    [Required, MaxLength(50)]
    public string Role { get; set; } = "Patient";

    // 1 User -> many Appointments
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
