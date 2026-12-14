namespace CommonServices.Models.Charges;

public sealed record ReleaseContext(
        int FurnaceId,
        DateTime DateBeg,
        DateTime DateEnd,
        double SiContents,
        double CaOContents,
        double SiO2Contents,
        double Al2O3Contents,
        double MgOContents);
