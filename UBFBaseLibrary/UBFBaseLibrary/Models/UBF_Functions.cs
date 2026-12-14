using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBFBaseLibrary.Models
{
    public static class UBF_Functions
    {
        public static double GetSlagTemparature(UBF_Chugun chugun)
        {
            return chugun.Temp + 80d * chugun.Si - 10d * chugun.Si * chugun.Si;
        }

        public static double GetSlagViscosityByTemp(double K_b, double K_a, double temperature)
        {
            return Math.Pow(10, Math.Pow(10, K_a + K_b * temperature));
        }

        public static double? GetKolTemp(params double?[] values)
        {
            var validValues = values.Where(x => x != null && x > 0).ToList();

            if(validValues.Any())
            {
                return validValues.Average();
            }

            return null;
        }

        public static double GetVlaga(double massa, double massaWet)
        {
            if (massaWet <= massa) return 0;

            return ((massaWet / massa) * 100 - 100);
        }

        public static double GetTheorChugunMassa(UBF_ShihtaComponent component, UBF_Chugun chugun)
        {
            var massa = component.Massa * component.Fe / 100;
            var theorChugun = massa * (100d / (100 - chugun.C - chugun.Si - chugun.Mn - chugun.S - chugun.P));

            return theorChugun;
        }

        public static double GetTheorChugunMassa(UBF_KoksComponent component, UBF_Chugun chugun)
        {
            var massa = component.Massa * component.ZolaFe / (component.Zola * 100);
            var theorChugun = massa * 100d / (100 - chugun.C - chugun.Si - chugun.Mn - chugun.S - chugun.P);

            return theorChugun;
        }

        /// <summary>
        /// В дальнейшем учесть другие компоненты и уход в чугун Si и Mn
        /// </summary>
        /// <param name="component"></param>
        /// <param name="chugun"></param>
        /// <returns></returns>
        public static double GetSlagMassa(UBF_ShihtaComponent component, UBF_Chugun chugun)
        {
            var udWeight = 0d;

            udWeight += component.Massa * component.CaO / 100;
            udWeight += component.Massa * component.SiO2 / 100;
            udWeight += component.Massa * component.Al2O3 / 100;
            udWeight += component.Massa * component.MgO / 100;

            return udWeight;
        }

        public static double GetSlagMassa(UBF_KoksComponent component, UBF_Chugun chugun)
        {
            var udWeight = 0d;

            udWeight += component.Massa * component.Zola * component.ZolaCaO / 10000;
            udWeight += component.Massa * component.Zola * component.ZolaSiO2 / 10000;
            udWeight += component.Massa * component.Zola * component.ZolaAl2O3 / 10000;
            udWeight += component.Massa * component.Zola * component.ZolaMgO / 10000;

            return udWeight;
        }

        public static double GetSlagLs(double chugunS, double slagS)
        {
            if(chugunS == 0) return 0;

            return (slagS / chugunS);
        }
    }
}
