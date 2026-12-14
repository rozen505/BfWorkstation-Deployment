using UBFBaseLibrary.Enums;
using UBFBaseLibrary.Interfaces;

namespace UBFBaseLibrary;

public class UBF_ShihtaSummary : IShihtaComponent
{
    public UBF_ShihtaComponent ShihtaAvg { get; private set; }

    public UBF_KoksComponent KoksAvg { get; private set; }

    public double? Rn
    {
        get
        {
            if (ShihtaAvg == null || KoksAvg == null || KoksAvg.Rashod == 0) return null;

            return ShihtaAvg.Rashod / KoksAvg.Rashod;
        }
    }

    public double RashodAglo { get; set; }

    public double RashodOkat { get; set; }

    public double DolyaOkat
    {
        get
        {
            if (RashodOkat == 0) return 0;

            return RashodOkat / (RashodOkat + RashodAglo);
        }
    }

    public double RashodFlux { get; set; }

    public double RashodMetallodobavka { get; set; }

    public double Fe { get; set; }

    public double FeO { get; set; }

    public double S { get; set; }

    public double CaO { get; set; }

    public double SiO2 { get; set; }

    public double Al2O3 { get; set; }

    public double MgO { get; set; }

    public double TiO2 { get; set; }

    public double MnO { get; set; }

    public double Zn { get; set; }

    public double Osnovnost1
    {
        get
        {
            if (SiO2 == 0) return 0;

            return (CaO / SiO2);
        }
    }

    public UBF_ShihtaSummary(UBF_Shihta shihta)
    {
        ShihtaAvg = GetAverageShihta(shihta.Components);
        KoksAvg = GetAverageKoks(shihta.Koks);

        RashodAglo = shihta.Components.Where(x => x.Type == UBF_ShihtaComponentType.Aglomerat).Sum(x => x.Rashod);
        RashodOkat = shihta.Components.Where(x => x.Type == UBF_ShihtaComponentType.Okatishi).Sum(x => x.Rashod);
        RashodFlux = shihta.Components.Where(x => x.Type == UBF_ShihtaComponentType.Flux).Sum(x => x.Rashod);
        RashodMetallodobavka = shihta.Components.Where(x => x.Type == UBF_ShihtaComponentType.Metallodobavki).Sum(x => x.Rashod);

        Fe = ShihtaAvg.Rashod * ShihtaAvg.Fe / 100;
        FeO = ShihtaAvg.Rashod * ShihtaAvg.FeO / 100;
        S = ShihtaAvg.Rashod * ShihtaAvg.S / 100;
        CaO = ShihtaAvg.Rashod * ShihtaAvg.CaO / 100;
        SiO2 = ShihtaAvg.Rashod * ShihtaAvg.SiO2 / 100;
        Al2O3 = ShihtaAvg.Rashod * ShihtaAvg.Al2O3 / 100;
        MgO = ShihtaAvg.Rashod * ShihtaAvg.MgO / 100;
        TiO2 = ShihtaAvg.Rashod * ShihtaAvg.TiO2 / 100;
        MnO = ShihtaAvg.Rashod * ShihtaAvg.MnO / 100;
        Zn = ShihtaAvg.Rashod * ShihtaAvg.Zn / 100;

        foreach (var item in shihta.Koks)
        {
            Fe += item.Rashod * item.ZolaFe * item.Zola / 10000;
            CaO += item.Rashod * item.ZolaCaO * item.Zola / 10000;
            SiO2 += item.Rashod * item.ZolaSiO2 * item.Zola / 10000;
            Al2O3 += item.Rashod * item.ZolaAl2O3 * item.Zola / 10000;
            MgO += item.Rashod * item.ZolaMgO * item.Zola / 10000;
        }
    }

    private UBF_ShihtaComponent GetAverageShihta(List<UBF_ShihtaComponent> shihta)
    {
        var rashodShihta = shihta.Sum(x => x.Rashod);
        var avgShihta = new UBF_ShihtaComponent { Rashod = rashodShihta };

        foreach (var item in shihta)
        {
            avgShihta.Fe += item.Rashod * item.Fe / rashodShihta;
            avgShihta.FeO += item.Rashod * item.FeO / rashodShihta;
            avgShihta.S += item.Rashod * item.S / rashodShihta;
            avgShihta.CaO += item.Rashod * item.CaO / rashodShihta;
            avgShihta.SiO2 += item.Rashod * item.SiO2 / rashodShihta;
            avgShihta.Al2O3 += item.Rashod * item.Al2O3 / rashodShihta;
            avgShihta.MgO += item.Rashod * item.MgO / rashodShihta;
            avgShihta.TiO2 += item.Rashod * item.TiO2 / rashodShihta;
            avgShihta.MnO += item.Rashod * item.MnO / rashodShihta;
            avgShihta.Zn += item.Rashod * item.Zn / rashodShihta;
        }

        return avgShihta;
    }

    private UBF_KoksComponent GetAverageKoks(IEnumerable<UBF_KoksComponent> koks)
    {
        var rashodKoks = koks.Sum(x => x.Rashod);
        var avgKoks = new UBF_KoksComponent { Rashod = rashodKoks };

        foreach (var item in koks)
        {
            avgKoks.Zola += item.Rashod * item.Zola / rashodKoks;
            avgKoks.Sera += item.Rashod * item.Sera / rashodKoks;
            avgKoks.Vlaga += item.Rashod * item.Vlaga / rashodKoks;
            avgKoks.Letuchie += item.Rashod * item.Letuchie / rashodKoks;
            avgKoks.ZolaCaO += item.Rashod * item.ZolaCaO / rashodKoks;
            avgKoks.ZolaSiO2 += item.Rashod * item.ZolaSiO2 / rashodKoks;
            avgKoks.ZolaMgO += item.Rashod * item.ZolaMgO / rashodKoks;
            avgKoks.ZolaAl2O3 += item.Rashod * item.ZolaAl2O3 / rashodKoks;
            avgKoks.ZolaFe += item.Rashod * item.ZolaFe / rashodKoks;
            avgKoks.ZolaP += item.Rashod * item.ZolaP / rashodKoks;
        }

        return avgKoks;
    }
}
