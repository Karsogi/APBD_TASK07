using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APBD_Task07.Models;

public class Component
{
    [Key]
    [MaxLength(10)]
    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    [MaxLength(300)]
    public string? Description { get; set; }

    [ForeignKey(nameof(ComponentManufacturer))]
    public int ComponentManufacturerId { get; set; }

    public ComponentManufacturer ComponentManufacturer { get; set; } = null!;

    [ForeignKey(nameof(ComponentType))]
    public int ComponentTypeId { get; set; }

    public ComponentType ComponentType { get; set; } = null!;

    public ICollection<PcComponent> PcComponents { get; set; } = new List<PcComponent>();
}