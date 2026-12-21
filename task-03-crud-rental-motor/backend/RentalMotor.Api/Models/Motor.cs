using System.ComponentModel.DataAnnotations;

namespace RentalMotor.Api.Models;

public sealed class Motor
{
    public int Id { get; init; }
    public string NoPolisi { get; init; } = string.Empty;
    public string Merek { get; init; } = string.Empty;
    public string Tipe { get; init; } = string.Empty;
    public int Tahun { get; init; }
    public string Warna { get; init; } = string.Empty;
    public decimal TarifSewa { get; init; }
    public string Status { get; init; } = "Tersedia";
    public DateTime CreatedAt { get; init; }
}

public class MotorRequest
{
    [Required, StringLength(15), RegularExpression(@".*\S.*")]
    public string NoPolisi { get; set; } = string.Empty;

    [Required, StringLength(50), RegularExpression(@".*\S.*")]
    public string Merek { get; set; } = string.Empty;

    [Required, StringLength(50), RegularExpression(@".*\S.*")]
    public string Tipe { get; set; } = string.Empty;

    [Range(1, 9999)]
    public int Tahun { get; set; }

    [Required, StringLength(30), RegularExpression(@".*\S.*")]
    public string Warna { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "9999999999999999.99")]
    public decimal TarifSewa { get; set; }

    [StringLength(20)]
    public string? Status { get; set; }
}

public sealed class CreateMotorRequest : MotorRequest
{
}

public sealed class UpdateMotorRequest : MotorRequest
{
}
