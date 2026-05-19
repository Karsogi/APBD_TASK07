using System.ComponentModel.DataAnnotations;

namespace APBD_Task07.Models;
using System.ComponentModel.DataAnnotations.Schema;

public class PcComponent
{
    public int PcId { get; set; }

    public Pc Pc { get; set; } = null!;

    //?
    [ForeignKey(nameof(Component))]
    [MaxLength(10)]
    public string ComponentCode { get; set; } = null!;

    public Component Component { get; set; } = null!;

    public int Amount { get; set; }
}