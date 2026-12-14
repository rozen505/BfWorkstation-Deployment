using System.ComponentModel.DataAnnotations;

namespace UBFBaseLibrary;

public class UBF_Chugun
{
    [Display(Name = "Температура чугуна, &deg;C")]
    public double Temp { get; set; }

    [Display(Name = "Содержание кремния в чугуне, [Si], %")]
    public double Si { get; set; }

    [Display(Name = "Содержание марганца в чугуне, [Mn], %")]
    public double Mn { get; set; }

    [Display(Name = "Содержание серы в чугуне, [S], %")]
    public double S { get; set; }

    [Display(Name = "Содержание фосфора в чугуне, [P], %")]
    public double P { get; set; }

    [Display(Name = "Содержание углерода в чугуне, [C], %")]
    public double C { get; set; }

    [Display(Name = "Содержание хрома в чугуне, [Cr], %")]
    public double Cr { get; set; }

    [Display(Name = "Содержание титана в чугуне, [Ti], %")]
    public double Ti { get; set; }

    [Display(Name = "Содержание ванадия в чугуне, [V], %")]
    public double V { get; set; }

    [Display(Name = "")]
    public double Ni { get; set; }

    [Display(Name = "")]
    public double Cu { get; set; }
}
