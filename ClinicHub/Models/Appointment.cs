using System.ComponentModel.DataAnnotations;

namespace ClinicHub.Models;

public class Appointment
{
    public int Id { get; set; }

    /// <summary>
    /// Дата и время приёма
    /// </summary>
    [Required]
    public DateTime AppointmentDate { get; set; }

    /// <summary>
    /// Статус записи: Booked, Paid, Completed, Cancelled
    /// </summary>
    [Required, MaxLength(50)]
    public string Status { get; set; } = "Booked";

    /// <summary>
    /// Сумма платежа (руб.)
    /// </summary>
    [Range(0, double.MaxValue)]
    public decimal PaymentAmount { get; set; }

    /// <summary>
    /// Удержанная комиссия платформы (5%)
    /// </summary>
    [Range(0, double.MaxValue)]
    public decimal CommissionAmount { get; set; }

    // FK -> User (many Appointments -> 1 User)
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    // FK -> Doctor (many Appointments -> 1 Doctor)
    public int DoctorId { get; set; }
    public Doctor Doctor { get; set; } = null!;
}
