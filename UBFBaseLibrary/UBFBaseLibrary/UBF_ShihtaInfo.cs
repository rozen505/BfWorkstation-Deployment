using System.ComponentModel.DataAnnotations;

namespace UBFBaseLibrary;

public class UBF_ShihtaInfo
{
    [Display(Name = "Удельный расход железорудного материала, кг/т чугуна")]
    public double GRMRashod { get; set; }

    [Display(Name = "Содержание Fe в железорудной части шихты, %")]
    public double GRMFe { get; set; }

    [Display(Name = "Доля окатышей в железорудной части шихты, доли ед.")]
    public double OkatDolya { get; set; }

    [Display(Name = "Содержание фракции агломерата более 25 мм, %")]
    public double AgloSize_25Plus { get; set; }

    [Display(Name = "Содержание фракции агломерата 10-25 мм, %")]
    public double AgloSize_25_10 { get; set; }

    [Display(Name = "Содержание фракции агломерата 5-10 мм, %")]
    public double AgloSize_10_5 { get; set; }

    [Display(Name = "Фракция агломерата менее 5 мм, %")]
    public double AgloSize_5_0 { get; set; }

    [Display(Name = "Содержание фракции окатышей более 10 мм, %")]
    public double OkatSize_10Plus { get; set; }

    [Display(Name = "Содержание фракции окатышей 5-10 мм, %")]
    public double OkatSize_10_5 { get; set; }

    [Display(Name = "Фракция окатышей менее 5 мм, %")]
    public double OkatSize_5_0 { get; set; }
}