using CommonServices.NpgDbEntities;
namespace Server.Models.MaterialModels;

public class MaterialChargeFurnace
{
    public int MaterialId { get; set; }

    public string? MaterialName { get; set; }

    public MaterialType MaterialType { get; set; }

    public double Weight { get; set; }

    public double UdWeight { get; set; }

    public double? Fe { get; set; }

    public double? FeO { get; set; }

    public double? S { get; set; }

    public double? SiO2 { get; set; }

    public double? CaO { get; set; }

    public double? MgO { get; set; }

    public double? Al2O3 { get; set; }

    public double? TiO2 { get; set; }

    public double? P { get; set; }

    public double? Zn { get; set; }

    public double? Cr { get; set; }

    public double? CaF2 { get; set; }

    public double? MnO { get; set; }

    public double? Mn { get; set; }

    public double? H2O { get; set; }
}
