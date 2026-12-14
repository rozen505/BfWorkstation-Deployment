using System.ComponentModel.DataAnnotations;

namespace UBFBaseLibrary;

public class UBF_Slag
{
    [Display(Name = "Удельный выход шлака, кг/т чугуна")]
    public double UdWeight { get; set; }

    [Display(Name = "Содержание серы в шлаке, (S), %")]
    public double S { get; set; }

    [Display(Name = "Содержание CaO в шлаке, %")]
    public double CaO { get; set; }

    [Display(Name = "Содержание SiO2 в шлаке, %")]
    public double SiO2 { get; set; }

    [Display(Name = "Содержание Al2O3 в шлаке, %")]
    public double Al2O3 { get; set; }

    [Display(Name = "Содержание MgO в шлаке, %")]
    public double MgO { get; set; }

    [Display(Name = "Содержание TiO2 в шлаке, %")]
    public double TiO2 { get; set; }

    [Display(Name = "Содержание MnO в шлаке, %")]
    public double MnO { get; set; }

    [Display(Name = "Содержание FeO в шлаке, %")]
    public double FeO { get; set; }
}
