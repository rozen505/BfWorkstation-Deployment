using System.ComponentModel.DataAnnotations;

namespace UBFBaseLibrary;

public class UBF_NSI
{
    [Display(Name = "Состав природного газа: CH4, %")]
    public double CH4_in_prir_gaz { get; set; }

    [Display(Name = "Состав природного газа: C2H6, %")]
    public double C2H6_in_prir_gaz { get; set; }

    [Display(Name = "Состав природного газа: CO2, %")]
    public double CO2_in_prir_gaz { get; set; }

    [Display(Name = "Содержание С в природном газе (состоит из одного СН4), м3/м3")]
    public double C_prir_gaz { get; set; }

    [Display(Name = "Содержание Н2 в природном газе (состоит из одного СН4), м3/м3")]
    public double H2_prir_gaz { get; set; }

    [Display(Name = "Критическая степень уравновешивания шихты, %")]
    public double StepenUravKrit { get; set; }

    [Display(Name = "Теплота неполного горения природного газа, кДж/м3")]
    public double Teplota_nepoln_prir_gaz { get; set; }

    [Display(Name = "Температура кокса, пришедшего к фурмам, °С")]
    public double Temp_koks { get; set; }

    [Display(Name = "Теплота неполного горения С кокса, кДж/кг")]
    public double Teplota_nepoln_koks { get; set; }

    [Display(Name = "Температура резервной зоны, &deg;C")]
    public double TempRezervZona { get; set; }

    #region --  Насыпная масса

    [Display(Name = "Насыпная масса кокса, т/м3")]
    public double BulkMassKoks { get; set; }

    [Display(Name = "Насыпная масса агломерата, т/м3")]
    public double BulkMassAglo { get; set; }

    [Display(Name = "Насыпная масса окатышей, т/м3")]
    public double BulkMassOkat { get; set; }

    #endregion

    #region -- Density

    [Display(Name = "Плотность кокса, т/м3")]
    public double Density_Koks { get; set; }

    [Display(Name = "Плотность агломерата, т/м3")]
    public double Density_Aglo { get; set; }

    [Display(Name = "Плотность окатышей, т/м3")]
    public double Density_Okat { get; set; }

    [Display(Name = "Плотность шлака, кг/м3")]
    public double Density_Slag { get; set; }

    #endregion

    #region -- Heat capacity

    [Display(Name = "Теплоемкость чугуна, кДж/(кг* К)")]
    public double Teploemk_Chugun { get; set; }

    [Display(Name = "Теплоемкость шлака, кДж/(кг* К)")]
    public double Teploemk_Slag { get; set; }

    [Display(Name = "Теплоемкость агломерата, кДж/(кг* К)")]
    public double Teploemk_Aglo { get; set; }

    [Display(Name = "Теплоемкость окатышей, кДж/(кг* К)")]
    public double Teploemk_Okat { get; set; }

    [Display(Name = "Теплоемкость кокса, кДж/(кг* К)")]
    public double Teploemk_Koks { get; set; }

    #endregion

    public static UBF_NSI GetDefaultNSI()
    {
        return new UBF_NSI
        {
            CH4_in_prir_gaz = 0,
            C2H6_in_prir_gaz = 0,
            CO2_in_prir_gaz = 0,
            C_prir_gaz = 0,
            H2_prir_gaz = 0,
            StepenUravKrit = 57,
            Teplota_nepoln_prir_gaz = 0,
            Temp_koks = 0,
            Teplota_nepoln_koks = 0,
            TempRezervZona = 850,

            BulkMassAglo = 1.7,
            BulkMassOkat = 2.1,
            BulkMassKoks = 0.47,

            Density_Koks = 0,
            Density_Aglo = 0,
            Density_Okat = 0,
            Density_Slag = 0,

            Teploemk_Chugun = 0.9,
            Teploemk_Slag = 1.26d,
            Teploemk_Aglo = 0.75,
            Teploemk_Okat = 0.8,
            Teploemk_Koks = 1.09 // проверить
        };
    }
}
