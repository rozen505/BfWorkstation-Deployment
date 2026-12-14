using System.ComponentModel.DataAnnotations;

namespace UBFBaseLibrary;

public class UBF_HotBlow
{
    [Display(Name = "Расход минутный")]
    public double Rashod_M { get; set; }

    [Display(Name = "Температура дутья, &deg;C")]
    public double Temp { get; set; }

    [Display(Name = "Давление дутья, ати")]
    public double Davlenie { get; set; }

    [Display(Name = "Влажность дутья, г/м3")]
    public double Vlaga { get; set; } = 1;

    [Display(Name = "Содержание кислорода в дутье, %")]
    public double O2 { get; set; }

    [Display(Name = "Расход природного газа минутный")]
    public double RPRG_M { get; set; }
}
