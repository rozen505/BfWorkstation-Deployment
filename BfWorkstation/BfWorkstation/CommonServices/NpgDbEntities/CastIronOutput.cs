using System.ComponentModel.DataAnnotations.Schema;

namespace CommonServices.NpgDbEntities;

public class CastIronOutput
{
    public int FurnanceNumber { get; set; }

    [ForeignKey(nameof(FurnanceNumber))]
    public Furnance Furnance { get; set; }

    public int OutputNumber { get; set; }

    [Column(TypeName = "timestamp")]
    public DateTime StartedAt { get; set; }

    [Column(TypeName = "timestamp")]
    public DateTime StoppedAt { get; set; }

    public double? Si { get; set; }

    public double? Mn { get; set; }

    public double? S { get; set; }

    public double? P { get; set; }

    public double? C { get; set; }

    public double? Cr { get; set; }

    public double? Ti { get; set; }

    public double? V { get; set; }

    public double? Ni { get; set; }

    public double? Cu { get; set; }

    public double? ChugunWeight { get; set; }
}
