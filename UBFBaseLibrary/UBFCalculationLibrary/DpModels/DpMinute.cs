using UBFBaseLibrary;

namespace UBFCalculationLibrary.DpModels;

public class DpMinute : DpBlast
{
    private readonly UBF_Pech Pech;

    private readonly UBF_Chugun Chugun;

    private readonly UBF_Shihta Shihta;

    private readonly double _power;

    private readonly double _period;

    public DpMinute(UBF_Pech pech, UBF_Shihta shihta, UBF_ASUTP asu, UBF_Chugun chugun, double power, double period)
    {
        Pech = pech;
        Shihta = shihta;
        Asu = asu;
        Chugun = chugun;
        _power = power;
        _period = period;
    }

    public double? GetIndexVerh()
    {
        if (_power == 0) return null;
        if (Asu.KolGaz.Temp == null || Asu.KolGaz.Temp == 0) return null;
        if (GornGazRashod == null || GornGazRashod == 0) return null;

        var massaZhrm = Shihta.Components.Sum(x => x.Massa);
        var massaCoke = Shihta.Koks.Sum(x => x.Massa);

        var tRezervZona = 850;
        var tempShihtaStart = 50;

        // 8,75 - средний диаметр
        var sShahta = 60.1;

        var kolGazCO2 = 19.7;
        var kolGazH2 = 7.77;
        var avgSizeShihta = 0.018;
        var rd = 0.3;

        var mins = _period / 60d;
        var rashodShihta = /*1000 * */ (massaZhrm + massaCoke) / (mins * 60); // 118
        var powerMin = _power / mins;
        var vGornGaz = GornGazRashod.Value / powerMin;
        var kolGazT = Asu.KolGaz.Temp.Value;

        var pSutki = powerMin * 1440d;
        var vFilter = (((vGornGaz + 376 * rd) * pSutki) / 1440) / (sShahta * 60); // 1.58;

        var cKolGaz = 1.283 + 0.000214 * kolGazT + (4.3 + 0.0073 * kolGazT) * kolGazCO2 * 0.001;
        var qKolGaz = (19.4 + 1.826 * kolGazH2 + 0.0073 * kolGazT) * 0.001;

        var kinVisKolGaz = (1.456 * kolGazT + 5.14 * kolGazH2 - 35.43) * 0.0000001;
        var kvTeploobmen = (0.259 * Math.Pow(cKolGaz, 0.333) * Math.Pow(qKolGaz, 0.6667) * Math.Pow(vFilter, 0.9) * Math.Pow((1 + kolGazT / 273), 0.57)) / (Math.Pow(avgSizeShihta, 1.1) * Math.Pow(kinVisKolGaz, 0.57)) * 0.001;
        var tShihta = 0.84;

        var chislitel = rashodShihta * tShihta * Math.Pow((tRezervZona - tempShihtaStart), 2);
        var zname = kvTeploobmen * sShahta * 7 * tRezervZona * (kolGazT - tempShihtaStart);
        var iOtn = chislitel / zname;
        var exp = -(kvTeploobmen * sShahta * 7 * (kolGazT - tempShihtaStart)) / (rashodShihta * tShihta * (tRezervZona - tempShihtaStart));
        var indexVerh = 1 - iOtn * (1 - Math.Pow(2.7183, exp));

        return indexVerh;
    }
}
