using System.ComponentModel.DataAnnotations.Schema;

namespace CommonServices.SqlServerDbEntities;

[Table("AnShihtaAvg")]
public class AnShihtaAvg
{
    public DateTime DateSh { get; set; }

    public byte Smena { get; set; }

    [Column("KodMaterial")]
    public short MaterialCode { get; set; }

    public float? Fe { get; set; }

    public float? S { get; set; }

    public float? SiO2 { get; set; }

    public float? CaO { get; set; }

    public float? MgO { get; set; }

    public float? Al2O3 { get; set; }

    public float? C { get; set; }

    public float? Cr { get; set; }

    public float? Mn { get; set; }

    public float? MnO { get; set; }

    public float? TiO2 { get; set; }

    public float? H2O { get; set; }

    public float? Zola { get; set; }

    public float? Letuch { get; set; }
}
