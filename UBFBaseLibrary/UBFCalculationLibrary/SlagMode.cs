using UBFBaseLibrary;

namespace UBFCalculationLibrary;

public class SlagMode
{
    public UBF_Chugun BaseChugun { get; set; }

    public UBF_Slag BaseSlag { get; set; }

    public UBF_KoksComponent BaseKoks { get; set; }

    public UBF_KoksComponent ProjectKoks { get; set; }

    public List<UBF_ShihtaComponent> BaseShihta { get; set; }

    public List<UBF_ShihtaComponent> ProjectShihta { get; set; }

    public SlagMode()
    {
        BaseShihta = new List<UBF_ShihtaComponent>();
        ProjectShihta = new List<UBF_ShihtaComponent>();
        BaseKoks = new UBF_KoksComponent();
        ProjectKoks = new UBF_KoksComponent();
    }

    public void SetPartOfZhRM(List<UBF_ShihtaComponent> shihta)
    {
        double TypeSum = shihta.Sum(x => x.Rashod);

        foreach (var _zhrm in shihta)
        {
            _zhrm.PartOf = _zhrm.Rashod / TypeSum;
        }
    }

    public void SetRashodZhRM(List<UBF_ShihtaComponent> shihta, double rashodSum)
    {
        foreach (var _zhrm in shihta)
        {
            _zhrm.Rashod = _zhrm.PartOf * rashodSum;
        }
    }

    #region -- База

    /// <summary>
    /// Коэффициент распределения серы (факт), ед.
    /// </summary>
    public double LS_Fact
    {
        get
        {
            return (BaseSlag.S / BaseChugun.S);
        }
    }

    /// <summary>
    /// Масса серы, вносимая в печь, кг/т чугуна
    /// </summary>
    public double GetTotalRuda_S
    {
        get
        {
            double CompCoke = BaseKoks.Sera;

            return (RashodRudMat * SrSostavRudS / 100 + BaseKoks.Rashod * CompCoke / 100);
        }
    }

    /// <summary>
    /// Эквивалентное содержание углерода в чугуне, %
    /// </summary>
    public double GetC_Equivalent
    {
        get
        {
            return BaseChugun.C + 0.63 * BaseChugun.Si + 0.4 * BaseChugun.P;
        }
    }

    /// <summary>
    /// Коэффициент активности серы в чугуне 
    /// </summary>
    public double GetActivity_S
    {
        get
        {
            return Math.Pow(10, 0.11 * GetC_Equivalent + 0.006 * GetC_Equivalent * GetC_Equivalent);
        }
    }

    #region --- Расчет средневзвешанного состава рудного материал

    public double SrSostavRudFe
    {
        get
        {
            double rashet = 0;
            foreach (var _ZhRM in BaseShihta)
            {
                rashet += _ZhRM.Fe * _ZhRM.PartOf;
            }
            return rashet;
        }
    }

    public double SrSostavRudTiO2
    {
        get
        {
            double rashet = 0;
            foreach (var _ZhRM in BaseShihta)
            {
                rashet += _ZhRM.TiO2 * _ZhRM.PartOf;
            }
            return rashet;
        }
    }

    public double SrSostavRudCaO
    {
        get
        {
            double rashet = 0;
            foreach (var _ZhRM in BaseShihta)
            {
                rashet += _ZhRM.CaO * _ZhRM.PartOf;
            }
            return rashet;
        }
    }

    public double SrSostavRudSiO2
    {
        get
        {
            double rashet = 0;
            foreach (var _ZhRM in BaseShihta)
            {
                rashet += _ZhRM.SiO2 * _ZhRM.PartOf;
            }
            return rashet;
        }
    }

    public double SrSostavRudAl2O3
    {
        get
        {
            double rashet = 0;
            foreach (var _ZhRM in BaseShihta)
            {
                rashet += _ZhRM.Al2O3 * _ZhRM.PartOf;
            }
            return rashet;
        }
    }

    public double SrSostavRudMgO
    {
        get
        {
            double rashet = 0;
            foreach (var _ZhRM in BaseShihta)
            {
                rashet += _ZhRM.MgO * _ZhRM.PartOf;
            }
            return rashet;
        }
    }

    public double SrSostavRudMnO
    {
        get
        {
            double rashet = 0;
            foreach (var _ZhRM in BaseShihta)
            {
                rashet += _ZhRM.MnO * _ZhRM.PartOf;
            }
            return rashet;
        }
    }

    public double SrSostavRudS
    {
        get
        {
            double rashet = 0;
            foreach (var _ZhRM in BaseShihta)
            {
                rashet += _ZhRM.S * _ZhRM.PartOf;
            }
            return rashet;
        }
    }

    #endregion

    /// <summary>
    /// Расход среденевзвешанного рудного материала по бал. железа
    /// </summary>
    public double RashodRudMat
    {
        get
        {
            return (100 - BaseChugun.C - BaseChugun.Si - BaseChugun.Mn - BaseChugun.Ti - BaseChugun.Cr) * 1000 / SrSostavRudFe;
        }
    }

    /// <summary>
    /// Выход шлака по балл. СаО, кг/т.чуг.
    /// </summary>
    public double UdWeight
    {
        get
        {
            double _CompCoke = BaseKoks.Zola;
            double _CompCokeAsh = BaseKoks.ZolaCaO;

            double _CompSlag = BaseSlag.CaO;
            return (RashodRudMat * SrSostavRudCaO + 0.01 * BaseKoks.Rashod * _CompCoke * _CompCokeAsh) / _CompSlag;
        }
    }

    /// <summary>
    /// Коэффициент распределения титана в шлаке по СаО.
    /// </summary>
    public double CoeffSlagAllocTiO2
    {
        get
        {
            double CompIron = BaseChugun.Ti;
            double CompSlag = BaseSlag.TiO2;
            return (CompIron * 10 * 1.67) / (CompSlag / 100 * UdWeight + CompIron * 10 * 1.67);
        }
    }

    #region -- Масса оксидов в шихте

    public double BaseMassShihtaCaO
    {
        get
        {
            double CompCoke = BaseKoks.Zola;
            double CompCokeAsh = BaseKoks.ZolaCaO;

            return RashodRudMat * SrSostavRudCaO / 100 + BaseKoks.Rashod * CompCoke / 100 * CompCokeAsh / 100;
        }
    }
    public double BaseMassShihtaSiO2
    {
        get
        {
            double CompCoke = BaseKoks.Zola;
            double CompCokeAsh = BaseKoks.ZolaSiO2;

            return RashodRudMat * SrSostavRudSiO2 / 100 + BaseKoks.Rashod * CompCoke / 100 * CompCokeAsh / 100;
        }
    }

    public double BaseMassShihtaAl2O3
    {
        get
        {
            double CompCoke = BaseKoks.Zola;
            double CompCokeAsh = BaseKoks.ZolaAl2O3;

            return RashodRudMat * SrSostavRudAl2O3 / 100 + BaseKoks.Rashod * CompCoke / 100 * CompCokeAsh / 100;
        }
    }

    public double BaseMassShihtaMgO
    {
        get
        {
            double CompCoke = BaseKoks.Zola;
            double CompCokeAsh = BaseKoks.ZolaMgO;

            return RashodRudMat * SrSostavRudMgO / 100 + BaseKoks.Rashod * CompCoke / 100 * CompCokeAsh / 100;
        }
    }

    #endregion

    #region --- Calculated slag in base period

    //Расчет выхода шлака и его состава по расходам шлакообразующих
    //Массы оксидов и серы в шлаке, кг/т чугуна

    public double MassOfOxSlagCaO
    {
        get
        {
            return BaseMassShihtaCaO;
        }
    }

    public double MassOfOxSlagSiO2
    {
        get
        {
            return BaseMassShihtaSiO2 - BaseChugun.Si * 10 * 2.14;
        }
    }

    public double MassOfOxSlagAl2O3
    {
        get
        {
            return BaseMassShihtaAl2O3;
        }
    }

    public double MassOfOxSlagMgO
    {
        get
        {
            return BaseMassShihtaMgO;
        }
    }

    public double MassOfOxSlagTiO2
    {
        get
        {
            return (RashodRudMat * SrSostavRudTiO2 / 100) * (1 - CoeffSlagAllocTiO2);
        }
    }

    public double MassOfOxSlagMnO
    {
        get
        {
            return (RashodRudMat * SrSostavRudMnO / 100) * (1 - 0.6);
        }
    }

    public double MassOfOxSlagFeO
    {
        get
        {
            double CompCoke = BaseKoks.Zola;
            double CompCokeAsh = BaseKoks.ZolaFe;
            return (RashodRudMat * SrSostavRudFe / 100 + BaseKoks.Rashod * CompCoke / 100 + CompCokeAsh / 100) * 72 / 56 * (1 - 0.999);
        }
    }

    public double MassOfOxSlagS
    {
        get
        {
            double CompCoke = BaseKoks.Sera;

            return (RashodRudMat * SrSostavRudS / 100 + BaseKoks.Rashod * CompCoke / 100) * (1 - 0.1) - BaseChugun.S / 100 * 1000;
        }
    }

    public double MassOfOxSlagSum
    {
        get
        {
            return MassOfOxSlagCaO + MassOfOxSlagSiO2 + MassOfOxSlagAl2O3 + MassOfOxSlagMgO + MassOfOxSlagTiO2 + MassOfOxSlagMnO + MassOfOxSlagFeO + MassOfOxSlagS;
        }
    }

    #endregion

    #region --- Calculated slag in base period (percent)

    public double MassOfOxSlagCaOProc
    {
        get
        {
            return MassOfOxSlagCaO / MassOfOxSlagSum * 100;
        }
    }

    public double MassOfOxSlagSiO2Proc
    {
        get
        {
            return MassOfOxSlagSiO2 / MassOfOxSlagSum * 100;
        }
    }

    public double MassOfOxSlagAl2O3Proc
    {
        get
        {
            return MassOfOxSlagAl2O3 / MassOfOxSlagSum * 100;
        }
    }

    public double MassOfOxSlagMgOProc
    {
        get
        {
            return MassOfOxSlagMgO / MassOfOxSlagSum * 100;
        }
    }

    public double MassOfOxSlagTiO2Proc
    {
        get
        {
            return MassOfOxSlagTiO2 / MassOfOxSlagSum * 100;
        }
    }

    public double MassOfOxSlagMnOProc
    {
        get
        {
            return MassOfOxSlagMnO / MassOfOxSlagSum * 100;
        }
    }

    public double MassOfOxSlagFeOProc
    {
        get
        {
            return MassOfOxSlagFeO / MassOfOxSlagSum * 100;
        }
    }

    public double MassOfOxSlagSProc
    {
        get
        {
            return MassOfOxSlagS / MassOfOxSlagSum * 100;
        }
    }

    public double MassOfOxSlagProcSum
    {
        get
        {
            return MassOfOxSlagCaOProc + MassOfOxSlagSiO2Proc + MassOfOxSlagAl2O3Proc + MassOfOxSlagMgOProc + MassOfOxSlagTiO2Proc + MassOfOxSlagMnOProc + MassOfOxSlagFeOProc + MassOfOxSlagSProc;
        }
    }

    #endregion

    #region --- Shihta Osnovnost 

    public double BaseShihtaOsnovnost1
    {
        get
        {
            return (BaseMassShihtaCaO / BaseMassShihtaSiO2);
        }
    }

    public double BaseShihtaOsnovnost2
    {
        get
        {
            return (BaseMassShihtaCaO + BaseMassShihtaMgO) / BaseMassShihtaSiO2;
        }
    }

    public double BaseShihtaOsnovnost3
    {
        get
        {
            return (BaseMassShihtaCaO + BaseMassShihtaMgO) / (BaseMassShihtaSiO2 + BaseMassShihtaAl2O3);
        }
    }

    #endregion

    #region --- Slag Osnovnost 

    public double BaseOsnovnost1
    {
        get
        {
            return (BaseSlag.CaO / BaseSlag.SiO2);
        }
    }

    public double BaseOsnovnost2
    {
        get
        {
            return (BaseSlag.CaO + BaseSlag.MgO) / BaseSlag.SiO2;
        }
    }

    public double BaseOsnovnost3
    {
        get
        {
            return (BaseSlag.CaO + BaseSlag.MgO) / (BaseSlag.SiO2 + BaseSlag.Al2O3);
        }
    }

    public double BaseCalcOsnovnost1
    {
        get
        {
            return (MassOfOxSlagCaO / MassOfOxSlagSiO2);
        }
    }

    public double BaseCalcOsnovnost2
    {
        get
        {
            return (MassOfOxSlagCaO + MassOfOxSlagMgO) / MassOfOxSlagSiO2;
        }
    }

    public double BaseCalcOsnovnost3
    {
        get
        {
            return (MassOfOxSlagCaO + MassOfOxSlagMgO) / (MassOfOxSlagSiO2 + MassOfOxSlagAl2O3);
        }
    }

    #endregion

    #endregion

    #region -- Проект

    #region --- Расчет средневзвешанного состава рудного материал (проектный период)

    public double ProjectSrSostavRudFe
    {
        get
        {
            double rashet = 0;
            foreach (var _ZhRM in ProjectShihta)
            {
                rashet += _ZhRM.Fe * _ZhRM.PartOf;
            }
            return rashet;
        }
    }

    public double ProjectSrSostavRudTiO2
    {
        get
        {
            double rashet = 0;
            foreach (var _ZhRM in ProjectShihta)
            {
                rashet += _ZhRM.TiO2 * _ZhRM.PartOf;
            }
            return rashet;
        }
    }

    public double ProjectSrSostavRudCaO
    {
        get
        {
            double rashet = 0;
            foreach (var _ZhRM in ProjectShihta)
            {
                rashet += _ZhRM.CaO * _ZhRM.PartOf;
            }
            return rashet;
        }
    }

    public double ProjectSrSostavRudSiO2
    {
        get
        {
            double rashet = 0;
            foreach (var _ZhRM in ProjectShihta)
            {
                rashet += _ZhRM.SiO2 * _ZhRM.PartOf;
            }
            return rashet;
        }
    }

    public double ProjectSrSostavRudAl2O3
    {
        get
        {
            double rashet = 0;
            foreach (var _ZhRM in ProjectShihta)
            {
                rashet += _ZhRM.Al2O3 * _ZhRM.PartOf;
            }
            return rashet;
        }
    }

    public double ProjectSrSostavRudMgO
    {
        get
        {
            double rashet = 0;
            foreach (var _ZhRM in ProjectShihta)
            {
                rashet += _ZhRM.MgO * _ZhRM.PartOf;
            }
            return rashet;
        }
    }

    public double ProjectSrSostavRudMnO
    {
        get
        {
            double rashet = 0;
            foreach (var _ZhRM in ProjectShihta)
            {
                rashet += _ZhRM.MnO * _ZhRM.PartOf;
            }
            return rashet;
        }
    }

    public double ProjectSrSostavRudS
    {
        get
        {
            double rashet = 0;
            foreach (var _ZhRM in ProjectShihta)
            {
                rashet += _ZhRM.S * _ZhRM.PartOf;
            }
            return rashet;
        }
    }

    #endregion

    #region -- Масса оксидов в шихте (проектный период)

    public double ProjectMassShihtaCaO
    {
        get
        {
            double CompCoke = ProjectKoks.Zola;
            double CompCokeAsh = ProjectKoks.ZolaCaO;

            return ProjectRashodRudMat * ProjectSrSostavRudCaO / 100 + ProjectKoks.Rashod * CompCoke / 100 * CompCokeAsh / 100;
        }
    }
    public double ProjectMassShihtaSiO2
    {
        get
        {
            double CompCoke = ProjectKoks.Zola;
            double CompCokeAsh = ProjectKoks.ZolaSiO2;

            return ProjectRashodRudMat * ProjectSrSostavRudSiO2 / 100 + ProjectKoks.Rashod * CompCoke / 100 * CompCokeAsh / 100;
        }
    }

    public double ProjectMassShihtaAl2O3
    {
        get
        {
            double CompCoke = ProjectKoks.Zola;
            double CompCokeAsh = ProjectKoks.ZolaAl2O3;

            return ProjectRashodRudMat * ProjectSrSostavRudAl2O3 / 100 + ProjectKoks.Rashod * CompCoke / 100 * CompCokeAsh / 100;
        }
    }

    public double ProjectMassShihtaMgO
    {
        get
        {
            double CompCoke = ProjectKoks.Zola;
            double CompCokeAsh = ProjectKoks.ZolaMgO;

            return ProjectRashodRudMat * ProjectSrSostavRudMgO / 100 + ProjectKoks.Rashod * CompCoke / 100 * CompCokeAsh / 100;
        }
    }

    #endregion


    #region --- Shihta Osnovnost 

    public double ProjectShihtaOsnovnost1
    {
        get
        {
            return (ProjectMassShihtaCaO / ProjectMassShihtaSiO2);
        }
    }

    public double ProjectShihtaOsnovnost2
    {
        get
        {
            return (ProjectMassShihtaCaO + ProjectMassShihtaMgO) / ProjectMassShihtaSiO2;
        }
    }

    public double ProjectShihtaOsnovnost3
    {
        get
        {
            return (ProjectMassShihtaCaO + ProjectMassShihtaMgO) / (ProjectMassShihtaSiO2 + ProjectMassShihtaAl2O3);
        }
    }

    #endregion

    /// <summary>
    /// Расход среденевзвешанного рудного материала по бал. железа (проектный период)
    /// </summary>
    public double ProjectRashodRudMat
    {
        get
        {
            return (100 - BaseChugun.C - BaseChugun.Si - BaseChugun.Mn - BaseChugun.Ti - BaseChugun.Cr) * 1000 / ProjectSrSostavRudFe;
        }
    }

    /// <summary>
    /// Расход материала с учетом невязки в базовом периоде
    /// </summary>
    public double ProjectRashodRudMatReal
    {
        get
        {
            return ProjectRashodRudMat + (BaseShihta.Sum(x => x.Rashod) - RashodRudMat);
        }
    }

    #region --- Calculated slag in project period

    //Расчет выхода шлака и его состава по расходам шлакообразующих
    //Массы оксидов и серы в шлаке, кг/т чугуна

    public double ProjectMassSlagCaO
    {
        get
        {
            return ProjectMassShihtaCaO;
        }
    }

    public double ProjectMassSlagSiO2
    {
        get
        {
            return ProjectMassShihtaSiO2 - BaseChugun.Si * 10 * 2.14;
        }
    }

    public double ProjectMassSlagAl2O3
    {
        get
        {
            return ProjectMassShihtaAl2O3;
        }
    }

    public double ProjectMassSlagMgO
    {
        get
        {
            return ProjectMassShihtaMgO;
        }
    }

    public double ProjectMassSlagTiO2
    {
        get
        {
            return (ProjectRashodRudMat * ProjectSrSostavRudTiO2 / 100) * (1 - CoeffSlagAllocTiO2);
        }
    }

    public double ProjectMassSlagMnO
    {
        get
        {
            return (ProjectRashodRudMat * ProjectSrSostavRudMnO / 100) * (1 - 0.6);
        }
    }

    public double ProjectMassSlagFeO
    {
        get
        {
            double CompCoke = ProjectKoks.Zola;
            double CompCokeAsh = ProjectKoks.ZolaFe;

            return (ProjectRashodRudMat * ProjectSrSostavRudFe / 100 + ProjectKoks.Rashod * CompCoke / 100 + CompCokeAsh / 100) * 72 / 56 * (1 - 0.999);
        }
    }

    public double ProjectMassSlagS
    {
        get
        {
            double CompCoke = ProjectKoks.Sera;

            return (ProjectRashodRudMat * ProjectSrSostavRudS / 100 + ProjectKoks.Rashod * CompCoke / 100) * (1 - 0.1) - BaseChugun.S / 100 * 1000;
        }
    }

    public double ProjectMassSlagSum
    {
        get
        {
            return (ProjectMassSlagCaO +
                ProjectMassSlagSiO2 +
                ProjectMassSlagAl2O3 +
                ProjectMassSlagMgO +
                ProjectMassSlagTiO2 +
                ProjectMassSlagMnO +
                ProjectMassSlagFeO +
                ProjectMassSlagS);
        }
    }

    #endregion

    #region --- Calculated slag in project period (percent)

    public double ProjectProcSlagCaO
    {
        get
        {
            return ProjectMassSlagCaO / ProjectMassSlagSum * 100;
        }
    }

    public double ProjectProcSlagSiO2
    {
        get
        {
            return ProjectMassSlagSiO2 / ProjectMassSlagSum * 100;
        }
    }

    public double ProjectProcSlagAl2O3
    {
        get
        {
            return ProjectMassSlagAl2O3 / ProjectMassSlagSum * 100;
        }
    }

    public double ProjectProcSlagMgO
    {
        get
        {
            return ProjectMassSlagMgO / ProjectMassSlagSum * 100;
        }
    }

    #endregion

    #region -- Скорректированный шлак

    /// <summary>
    /// Состав шлака, % CaO (скорректированный)
    /// </summary>
    public double FinalProcSlagCaO
    {
        get
        {
            return ProjectProcSlagCaO + (BaseSlag.CaO - MassOfOxSlagCaOProc);
        }
    }

    /// <summary>
    /// Состав шлака, % SiO2 (скорректированный)
    /// </summary>
    public double FinalProcSlagSiO2
    {
        get
        {
            return ProjectProcSlagSiO2 + (BaseSlag.SiO2 - MassOfOxSlagSiO2Proc);
        }
    }

    /// <summary>
    /// Состав шлака, % Al2O3 (скорректированный)
    /// </summary>
    public double FinalProcSlagAl2O3
    {
        get
        {
            return ProjectProcSlagAl2O3 + (BaseSlag.Al2O3 - MassOfOxSlagAl2O3Proc);
        }
    }

    /// <summary>
    /// Состав шлака, % MgO (скорректированный)
    /// </summary>
    public double FinalProcSlagMgO
    {
        get
        {
            return ProjectProcSlagMgO + (BaseSlag.MgO - MassOfOxSlagMgOProc);
        }
    }

    /// <summary>
    /// Состав шлака, % S (скорректированный)
    /// </summary>
    public double FinalProcSlagS
    {
        get
        {
            return 0;
        }
    }

    /// <summary>
    /// Состав шлака, % TiO2 (скорректированный)
    /// </summary>
    public double FinalProcSlagTiO2
    {
        get
        {
            return 0;
        }
    }

    #endregion

    public double FinalOsnovnost1
    {
        get
        {
            return (FinalProcSlagCaO / FinalProcSlagSiO2);
        }
    }

    public double FinalOsnovnost2
    {
        get
        {
            return (FinalProcSlagCaO + FinalProcSlagMgO) / FinalProcSlagSiO2;
        }
    }

    public double FinalOsnovnost3
    {
        get
        {
            return (FinalProcSlagCaO + FinalProcSlagMgO) / (FinalProcSlagSiO2 + FinalProcSlagAl2O3);
        }
    }

    #endregion
}
