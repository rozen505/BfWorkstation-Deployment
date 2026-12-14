using CommonServices.NpgDbEntities;
using Server.Models.MaterialModels;
using SlagSolverLibrary;
using UBFBaseLibrary;

namespace Server.Models.DataModels;

public class DataInfoItem
{
    public List<MaterialChargeFurnace> Charges { get; set; }

    public UBF_ShihtaSummary Shihta { get; set; }

    public AvgDataPerFurnance Asu { get; set; }

    public CastIronOutput CastIron { get; set; }

    public SlagOutput Slag { get; set; }

    public SlagSolverData SlagData { get; set; }
}
