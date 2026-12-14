using System.ComponentModel.DataAnnotations;

namespace UBFBaseLibrary;

public class UBF_KolGaz
{
    [Display(Name = "Давление колошникового газа, ати")]
    public double Davlenie { get; set; }

    [Display(Name = "Температура колошникового газа, &deg;C")]
    public double? Temp { get; set; }

    [Display(Name = "Температура колошникового газа по газоотводам, &deg;C")]
    public double[] Temps { get; set; }

    [Display(Name = "Содержание СО2 в колошниковом газе, %")]
    public double CO2 { get; set; }

    [Display(Name = "Содержание СО в колошниковом газе, %")]
    public double CO { get; set; }

    [Display(Name = "Содержание H2 в колошниковом газе, %")]
    public double H2 { get; set; }

    [Display(Name = "Содержание N2 в колошниковом газе, %")]
    public double N2 { get; set; }

    [Display(Name = "Расход колошникового газа, м3/мин")]
    public double Rashod_M { get; set; }

    #region -- Теплоемкость CO при температуре колошникового газа, кДж/(м3*К)
    /// <summary>
    /// Теплоемкость CO при температуре колошникового газа, кДж/(м3*К) 
    /// </summary>
    public double Get_C_CO_kol_gaz
    {
        get
        {
            if (!Temp.HasValue) return 0;

            double _Get_C_CO_kol_gaz = 0d;
            _Get_C_CO_kol_gaz = 1.2938 + 0.0000895 * Temp.Value;
            return _Get_C_CO_kol_gaz;
        }
    }
    #endregion

    #region -- Теплоемкость CO2 при температуре колошникового газа, кДж/(м3*К)
    /// <summary>
    /// Теплоемкость CO2 при температуре колошникового газа, кДж/(м3*К)
    /// </summary>
    public double Get_C_CO2_kol_gaz
    {
        get
        {
            double _Get_C_CO2_kol_gaz = 0d;
            _Get_C_CO2_kol_gaz = 1.6448 + 0.0007065 * Temp.Value;
            return _Get_C_CO2_kol_gaz;
        }
    }
    #endregion

    #region -- Теплоемкость H2 при температуре колошникового газа, кДж/(м3*К)
    /// <summary>
    /// Теплоемкость H2 при температуре колошникового газа, кДж/(м3*К)
    /// </summary>
    public double Get_C_H2_kol_gaz
    {
        get
        {
            double _Get_C_H2_kol_gaz = 0d;
            _Get_C_H2_kol_gaz = 1.3012;
            return _Get_C_H2_kol_gaz;
        }
    }
    #endregion

    #region -- Теплоемкость H2O при температуре колошникового газа, кДж/(м3*К)
    /// <summary>
    /// Теплоемкость H2O при температуре колошникового газа, кДж/(м3*К)
    /// </summary>
    public double Get_C_H2O_kol_gaz
    {
        get
        {
            double _Get_C_H2O_kol_gaz = 0d;
            _Get_C_H2O_kol_gaz = 1.4743 + 0.0002205 * Temp.Value;
            return _Get_C_H2O_kol_gaz;
        }
    }
    #endregion

    #region -- Теплоемкость N2 при температуре колошникового газа, кДж/(м3*К)
    /// <summary>
    /// Теплоемкость N2 при температуре колошникового газа, кДж/(м3*К)
    /// </summary>
    public double Get_C_N2_kol_gaz
    {
        get
        {
            double _Get_C_N2_kol_gaz = 0d;
            _Get_C_N2_kol_gaz = 1.3080;
            return _Get_C_N2_kol_gaz;
        }
    }
    #endregion

    #region -- Степень использования CO в колошниковом газе
    /// <summary>
    /// использования CO в колошниковом газеа, %
    /// </summary>
    public double GetUseCO
    {
        get
        {
            double useCO = CO2 * 100d / (CO2 + CO);
            return useCO;
        }
    }
    #endregion
}
