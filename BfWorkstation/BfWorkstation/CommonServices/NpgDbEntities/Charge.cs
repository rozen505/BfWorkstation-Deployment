using System.ComponentModel.DataAnnotations.Schema;

namespace CommonServices.NpgDbEntities;

public class Charge
{
    [Column(TypeName = "timestamp")]
    public DateTime Date { get; set; }

    public int FurnanceNumber { get; set; }

    [ForeignKey("FurnanceNumber")]
    public Furnance Furnance { get; set; }

    public double Weight { get; set; }

    public int MaterialCode { get; set; }

    [ForeignKey(nameof(MaterialCode))]
    public Material Material { get; set; }
}
