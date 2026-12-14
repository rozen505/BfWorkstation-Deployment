using System.ComponentModel.DataAnnotations;

namespace CommonServices.NpgDbEntities;

public class Furnance
{
    [Key]
    public int FurnanceNumber { get; set; }

    public string FurnanceName { get; set; }

    public int UnitNumber { get; set; }

    public int UnitNumberFe { get; set; }

    public string Resource { get; set; }

    public double VPol { get; set; }
}
