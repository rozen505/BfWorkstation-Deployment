using System.ComponentModel.DataAnnotations;

namespace UBFBaseLibrary;

public class UBF_KoksComponent
{
    public string Name { get; set; }

    public double Massa { get; set; }

    public double MassaWet { get; set; }

    [Display(Name = "Удельный расход кокса, кг/т")]
    public double Rashod { get; set; }

    [Display(Name = "Содержание золы в коксе, %")]
    public double Zola { get; set; }

    [Display(Name = "Содержание летучих в коксе, %")]
    public double Letuchie { get; set; }

    [Display(Name = "Содержание влаги в коксе, %")]
    public double Vlaga { get; set; }

    [Display(Name = "Содержание серы в коксе, %")]
    public double Sera { get; set; }

    [Display(Name = "Содержание Fe в золе кокса, %")]
    public double ZolaFe { get; set; }

    [Display(Name = "Содержание CaO в золе кокса, %")]
    public double ZolaCaO { get; set; }

    [Display(Name = "Содержание SiO2 в золе кокса, %")]
    public double ZolaSiO2 { get; set; }

    [Display(Name = "Содержание Al2O3 в золе кокса, %")]
    public double ZolaAl2O3 { get; set; }

    [Display(Name = "Содержание MgO в золе кокса, %")]
    public double ZolaMgO { get; set; }

    [Display(Name = "Содержание P в золе кокса, %")]
    public double ZolaP { get; set; }

    [Display(Name = "Горячая прочность кокса (CSR), %")]
    public double CSR { get; set; }

    [Display(Name = "Реакционная способность кокса (CRI), %")]
    public double CRI { get; set; }

    [Display(Name = "Содержание фракции кокса более 80 мм, %")]
    public double Size_80 { get; set; }

    [Display(Name = "Содержание фракции кокса 60-80 мм, %")]
    public double Size_60 { get; set; }

    [Display(Name = "Содержание фракции кокса 40-60 мм, %")]
    public double Size_40 { get; set; }

    [Display(Name = "Содержание фракции кокса 25-40 мм, %")]
    public double Size_25 { get; set; }

    [Display(Name = "Содержание фракции кокса менее 25 мм, %")]
    public double Size_0 { get; set; }

    public double Osnovnost1
    {
        get
        {
            if (ZolaSiO2 == 0) return 0;

            return (ZolaCaO / ZolaSiO2);
        }
    }
}
