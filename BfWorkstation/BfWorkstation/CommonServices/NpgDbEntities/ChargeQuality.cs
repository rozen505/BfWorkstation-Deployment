using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CommonServices.NpgDbEntities;

public class ChargeQuality
{
    [Key]
    public int ID { get; set; }

    [Column(TypeName = "timestamp")]
    public DateTime Date { get; set; }

    public int MaterialCode { get; set; }

    [ForeignKey(nameof(MaterialCode))]
    public Material Material { get; set; }

    public double? Fe { get; set; }

    public double? FeO { get; set; }

    public double? S { get; set; }

    public double? P { get; set; }

    public double? SiO2 { get; set; }

    public double? CaO { get; set; }

    public double? MgO { get; set; }

    public double? Al2O3 { get; set; }

    public double? TiO2 { get; set; }

    public double? Osn { get; set; }

    public double? Zn { get; set; }

    public double? Cr { get; set; }

    public double? CaF2 { get; set; }

    public double? MnO { get; set; }

    public double? Mn { get; set; }

    public double? C { get; set; }

    public double? H2O { get; set; }

    public double? P_15 { get; set; }

    public double? P_10_15 { get; set; }

    public double? P_5_10 { get; set; }

    public double? P_0_5 { get; set; }

    public double? Zola { get; set; }

    public double? Letuch { get; set; }
}
