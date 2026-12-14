using CommonServices.NpgDbEntities;

namespace CommonServices.Models.Charges;

public sealed class SegmentMasses
{
    public string MaterialType { get; set; }

    public double Mass { get; set; }

    public double FeMass { get; set; }

    public double CaOMass { get; set; }

    public double SiO2Mass { get; set; }

    public double Al2O3Mass { get; set; }

    public double MgOMass { get; set; }

    public bool HasAnyMass =>
        CaOMass > 0 ||
        SiO2Mass > 0 ||
        Al2O3Mass > 0 ||
        MgOMass > 0;
}
