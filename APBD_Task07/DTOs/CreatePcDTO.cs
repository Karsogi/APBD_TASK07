using System.ComponentModel.DataAnnotations;

namespace APBD_Task07.DTOs;

public class CreatePcDTO
{
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = null!;

    public double Weight { get; set; }

    public int Warranty { get; set; }

    public DateTime CreatedAt { get; set; }

    public int Stock { get; set; }
}