using System.ComponentModel.DataAnnotations;
using UBFBaseLibrary.Enums;
using UBFBaseLibrary.Interfaces;

namespace UBFBaseLibrary;

public class UBF_ShihtaComponent : IShihtaComponent
{
    public UBF_ShihtaComponentType Type { get; set; }

    public string Name { get; set; }

    public double Massa { get; set; }

    public double Rashod { get; set; }

    public double PartOf { get; set; }

    // Химические элементы
    public double Fe { get; set; }

    public double FeO { get; set; }

    public double S { get; set; }

    public double P { get; set; }

    public double CaO { get; set; }

    public double SiO2 { get; set; }

    public double Al2O3 { get; set; }

    public double MgO { get; set; }

    public double TiO2 { get; set; }

    public double MnO { get; set; }

    public double Zn { get; set; }

    [Display(Name = "Содержание фракции более 25 мм, %")]
    public double Size_25Plus { get; set; }

    [Display(Name = "Содержание фракции 10-25 мм, %")]
    public double Size_25_10 { get; set; }

    [Display(Name = "Содержание фракции 5-10 мм, %")]
    public double Size_10_5 { get; set; }

    [Display(Name = "Фракция менее 5 мм, %")]
    public double Size_5_0 { get; set; }

    public double Osnovnost1
    {
        get
        {
            if (SiO2 == 0) return 0;

            return (CaO / SiO2);
        }
    }

    public double SlagUdWeight
    {
        get
        {
            if (SiO2 == 0) return 0;

            return (CaO / SiO2);
        }
    }
}
