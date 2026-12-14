using System.ComponentModel.DataAnnotations;

namespace UBFBaseLibrary;

public class UBF_WorkParameter
{
    [Display(Name = "Производительность печи, т/сут")]
    public double P { get; set; }

    [Display(Name = "Уровень засыпи, м")]
    public double UrovenZasypi { get; set; }

    [Display(Name = "Потери давления горячего дутья по тракту подачи, %")]
    public double Poteri_dut { get; set; }

    [Display(Name = "Номинальное время работы доменной печи, сут.")]
    public double NominTime { get; set; }

    [Display(Name = "Текущие простои, % к номинальному времени")]
    public double TekProstoiTime { get; set; }

    [Display(Name = "Тихий ход, % к номинальному времени")]
    public double TihHodTime { get; set; }
}
