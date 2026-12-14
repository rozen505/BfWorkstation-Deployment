using UBFBaseLibrary;

namespace UBFCalculationLibrary.DpModels;

public class DpBlast
{
    public UBF_ASUTP Asu { get; set; }

    public double? KolTsd
    {
        get
        {
            if (Asu.KolGaz.Temps == null || Asu.KolGaz.Temps.Length == 0) return null;

            var average = Asu.KolGaz.Temps.Average();
            double sumOfSquaresOfDifferences = Asu.KolGaz.Temps.Select(val => (val - average) * (val - average)).Sum();
            double sd = Math.Sqrt(sumOfSquaresOfDifferences / Asu.KolGaz.Temps.Length);

            return sd;
        }
    }

    public double? GornGazRashod
    {
        get
        {
            if (Asu.HotBlow.O2 == 0 || Asu.HotBlow.Rashod_M == 0 || Asu.HotBlow.RPRG_M == 0) return null;

            var gornGazPG = Asu.HotBlow.RPRG_M * 3d;
            var gornGazKoks = (DutRashodO2 - DutRashodO2toPG) * 2d;
            var gornGazN2 = (100 - Asu.HotBlow.O2) / 100 * Asu.HotBlow.Rashod_M;
            var gornGazRashod = gornGazPG + gornGazKoks + gornGazN2;

            return gornGazRashod;
        }
    }

    public double? DutRashodO2
    {
        get
        {
            if (Asu.HotBlow.O2 == 0 || Asu.HotBlow.Rashod_M == 0) return null;

            return Asu.HotBlow.O2 * Asu.HotBlow.Rashod_M / 100d;
        }
    }

    public double? DutRashodO2toPG
    {
        get
        {
            if (Asu.HotBlow.RPRG_M == 0) return null;

            return Asu.HotBlow.RPRG_M * 0.5;
        }
    }

    public double? DutRashodO2toKoks
    {
        get
        {
            if (DutRashodO2 == null || DutRashodO2toPG == null) return null;

            return (DutRashodO2 - DutRashodO2toPG);
        }
    }

    public double? KoksQ
    {
        get
        {
            if (DutRashodO2toKoks == null) return null;

            var koksUdRashod = DutRashodO2toKoks * 12d / 11.2;
            var koksQ = koksUdRashod * 9.8;

            return koksQ;
        }
    }

    public double? TempGor
    {
        get
        {
            var wVlaga = Asu.HotBlow.Vlaga / 8.04;
            var dutPGPer = Asu.HotBlow.RPRG_M * 100d / Asu.HotBlow.Rashod_M;
            var tempGor = 2000 + 0.75 * (Asu.HotBlow.Temp - 1100d) + 40 * (2 - wVlaga) + 50 * (Asu.HotBlow.O2 - 25) + 53 * (9 - dutPGPer);

            return tempGor;
        }
    }

    public double? TempGorMmk
    {
        get
        {
            var dutPGPer = Asu.HotBlow.RPRG_M * 100d / Asu.HotBlow.Rashod_M;
            var tempGor = 2405 + 0.75 * (Asu.HotBlow.Temp - 1200d) - 5.4 * 2 + 43 * (Asu.HotBlow.O2 - 21) - 52 * dutPGPer;

            return tempGor;
        }
    }

    public double? DutQ
    {
        // 
        get
        {
            if (Asu.HotBlow.Temp == 0 || Asu.HotBlow.Rashod_M == 0 || Asu.HotBlow.O2 == 0) return null;

            var c_O2_in_dut = 1.2897 + 0.000121 * Asu.HotBlow.Temp;
            var c_N2_in_dut = 1.2897 + 0.000121 * Asu.HotBlow.Temp;
            var c_H2O_in_dut = 1.4560 + 0.000282 * Asu.HotBlow.Temp;

            var _GetInputQ_dut = 0.001 * Asu.HotBlow.Rashod_M * ((0.01 * Asu.HotBlow.O2 * c_O2_in_dut +
                                (1d - 0.01 * Asu.HotBlow.O2) * c_N2_in_dut) *
                                (1d - 0.00124 * Asu.HotBlow.Vlaga) + 0.00124 * Asu.HotBlow.Vlaga * c_H2O_in_dut) *
                                Asu.HotBlow.Temp;
            return _GetInputQ_dut;
        }
    }

    public double? DutQPrirGaz
    {
        get
        {
            if (Asu.HotBlow.RPRG_M == 0) return null;

            var CH4_in_prir_gaz = 99.3;
            var CO2_in_prir_gaz = 0.05;
            var C2H6_in_prir_gaz = 0.65;

            var _GetInputQ_prir_gaz = 0.001 * Asu.HotBlow.RPRG_M * (0.01 * (1657d * CH4_in_prir_gaz + 6046 * C2H6_in_prir_gaz - 12644 * CO2_in_prir_gaz));
            return _GetInputQ_prir_gaz;
        }
    }

    public double? DutQSum
    {
        get
        {
            return DutQ + DutQPrirGaz;
        }
    }

    public double? Qniz
    {
        get
        {
            return DutQSum + KoksQ;
        }
    }
}
