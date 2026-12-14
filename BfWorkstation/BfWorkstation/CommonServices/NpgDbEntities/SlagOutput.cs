using System.ComponentModel.DataAnnotations.Schema;

namespace CommonServices.NpgDbEntities;

public class SlagOutput
{
    public int FurnanceNumber { get; set; }

    [ForeignKey(nameof(FurnanceNumber))]
    public Furnance Furnance { get; set; }

    public int OutputNumber { get; set; }

    [Column(TypeName = "timestamp")]
    public DateTime StartedAt { get; set; }

    [Column(TypeName = "timestamp")]

    public DateTime StoppedAt { get; set; }

    public double? S { get; set; }

    public double? SiO2 { get; set; }

    public double? TiO2 { get; set; }

    public double? Al2O3 { get; set; }

    public double? CaO { get; set; }

    public double? FeO { get; set; }

    public double? K2O { get; set; }

    public double? MgO { get; set; }

    public double? MnO { get; set; }

    public double? NaO { get; set; }

    public double? Base1 { get; set; }

    public double? Base2 { get; set; }

    public double? Base3 { get; set; }

    public double? TiO2_Ti { get; set; }

    public double? NaO_And_K2O { get; set; }

    public double? SlagWeight { get; set; }
}
