using UBFBaseLibrary;
using UBFBaseLibrary.Models;
using UBFBaseLibrary.Models.MaterialBalance;

namespace UBFCalculationLibrary;

public class MaterialBalance
{
    public static UBF_MaterialBalance GetMaterialBalance(UBF_MaterialBalanceType type, UBF_Shihta shihta)
    {
        UBF_MaterialBalance balance = new UBF_MaterialBalance
        {
            Input = new List<UBF_MaterialBalanceItem>(),
            Output = new List<UBF_MaterialBalanceItem>()
        };

        foreach (var elem in shihta.Components)
        {
            double value = type switch
            {
                UBF_MaterialBalanceType.Fe => UBF_Extensions.RoundSmart(elem.Rashod * elem.Fe / 100) ?? 0,

                UBF_MaterialBalanceType.Zn => UBF_Extensions.RoundSmart(elem.Rashod * elem.Zn / 100) ?? 0,

                UBF_MaterialBalanceType.S => UBF_Extensions.RoundSmart(elem.Rashod * elem.S / 100) ?? 0,

                UBF_MaterialBalanceType.CaO => UBF_Extensions.RoundSmart(elem.Rashod * elem.CaO / 100) ?? 0,

                UBF_MaterialBalanceType.Ti => UBF_Extensions.RoundSmart(elem.Rashod * 48 / 80 * elem.TiO2 / 100) ?? 0,

                _ => UBF_Extensions.RoundSmart(elem.Rashod) ?? 0
            };

            balance.Input.Add(new UBF_MaterialBalanceItem
            {
                Name = elem.Name,
                Value = value
            });
        }

        foreach (var elem in shihta.Koks)
        {
            double value = type switch
            {
                //UBF_MaterialBalanceType.Fe => UBF_Extensions.RoundSmart(elem.Rashod * elem.Fe / 100) ?? 0,

                //UBF_MaterialBalanceType.Zn => UBF_Extensions.RoundSmart(elem.Rashod * elem.Zn / 100) ?? 0,

                //UBF_MaterialBalanceType.S => UBF_Extensions.RoundSmart(elem.Rashod * elem.S / 100) ?? 0,

                //UBF_MaterialBalanceType.CaO => UBF_Extensions.RoundSmart(elem.Rashod * elem.CaO / 100) ?? 0,

                //UBF_MaterialBalanceType.Ti => UBF_Extensions.RoundSmart(elem.Rashod * 48 / 80 * elem.TiO2 / 100) ?? 0

                _ => UBF_Extensions.RoundSmart(elem.Rashod) ?? 0
            };

            balance.Input.Add(new UBF_MaterialBalanceItem
            {
                Name = elem.Name,
                Value = value
            });
        }

        return balance;
    }


}
