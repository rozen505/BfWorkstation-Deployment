using System.ComponentModel.DataAnnotations;

namespace UBFBaseLibrary.ApiModels.SlagMode;

public class SlagModeParameter
{
    [Display(Name = "Основность шлака (CaO/SiO2), ед.")]
    public double Osnovnost1 { get; set; }

    [Display(Name = "Основность шлака (CaO+MgO)/SiO2, ед.")]
    public double Osnovnost2 { get; set; }

    [Display(Name = "Основность шлака (CaO+MgO)/(SiO2+Al2O3), ед.")]
    public double Osnovnost3 { get; set; }

    [Display(Name = "Температура шлака, °С")]
    public double Temp { get; set; }

    [Display(Name = "Содержание CaO в трехкомпонентной системе CaO*SiO2*Al2O3, %")]
    public double CaO_In3 { get; set; }

    [Display(Name = "Содержание SiO2 в трехкомпонентной системе CaO*SiO2*Al2O3, %")]
    public double SiO2_In3 { get; set; }

    [Display(Name = "Содержание Al2O3 в трехкомпонентной системе CaO*SiO2*Al2O3, %")]
    public double Al2O3_In3 { get; set; }

    [Display(Name = "Коэффициент α в уравнении обобщенной основности шлака, ед.")]
    public double OsnovnostKulikovAlfa { get; set; }

    [Display(Name = "Обобщенная основность шлака (по Куликову), ед.")]
    public double OsnovnostKulikov { get; set; }

    [Display(Name = "Вязкость шлака при температуре 1350 °С, пуаз")]
    public double Viscosity_1350 { get; set; }

    [Display(Name = "Вязкость шлака при температуре 1400 °С, пуаз")]
    public double Viscosity_1400 { get; set; }

    [Display(Name = "Вязкость шлака при температуре 1450 °С, пуаз")]
    public double Viscosity_1450 { get; set; }

    [Display(Name = "Вязкость шлака при температуре 1500 °С, пуаз")]
    public double Viscosity_1500 { get; set; }

    [Display(Name = "Вязкость шлака при температуре 1550 °С, пуаз")]
    public double Viscosity_1550 { get; set; }

    [Display(Name = "Вязкость шлака при температуре шлака на выпуске, пуаз")]
    public double Viscosity_Temp { get; set; }

    [Display(Name = "Температура, при которой вязкость шлака составляет 7 пуаз, °C")]
    public double Temp_7_puaz { get; set; }

    [Display(Name = "Температура, при которой вязкость шлака составляет 25 пуаз, °C")]
    public double Temp_25_puaz { get; set; }

    [Display(Name = "Градиент вязкости шлака в диапазоне 7-25 пуаз, пуаз/°С")]
    public double Gradient_7_25 { get; set; }

    [Display(Name = "Градиент вязкости шлака в диапазоне 1400-1500 °С, пуаз/°С")]
    public double Gradient_1400_1500 { get; set; }
}
