using System.ComponentModel.DataAnnotations;

namespace UBFBaseLibrary.ApiModels.SlagMode;

public class SlagModeComponent
{
    [Display(Name = "CaO")]
    public double CaO { get; set; }

    [Display(Name = "SiO2")]
    public double SiO2 { get; set; }

    [Display(Name = "Al2O3")]
    public double Al2O3 { get; set; }

    [Display(Name = "MgO")]
    public double MgO { get; set; }

    [Display(Name = "TiO2")]
    public double TiO2 { get; set; }

    [Display(Name = "MnO")]
    public double MnO { get; set; }

    [Display(Name = "FeO")]
    public double FeO { get; set; }

    [Display(Name = "S")]
    public double S { get; set; }
}
