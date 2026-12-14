using System.ComponentModel.DataAnnotations;

namespace UBFBaseLibrary.ApiModels.SlagMode;

public class SlagModeOutput
{
    [Display(Name = "Расход среденевзвешанного рудного материала по балансу железа, кг/т чугуна")]
    public double RashodRudMat { get; set; }

    [Display(Name = "Выход шлака по балансу СаО, кг/т чугуна")]
    public double UdWeight { get; set; }

    [Display(Name = "Масса серы, вносимая в печь, кг/т чугуна")]
    public double S_Total { get; set; }

    [Display(Name = "Коэффициент активности серы в чугуне, ед.")]
    public double S_Activity { get; set; }

    [Display(Name = "Коэффициент распределения серы, ед.")]
    public double Ls { get; set; }

    [Display(Name = "Выход шлака, кг/т чугуна")]
    public SlagModeComponent Mass { get; set; }

    [Display(Name = "Состав шлака, %")]
    public SlagModeComponent Composition { get; set; }

    [Display(Name = "Параметры расчетного шлака")]
    public SlagModeParameter Parameter { get; set; }

    [Display(Name = "Параметры измеренного шлака")]
    public SlagModeParameter ParameterFact { get; set; }
}
