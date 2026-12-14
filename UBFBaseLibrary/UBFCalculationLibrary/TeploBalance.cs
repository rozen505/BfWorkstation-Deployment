using UBFBaseLibrary;

namespace UBFCalculationLibrary;

public class TeploBalance
{
    #region -- Исходные данные

    #region --- Геометрические параметры доменной печи

    #region -- Полезный объем печи, м3
    protected double _Vp;
    protected double _VpMin = 0d;
    protected double _VpMax = 10000d;
    /// <summary>
    /// Полезный объем печи, м3
    /// </summary>  
    public double Vp
    {
        get { return _Vp; }
        set
        {
            if (value < _VpMin || value > _VpMax)
                throw new ArgumentException("Ошибка ввода Полезный объем печи, м3", "Vp");
            else if (_Vp != value)
                _Vp = value;
        }
    }

    /// <summary>
    /// Ограничение на минимум: Полезный объем печи, м3
    /// </summary>  
    public double VpMin
    {
        get { return _VpMin; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "VpMin");
            else if (_VpMin != value)
                _VpMin = value;
        }
    }

    /// <summary>
    /// Ограничение на максимум: Полезный объем печи, м3
    /// </summary>  
    public double VpMax
    {
        get { return _VpMax; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "VpMax");
            else if (_VpMax != value)
                _VpMax = value;
        }
    }

    #endregion

    /// <summary>
    /// Диаметр распара, м
    /// </summary>
    public double D_Raspar { get; set; }

    /// <summary>
    /// Диаметр колошника, м
    /// </summary>
    public double D_Kol { get; set; }

    #endregion

    #region --- Жидкие продукты доменной плавки: чугун

    #region -- Содержание кремния в чугуне, [Si], % (масс.)
    protected double _SiChugPr;
    protected double _SiChugPrMin = 0d;
    protected double _SiChugPrMax = 100d;
    /// <summary>
    /// Содержание кремния в чугуне, [Si], % (масс.)
    /// </summary>  
    public double SiChugPr
    {
        get { return _SiChugPr; }
        set
        {
            if (value < _SiChugPrMin || value > _SiChugPrMax)
                throw new ArgumentException("Ошибка ввода Содержание кремния в чугуне, [Si], % (масс.)", "SiChugPr");
            else if (_SiChugPr != value)
                _SiChugPr = value;
        }
    }

    /// <summary>
    /// Ограничение на минимум: Содержание кремния в чугуне, [Si], % (масс.)
    /// </summary>  
    public double SiChugPrMin
    {
        get { return _SiChugPrMin; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "SiChugPrMin");
            else if (_SiChugPrMin != value)
                _SiChugPrMin = value;
        }
    }

    /// <summary>
    /// Ограничение на максимум: Содержание кремния в чугуне, [Si], % (масс.)
    /// </summary>  
    public double SiChugPrMax
    {
        get { return _SiChugPrMax; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "SiChugPrMax");
            else if (_SiChugPrMax != value)
                _SiChugPrMax = value;
        }
    }

    #endregion
    #region -- Содержание марганца в чугуне, [Mn], % (масс.)
    protected double _MnChugPr;
    protected double _MnChugPrMin = 0d;
    protected double _MnChugPrMax = 100d;
    /// <summary>
    /// Содержание марганца в чугуне, [Mn], % (масс.)
    /// </summary>  
    public double MnChugPr
    {
        get { return _MnChugPr; }
        set
        {
            if (value < _MnChugPrMin || value > _MnChugPrMax)
                throw new ArgumentException("Ошибка ввода Содержание марганца в чугуне, [Mn], % (масс.)", "MnChugPr");
            else if (_MnChugPr != value)
                _MnChugPr = value;
        }
    }

    /// <summary>
    /// Ограничение на минимум: Содержание марганца в чугуне, [Mn], % (масс.)
    /// </summary>  
    public double MnChugPrMin
    {
        get { return _MnChugPrMin; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "MnChugPrMin");
            else if (_MnChugPrMin != value)
                _MnChugPrMin = value;
        }
    }

    /// <summary>
    /// Ограничение на максимум: Содержание марганца в чугуне, [Mn], % (масс.)
    /// </summary>  
    public double MnChugPrMax
    {
        get { return _MnChugPrMax; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "MnChugPrMax");
            else if (_MnChugPrMax != value)
                _MnChugPrMax = value;
        }
    }

    #endregion
    #region -- Содержание серы в чугуне, [S], % (масс.)
    protected double _SChugPr;
    protected double _SChugPrMin = 0d;
    protected double _SChugPrMax = 100d;
    /// <summary>
    /// Содержание серы в чугуне, [S], % (масс.)
    /// </summary>  
    public double SChugPr
    {
        get { return _SChugPr; }
        set
        {
            if (value < _SChugPrMin || value > _SChugPrMax)
                throw new ArgumentException("Ошибка ввода Содержание серы в чугуне, [S], % (масс.)", "SChugPr");
            else if (_SChugPr != value)
                _SChugPr = value;
        }
    }

    /// <summary>
    /// Ограничение на минимум: Содержание серы в чугуне, [S], % (масс.)
    /// </summary>  
    public double SChugPrMin
    {
        get { return _SChugPrMin; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "SChugPrMin");
            else if (_SChugPrMin != value)
                _SChugPrMin = value;
        }
    }

    /// <summary>
    /// Ограничение на максимум: Содержание серы в чугуне, [S], % (масс.)
    /// </summary>  
    public double SChugPrMax
    {
        get { return _SChugPrMax; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "SChugPrMax");
            else if (_SChugPrMax != value)
                _SChugPrMax = value;
        }
    }

    #endregion
    #region -- Содержание фосфора в чугуне, [P], % (масс.)
    protected double _PChugPr;
    protected double _PChugPrMin = 0d;
    protected double _PChugPrMax = 100d;
    /// <summary>
    /// Содержание фосфора в чугуне, [P], % (масс.)
    /// </summary>  
    public double PChugPr
    {
        get { return _PChugPr; }
        set
        {
            if (value < _PChugPrMin || value > _PChugPrMax)
                throw new ArgumentException("Ошибка ввода Содержание фосфора в чугуне, [P], % (масс.)", "PChugPr");
            else if (_PChugPr != value)
                _PChugPr = value;
        }
    }

    /// <summary>
    /// Ограничение на минимум: Содержание фосфора в чугуне, [P], % (масс.)
    /// </summary>  
    public double PChugPrMin
    {
        get { return _PChugPrMin; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "PChugPrMin");
            else if (_PChugPrMin != value)
                _PChugPrMin = value;
        }
    }

    /// <summary>
    /// Ограничение на максимум: Содержание фосфора в чугуне, [P], % (масс.)
    /// </summary>  
    public double PChugPrMax
    {
        get { return _PChugPrMax; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "PChugPrMax");
            else if (_PChugPrMax != value)
                _PChugPrMax = value;
        }
    }

    #endregion
    #region -- Содержание титана в чугуне, [Ti], % (масс.)
    protected double _TiChugPr;
    protected double _TiChugPrMin = 0d;
    protected double _TiChugPrMax = 100d;
    /// <summary>
    /// Содержание титана в чугуне, [Ti], % (масс.)
    /// </summary>  
    public double TiChugPr
    {
        get { return _TiChugPr; }
        set
        {
            if (value < _TiChugPrMin || value > _TiChugPrMax)
                throw new ArgumentException("Ошибка ввода Содержание титана в чугуне, [Ti], % (масс.)", "TiChugPr");
            else if (_TiChugPr != value)
                _TiChugPr = value;
        }
    }

    /// <summary>
    /// Ограничение на минимум: Содержание титана в чугуне, [Ti], % (масс.)
    /// </summary>  
    public double TiChugPrMin
    {
        get { return _TiChugPrMin; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "TiChugPrMin");
            else if (_TiChugPrMin != value)
                _TiChugPrMin = value;
        }
    }

    /// <summary>
    /// Ограничение на максимум: Содержание титана в чугуне, [Ti], % (масс.)
    /// </summary>  
    public double TiChugPrMax
    {
        get { return _TiChugPrMax; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "TiChugPrMax");
            else if (_TiChugPrMax != value)
                _TiChugPrMax = value;
        }
    }

    #endregion
    #region -- Содержание хрома в чугуне, [Cr],% (масс.)
    protected double _CrChugPr;
    protected double _CrChugPrMin = 0d;
    protected double _CrChugPrMax = 100d;
    /// <summary>
    /// Содержание хрома в чугуне, [Cr],% (масс.)
    /// </summary>  
    public double CrChugPr
    {
        get { return _CrChugPr; }
        set
        {
            if (value < _CrChugPrMin || value > _CrChugPrMax)
                throw new ArgumentException("Ошибка ввода Содержание хрома в чугуне, [Cr],% (масс.)", "CrChugPr");
            else if (_CrChugPr != value)
                _CrChugPr = value;
        }
    }

    /// <summary>
    /// Ограничение на минимум: Содержание хрома в чугуне, [Cr],% (масс.)
    /// </summary>  
    public double CrChugPrMin
    {
        get { return _CrChugPrMin; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "CrChugPrMin");
            else if (_CrChugPrMin != value)
                _CrChugPrMin = value;
        }
    }

    /// <summary>
    /// Ограничение на максимум: Содержание хрома в чугуне, [Cr],% (масс.)
    /// </summary>  
    public double CrChugPrMax
    {
        get { return _CrChugPrMax; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "CrChugPrMax");
            else if (_CrChugPrMax != value)
                _CrChugPrMax = value;
        }
    }

    #endregion
    #region -- Содержание ванадия в чугуне, [V],% (масс.)
    protected double _VChugPr;
    protected double _VChugPrMin = 0d;
    protected double _VChugPrMax = 100d;
    /// <summary>
    /// Содержание ванадия в чугуне, [V],% (масс.)   
    /// </summary>  
    public double VChugPr
    {
        get { return _VChugPr; }
        set
        {
            if (value < _VChugPrMin || value > _VChugPrMax)
                throw new ArgumentException("Ошибка ввода Содержание ванадия в чугуне, [V],% (масс.) ", "VChugPr");
            else if (_VChugPr != value)
                _VChugPr = value;
        }
    }

    /// <summary>
    /// Ограничение на минимум: Содержание ванадия в чугуне, [V],% (масс.)   
    /// </summary>  
    public double VChugPrMin
    {
        get { return _VChugPrMin; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "VChugPrMin");
            else if (_VChugPrMin != value)
                _VChugPrMin = value;
        }
    }

    /// <summary>
    /// Ограничение на максимум: Содержание ванадия в чугуне, [V],% (масс.)   
    /// </summary>  
    public double VChugPrMax
    {
        get { return _VChugPrMax; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "VChugPrMax");
            else if (_VChugPrMax != value)
                _VChugPrMax = value;
        }
    }

    #endregion
    #region -- Содержание углерода в чугуне, [C], % (масс.)
    protected double _CChugPr;
    protected double _CChugPrMin = 0d;
    protected double _CChugPrMax = 100d;
    /// <summary>
    /// Содержание углерода в чугуне, [C], % (масс.)  
    /// </summary>  
    public double CChugPr
    {
        get { return _CChugPr; }
        set
        {
            if (value < _CChugPrMin || value > _CChugPrMax)
                throw new ArgumentException("Ошибка ввода Содержание углерода в чугуне, [C], % (масс.)", "CChugPr");
            else if (_CChugPr != value)
                _CChugPr = value;
        }
    }

    /// <summary>
    /// Ограничение на минимум: Содержание углерода в чугуне, [C], % (масс.)   
    /// </summary>  
    public double CChugPrMin
    {
        get { return _CChugPrMin; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "CChugPrMin");
            else if (_CChugPrMin != value)
                _CChugPrMin = value;
        }
    }

    /// <summary>
    /// Ограничение на максимум: Содержание углерода в чугуне, [C], % (масс.)
    /// </summary>  
    public double CChugPrMax
    {
        get { return _CChugPrMax; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "CChugPrMax");
            else if (_CChugPrMax != value)
                _CChugPrMax = value;
        }
    }

    #endregion
    #region -- Температура чугуна, °С
    protected double _TChug;
    protected double _TChugMin = 0d;
    protected double _TChugMax = 2000d;
    /// <summary>
    /// Температура чугуна, °С 
    /// </summary>  
    public double TChug
    {
        get { return _TChug; }
        set
        {
            if (value < _TChugMin || value > _TChugMax)
                throw new ArgumentException("Ошибка ввода Температура чугуна, °С", "TChug");
            else if (_TChug != value)
                _TChug = value;
        }
    }

    /// <summary>
    /// Ограничение на минимум: Температура чугуна, °С   
    /// </summary>  
    public double TChugMin
    {
        get { return _TChugMin; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "TChugMin");
            else if (_TChugMin != value)
                _TChugMin = value;
        }
    }

    /// <summary>
    /// Ограничение на максимум: Температура чугуна, °С
    /// </summary>  
    public double TChugMax
    {
        get { return _TChugMax; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "TChugMax");
            else if (_TChugMax != value)
                _TChugMax = value;
        }
    }

    #endregion

    #region -- Теплоемкость чугуна, кДж/(кг*К)
    protected double _CChug;
    protected double _CChugMin = 0d;
    protected double _CChugMax = 2000d;
    /// <summary>
    /// Теплоемкость чугуна, кДж/(кг*К)
    /// </summary>  
    public double CChug
    {
        get { return _CChug; }
        set
        {
            if (value < _CChugMin || value > _CChugMax)
                throw new ArgumentException("Ошибка ввода Теплоемкость чугуна, кДж/(кг*К)", "CChug");
            else if (_CChug != value)
                _CChug = value;
        }
    }

    /// <summary>
    /// Ограничение на минимум: Теплоемкость чугуна, кДж/(кг*К)   
    /// </summary>  
    public double CChugMin
    {
        get { return _CChugMin; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "CChugMin");
            else if (_CChugMin != value)
                _CChugMin = value;
        }
    }

    /// <summary>
    /// Ограничение на максимум: Теплоемкость чугуна, кДж/(кг*К)
    /// </summary>  
    public double CChugMax
    {
        get { return _CChugMax; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "CChugMax");
            else if (_CChugMax != value)
                _CChugMax = value;
        }
    }

    #endregion

    #endregion

    #region --- Режимные параметры

    #region -- Суточная производительность доменной печи, т/сут.
    protected double _P;
    protected double _PMin = 0d;
    protected double _PMax = 10000d;
    /// <summary>
    /// Суточная производительность доменной печи, т/сут.
    /// </summary>  
    public double P
    {
        get { return _P; }
        set
        {
            if (value < _PMin || value > _PMax)
                throw new ArgumentException("Ошибка ввода Суточная производительность доменной печи, т/сут.", "P");
            else if (_P != value)
                _P = value;
        }
    }

    /// <summary>
    /// Ограничение на минимум: Суточная производительность доменной печи, т/сут.
    /// </summary>  
    public double PMin
    {
        get { return _PMin; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "PMin");
            else if (_PMin != value)
                _PMin = value;
        }
    }

    /// <summary>
    /// Ограничение на максимум: Суточная производительность доменной печи, т/сут.
    /// </summary>  
    public double PMax
    {
        get { return _PMax; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "PMax");
            else if (_PMax != value)
                _PMax = value;
        }
    }

    #endregion

    #region -- Тепловые потери доменной печи при интенсивности плавки J=1 (в диапазоне 837-1257), кДж/кг чугуна
    protected double _J0;
    protected double _J0Min = 837d;
    protected double _J0Max = 1257d;
    /// <summary>
    /// Тепловые потери доменной печи при интенсивности плавки J=1 (в диапазоне 837-1257)
    /// </summary>  
    public double J0
    {
        get { return _J0; }
        set
        {
            if (value < _J0Min || value > _J0Max)
                throw new ArgumentException("Ошибка ввода Тепловые потери доменной печи при интенсивности плавки J=1 (в диапазоне 837-1257), кДж/кг чугуна", "J0");
            else if (_J0 != value)
                _J0 = value;
        }
    }

    /// <summary>
    /// Ограничение на минимум: Тепловые потери доменной печи при интенсивности плавки J=1 (в диапазоне 837-1257), кДж/кг чугуна
    /// </summary>  
    public double J0Min
    {
        get { return _J0Min; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "J0Min");
            else if (_J0Min != value)
                _J0Min = value;
        }
    }

    /// <summary>
    /// Ограничение на максимум: Тепловые потери доменной печи при интенсивности плавки J=1 (в диапазоне 837-1257)
    /// </summary>  
    public double J0Max
    {
        get { return _J0Max; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "J0Max");
            else if (_J0Max != value)
                _J0Max = value;
        }
    }

    #endregion

    /// <summary>
    /// Температура резервной зоны, &deg;C
    /// </summary>
    public double TempRezervZona { get; set; }

    #endregion

    #region --- Определение характеристик кокса

    #region -- Удельный расход кокса, кг/т чугуна
    protected double _UKoks;
    protected double _UKoksMin = 0d;
    protected double _UKoksMax = 1000d;
    /// <summary>
    /// Удельный расход кокса, кг/т чугуна
    /// </summary>  
    public double UKoks
    {
        get { return _UKoks; }
        set
        {
            if (value < _UKoksMin || value > _UKoksMax)
                throw new ArgumentException("Ошибка ввода Удельный расход кокса, кг/т чугуна ", "UKoks");
            else if (_UKoks != value)
                _UKoks = value;
        }
    }

    /// <summary>
    /// Ограничение на минимум: Удельный расход кокса, кг/т чугуна 
    /// </summary>  
    public double UKoksMin
    {
        get { return _UKoksMin; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "UKoksMin");
            else if (_UKoksMin != value)
                _UKoksMin = value;
        }
    }

    /// <summary>
    /// Ограничение на максимум: Удельный расход кокса, кг/т чугуна 
    /// </summary>  
    public double UKoksMax
    {
        get { return _UKoksMax; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "UKoksMax");
            else if (_UKoksMax != value)
                _UKoksMax = value;
        }
    }

    #endregion

    #region -- Зола кокса (А), %
    protected double _ZolaKoksPr;
    protected double _ZolaKoksPrMin = 0d;
    protected double _ZolaKoksPrMax = 1000d;
    /// <summary>
    /// Зола кокса (А), %
    /// </summary>  
    public double ZolaKoksPr
    {
        get { return _ZolaKoksPr; }
        set
        {
            if (value < _ZolaKoksPrMin || value > _ZolaKoksPrMax)
                throw new ArgumentException("Ошибка ввода Зола кокса (А), %", "ZolaKoksPr");
            else if (_ZolaKoksPr != value)
                _ZolaKoksPr = value;
        }
    }

    /// <summary>
    /// Ограничение на минимум: Зола кокса (А), %
    /// </summary>  
    public double ZolaKoksPrMin
    {
        get { return _ZolaKoksPrMin; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "ZolaKoksPrMin");
            else if (_ZolaKoksPrMin != value)
                _ZolaKoksPrMin = value;
        }
    }

    /// <summary>
    /// Ограничение на максимум: Зола кокса (А), %
    /// </summary>  
    public double ZolaKoksPrMax
    {
        get { return _ZolaKoksPrMax; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "ZolaKoksPrMax");
            else if (_ZolaKoksPrMax != value)
                _ZolaKoksPrMax = value;
        }
    }

    #endregion

    #region -- Сера кокса (Sк), %
    protected double _SKoksPr;
    protected double _SKoksPrMin = 0d;
    protected double _SKoksPrMax = 1000d;
    /// <summary>
    /// Сера кокса (Sк), %
    /// </summary>  
    public double SKoksPr
    {
        get { return _SKoksPr; }
        set
        {
            if (value < _SKoksPrMin || value > _SKoksPrMax)
                throw new ArgumentException("Ошибка ввода Сера кокса (Sк), %", "SKoksPr");
            else if (_SKoksPr != value)
                _SKoksPr = value;
        }
    }

    /// <summary>
    /// Ограничение на минимум: Сера кокса (Sк), % 
    /// </summary>  
    public double SKoksPrMin
    {
        get { return _SKoksPrMin; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "SKoksPrMin");
            else if (_SKoksPrMin != value)
                _SKoksPrMin = value;
        }
    }

    /// <summary>
    /// Ограничение на максимум: Сера кокса (Sк), %
    /// </summary>  
    public double SKoksPrMax
    {
        get { return _SKoksPrMax; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "SKoksPrMax");
            else if (_SKoksPrMax != value)
                _SKoksPrMax = value;
        }
    }

    #endregion

    #region -- Летучие кокса (Л), %
    protected double _LetKoksPr;
    protected double _LetKoksPrMin = 0d;
    protected double _LetKoksPrMax = 1000d;
    /// <summary>
    /// Летучие кокса (Л), %
    /// </summary>  
    public double LetKoksPr
    {
        get { return _LetKoksPr; }
        set
        {
            if (value < _LetKoksPrMin || value > _LetKoksPrMax)
                throw new ArgumentException("Ошибка ввода Летучие кокса (Л), %", "LetKoksPr");
            else if (_LetKoksPr != value)
                _LetKoksPr = value;
        }
    }

    /// <summary>
    /// Ограничение на минимум: Летучие кокса (Л), %
    /// </summary>  
    public double LetKoksPrMin
    {
        get { return _LetKoksPrMin; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "LetKoksPrMin");
            else if (_LetKoksPrMin != value)
                _LetKoksPrMin = value;
        }
    }

    /// <summary>
    /// Ограничение на максимум: Летучие кокса (Л), %
    /// </summary>  
    public double LetKoksPrMax
    {
        get { return _LetKoksPrMax; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "LetKoksPrMax");
            else if (_LetKoksPrMax != value)
                _LetKoksPrMax = value;
        }
    }

    #endregion

    #region -- Влага кокса (W), %
    protected double _VlagaKoksPr;
    protected double _VlagaKoksPrMin = 0d;
    protected double _VlagaKoksPrMax = 1000d;
    /// <summary>
    /// Влага кокса (W), %
    /// </summary>  
    public double VlagaKoksPr
    {
        get { return _VlagaKoksPr; }
        set
        {
            if (value < _VlagaKoksPrMin || value > _VlagaKoksPrMax)
                throw new ArgumentException("Ошибка ввода Влага кокса (W), %", "VlagaKoksPr");
            else if (_VlagaKoksPr != value)
                _VlagaKoksPr = value;
        }
    }

    /// <summary>
    /// Ограничение на минимум: Влага кокса (W), %
    /// </summary>  
    public double VlagaKoksPrMin
    {
        get { return _VlagaKoksPrMin; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "VlagaKoksPrMin");
            else if (_VlagaKoksPrMin != value)
                _VlagaKoksPrMin = value;
        }
    }

    /// <summary>
    /// Ограничение на максимум: Влага кокса (W), %
    /// </summary>  
    public double VlagaKoksPrMax
    {
        get { return _VlagaKoksPrMax; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "VlagaKoksPrMax");
            else if (_VlagaKoksPrMax != value)
                _VlagaKoksPrMax = value;
        }
    }

    #endregion

    /// <summary>
    /// Теплоемкость кокса, кДж/(кг* К)
    /// </summary>
    public double Teploemk_Koks { get; set; }

    #endregion

    #region --- Параметры дутья

    #region -- Минутный расход дутья (по показаниям КИП), м3/мин.
    protected double _VDutKIP;
    protected double _VDutKIPMin = 0d;
    protected double _VDutKIPMax = 10000d;
    /// <summary>
    /// Минутный расход дутья (по показаниям КИП), м3/мин.
    /// </summary>  
    public double VDutKIP
    {
        get { return _VDutKIP; }
        set
        {
            if (value < _VDutKIPMin || value > _VDutKIPMax)
                throw new ArgumentException("Ошибка ввода Минутный расход дутья (по показаниям КИП), м3/мин.", "VDutKIP");
            else if (_VDutKIP != value)
                _VDutKIP = value;
        }
    }

    /// <summary>
    /// Ограничение на минимум: Минутный расход дутья (по показаниям КИП), м3/мин.
    /// </summary>  
    public double VDutKIPMin
    {
        get { return _VDutKIPMin; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "VDutKIPMin");
            else if (_VDutKIPMin != value)
                _VDutKIPMin = value;
        }
    }

    /// <summary>
    /// Ограничение на максимум: Минутный расход дутья (по показаниям КИП), м3/мин.
    /// </summary>  
    public double VDutKIPMax
    {
        get { return _VDutKIPMax; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "VDutKIPMax");
            else if (_VDutKIPMax != value)
                _VDutKIPMax = value;
        }
    }

    #endregion
    #region -- Температура дутья, °С
    protected double _TDut;
    protected double _TDutMin = 0d;
    protected double _TDutMax = 2000d;
    /// <summary>
    /// Температура дутья, °С
    /// </summary>  
    public double TDut
    {
        get { return _TDut; }
        set
        {
            if (value < _TDutMin || value > _TDutMax)
                throw new ArgumentException("Ошибка ввода Температура дутья, °С", "TDut");
            else if (_TDut != value)
                _TDut = value;
        }
    }

    /// <summary>
    /// Ограничение на минимум: Температура дутья, °С
    /// </summary>  
    public double TDutMin
    {
        get { return _TDutMin; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "TDutMin");
            else if (_TDutMin != value)
                _TDutMin = value;
        }
    }

    /// <summary>
    /// Ограничение на максимум: Температура дутья, °С
    /// </summary>  
    public double TDutMax
    {
        get { return _TDutMax; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "TDutMax");
            else if (_TDutMax != value)
                _TDutMax = value;
        }
    }

    #endregion
    #region -- Естественная влажность дутья (зависит от времени года), г/м3
    protected double _VlagaDutEst;
    protected double _VlagaDutEstMin = 0d;
    protected double _VlagaDutEstMax = 20d;
    /// <summary>
    /// Естественная влажность дутья (зависит от времени года), г/м3
    /// </summary>  
    public double VlagaDutEst
    {
        get { return _VlagaDutEst; }
        set
        {
            if (value < _VlagaDutEstMin || value > _VlagaDutEstMax)
                throw new ArgumentException("Ошибка ввода Естественная влажность дутья (зависит от времени года), г/м3", "VlagaDutEst");
            else if (_VlagaDutEst != value)
                _VlagaDutEst = value;
        }
    }

    /// <summary>
    /// Ограничение на минимум: Естественная влажность дутья (зависит от времени года), г/м3
    /// </summary>  
    public double VlagaDutEstMin
    {
        get { return _VlagaDutEstMin; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "VlagaDutEstMin");
            else if (_VlagaDutEstMin != value)
                _VlagaDutEstMin = value;
        }
    }

    /// <summary>
    /// Ограничение на максимум: Естественная влажность дутья (зависит от времени года), г/м3
    /// </summary>  
    public double VlagaDutEstMax
    {
        get { return _VlagaDutEstMax; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "VlagaDutEstMax");
            else if (_VlagaDutEstMax != value)
                _VlagaDutEstMax = value;
        }
    }

    #endregion
    #region -- Влажность дутья, г/м3
    protected double _VlagaDut;
    protected double _VlagaDutMin = 0d;
    protected double _VlagaDutMax = 20d;
    /// <summary>
    /// Влажность дутья, г/м3
    /// </summary>  
    public double VlagaDut
    {
        get { return _VlagaDut; }
        set
        {
            if (value < _VlagaDutMin || value > _VlagaDutMax)
                throw new ArgumentException("Ошибка ввода Влажность дутья, г/м3", "VlagaDut");
            else if (_VlagaDut != value)
                _VlagaDut = value;
        }
    }

    /// <summary>
    /// Ограничение на минимум: Влажность дутья, г/м3
    /// </summary>  
    public double VlagaDutMin
    {
        get { return _VlagaDutMin; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "VlagaDutMin");
            else if (_VlagaDutMin != value)
                _VlagaDutMin = value;
        }
    }

    /// <summary>
    /// Ограничение на максимум: Влажность дутья, г/м3
    /// </summary>  
    public double VlagaDutMax
    {
        get { return _VlagaDutMax; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "VlagaDutMax");
            else if (_VlagaDutMax != value)
                _VlagaDutMax = value;
        }
    }

    #endregion
    #region -- Содержание кислорода в дутье, %
    protected double _O2Dut;
    protected double _O2DutMin = 0d;
    protected double _O2DutMax = 50d;
    /// <summary>
    /// Содержание кислорода в дутье, %
    /// </summary>  
    public double O2Dut
    {
        get { return _O2Dut; }
        set
        {
            if (value < _O2DutMin || value > _O2DutMax)
                throw new ArgumentException("Ошибка ввода Содержание кислорода в дутье, %", "O2Dut");
            else if (_O2Dut != value)
                _O2Dut = value;
        }
    }

    /// <summary>
    /// Ограничение на минимум: Содержание кислорода в дутье, %
    /// </summary>  
    public double O2DutMin
    {
        get { return _O2DutMin; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "O2DutMin");
            else if (_O2DutMin != value)
                _O2DutMin = value;
        }
    }

    /// <summary>
    /// Ограничение на максимум: Содержание кислорода в дутье, %
    /// </summary>  
    public double O2DutMax
    {
        get { return _O2DutMax; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "O2DutMax");
            else if (_O2DutMax != value)
                _O2DutMax = value;
        }
    }

    #endregion
    #region -- Расход природного газа, м3/т чугуна
    protected double _VCH4Ud;
    protected double _VCH4UdMin = 0d;
    protected double _VCH4UdMax = 300d;
    /// <summary>
    /// Расход природного газа, м3/т чугуна
    /// </summary>  
    public double VCH4Ud
    {
        get { return _VCH4Ud; }
        set
        {
            if (value < _VCH4UdMin || value > _VCH4UdMax)
                throw new ArgumentException("Ошибка ввода Расход природного газа, м3/т чугуна", "VCH4Ud");
            else if (_VCH4Ud != value)
                _VCH4Ud = value;
        }
    }

    /// <summary>
    /// Ограничение на минимум: Расход природного газа, м3/т чугуна
    /// </summary>  
    public double VCH4UdMin
    {
        get { return _VCH4UdMin; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "VCH4UdMin");
            else if (_VCH4UdMin != value)
                _VCH4UdMin = value;
        }
    }

    /// <summary>
    /// Ограничение на максимум: Расход природного газа, м3/т чугуна
    /// </summary>  
    public double VCH4UdMax
    {
        get { return _VCH4UdMax; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "VCH4UdMax");
            else if (_VCH4UdMax != value)
                _VCH4UdMax = value;
        }
    }

    #endregion
    #region -- Состав природного газа: CH4, %
    protected double _CH4_in_prir_gaz;
    protected double _CH4_in_prir_gazMin = 0d;
    protected double _CH4_in_prir_gazMax = 100d;
    /// <summary>
    /// Состав природного газа: CH4, %
    /// </summary>  
    public double CH4_in_prir_gaz
    {
        get { return _CH4_in_prir_gaz; }
        set
        {
            if (value < _CH4_in_prir_gazMin || value > _CH4_in_prir_gazMax)
                throw new ArgumentException("Ошибка ввода Состав природного газа: CH4, %", "CH4_in_prir_gaz");
            else if (_CH4_in_prir_gaz != value)
                _CH4_in_prir_gaz = value;
        }
    }

    /// <summary>
    /// Ограничение на минимум: Состав природного газа: CH4, %
    /// </summary>  
    public double CH4_in_prir_gazMin
    {
        get { return _CH4_in_prir_gazMin; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "CH4_in_prir_gazMin");
            else if (_CH4_in_prir_gazMin != value)
                _CH4_in_prir_gazMin = value;
        }
    }

    /// <summary>
    /// Ограничение на максимум: Состав природного газа: CH4, %
    /// </summary>  
    public double CH4_in_prir_gazMax
    {
        get { return _CH4_in_prir_gazMax; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "CH4_in_prir_gazMax");
            else if (_CH4_in_prir_gazMax != value)
                _CH4_in_prir_gazMax = value;
        }
    }

    #endregion
    #region -- Состав природного газа: C2H6, %
    protected double _C2H6_in_prir_gaz;
    protected double _C2H6_in_prir_gazMin = 0d;
    protected double _C2H6_in_prir_gazMax = 100d;
    /// <summary>
    /// Состав природного газа: C2H6, %
    /// </summary>  
    public double C2H6_in_prir_gaz
    {
        get { return _C2H6_in_prir_gaz; }
        set
        {
            if (value < _C2H6_in_prir_gazMin || value > _C2H6_in_prir_gazMax)
                throw new ArgumentException("Ошибка ввода Состав природного газа: C2H6, %", "C2H6_in_prir_gaz");
            else if (_C2H6_in_prir_gaz != value)
                _C2H6_in_prir_gaz = value;
        }
    }

    /// <summary>
    /// Ограничение на минимум: Состав природного газа: C2H6, %
    /// </summary>  
    public double C2H6_in_prir_gazMin
    {
        get { return _C2H6_in_prir_gazMin; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "C2H6_in_prir_gazMin");
            else if (_C2H6_in_prir_gazMin != value)
                _C2H6_in_prir_gazMin = value;
        }
    }

    /// <summary>
    /// Ограничение на максимум: Состав природного газа: C2H6, %
    /// </summary>  
    public double C2H6_in_prir_gazMax
    {
        get { return _C2H6_in_prir_gazMax; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "C2H6_in_prir_gazMax");
            else if (_C2H6_in_prir_gazMax != value)
                _C2H6_in_prir_gazMax = value;
        }
    }

    #endregion
    #region -- Состав природного газа: CO2, %
    protected double _CO2_in_prir_gaz;
    protected double _CO2_in_prir_gazMin = 0d;
    protected double _CO2_in_prir_gazMax = 100d;
    /// <summary>
    /// Состав природного газа: CO2, %
    /// </summary>  
    public double CO2_in_prir_gaz
    {
        get { return _CO2_in_prir_gaz; }
        set
        {
            if (value < _CO2_in_prir_gazMin || value > _CO2_in_prir_gazMax)
                throw new ArgumentException("Ошибка ввода Состав природного газа: CO2, %", "CO2_in_prir_gaz");
            else if (_CO2_in_prir_gaz != value)
                _CO2_in_prir_gaz = value;
        }
    }

    /// <summary>
    /// Ограничение на минимум: Состав природного газа: CO2, %
    /// </summary>  
    public double CO2_in_prir_gazMin
    {
        get { return _CO2_in_prir_gazMin; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "CO2_in_prir_gazMin");
            else if (_CO2_in_prir_gazMin != value)
                _CO2_in_prir_gazMin = value;
        }
    }

    /// <summary>
    /// Ограничение на максимум: Состав природного газа: CO2, %
    /// </summary>  
    public double CO2_in_prir_gazMax
    {
        get { return _CO2_in_prir_gazMax; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "CO2_in_prir_gazMax");
            else if (_CO2_in_prir_gazMax != value)
                _CO2_in_prir_gazMax = value;
        }
    }

    #endregion
    #region ---Содержание С в природном газе (состоит из одного СН4), м3/м3
    protected double _C_prir_gaz;
    protected double _C_prir_gazMin = 0d;
    protected double _C_prir_gazMax = 50d;
    public double C_prir_gaz
    {
        get { return _C_prir_gaz; }
        set
        {
            if (value < _C_prir_gazMin || value > _C_prir_gazMax)
                throw new ArgumentException("Ошибка ввода: Содержание С в природном газе (состоит из одного СН4)", "C_prir_gaz");
            else if (_C_prir_gaz != value)
                _C_prir_gaz = value;
        }
    }
    #endregion
    #region ---Содержание Н2 в природном газе (состоит из одного СН4), м3/м3
    protected double _H2_prir_gaz;
    protected double _H2_prir_gazMin = 0d;
    protected double _H2_prir_gazMax = 100d;
    public double H2_prir_gaz
    {
        get { return _H2_prir_gaz; }
        set
        {
            if (value < _H2_prir_gazMin || value > _H2_prir_gazMax)
                throw new ArgumentException("Ошибка ввода: Содержание  Н2 в природном газе (состоит из одного СН4)", "H2_prir_gaz");
            else if (_H2_prir_gaz != value)
                _H2_prir_gaz = value;
        }
    }
    #endregion
    #endregion --- Параметры дутья

    #region --- Параметры известняка
    #region -- Удельный расход известняка, кг/т чугуна
    protected double _UIzvest;
    protected double _UIzvestMin = 0d;
    protected double _UIzvestMax = 1000d;
    /// <summary>
    /// Удельный расход известняка, кг/т чугуна 
    /// </summary>  
    public double UIzvest
    {
        get { return _UIzvest; }
        set
        {
            if (value < _UIzvestMin || value > _UIzvestMax)
                throw new ArgumentException("Ошибка ввода Удельный расход известняка, кг/т чугуна ", "UIzvest");
            else if (_UIzvest != value)
                _UIzvest = value;
        }
    }

    /// <summary>
    /// Ограничение на минимум: Удельный расход известняка, кг/т чугуна 
    /// </summary>  
    public double UIzvestMin
    {
        get { return _UIzvestMin; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "UIzvestMin");
            else if (_UIzvestMin != value)
                _UIzvestMin = value;
        }
    }

    /// <summary>
    /// Ограничение на максимум: Удельный расход известняка, кг/т чугуна 
    /// </summary>  
    public double UIzvestMax
    {
        get { return _UIzvestMax; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "UIzvestMax");
            else if (_UIzvestMax != value)
                _UIzvestMax = value;
        }
    }

    #endregion
    #region -- Содержание влаги в известняке, % масс.
    protected double _VlagaIzvest;
    protected double _VlagaIzvestMin = 0d;
    protected double _VlagaIzvestMax = 1000d;
    /// <summary>
    /// Содержание влаги в известняке, % масс.
    /// </summary>  
    public double VlagaIzvest
    {
        get { return _VlagaIzvest; }
        set
        {
            if (value < _VlagaIzvestMin || value > _VlagaIzvestMax)
                throw new ArgumentException("Ошибка ввода Содержание влаги в известняке, % масс.", "VlagaIzvest");
            else if (_VlagaIzvest != value)
                _VlagaIzvest = value;
        }
    }

    /// <summary>
    /// Ограничение на минимум: Содержание влаги в известняке, % масс.
    /// </summary>  
    public double VlagaIzvestMin
    {
        get { return _VlagaIzvestMin; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "VlagaIzvestMin");
            else if (_VlagaIzvestMin != value)
                _VlagaIzvestMin = value;
        }
    }

    /// <summary>
    /// Ограничение на максимум: Содержание влаги в известняке, % масс.
    /// </summary>  
    public double VlagaIzvestMax
    {
        get { return _VlagaIzvestMax; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "VlagaIzvestMax");
            else if (_VlagaIzvestMax != value)
                _VlagaIzvestMax = value;
        }
    }

    #endregion
    #region -- Потери массы при прокаливании в известняке, % масс.
    protected double _PMPP;
    protected double _PMPPMin = 0d;
    protected double _PMPPMax = 1000d;
    /// <summary>
    /// Потери массы при прокаливании в известняке, % масс. 
    /// </summary>  
    public double PMPP
    {
        get { return _PMPP; }
        set
        {
            if (value < _PMPPMin || value > _PMPPMax)
                throw new ArgumentException("Ошибка ввода Потери массы при прокаливании в известняке, % масс. ", "PMPP");
            else if (_PMPP != value)
                _PMPP = value;
        }
    }

    /// <summary>
    /// Ограничение на минимум: массы при прокаливании в известняке, % масс. 
    /// </summary>  
    public double PMPPMin
    {
        get { return _PMPPMin; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "PMPPMin");
            else if (_PMPPMin != value)
                _PMPPMin = value;
        }
    }

    /// <summary>
    /// Ограничение на максимум: Потери массы при прокаливании в известняке, % масс. 
    /// </summary>  
    public double PMPPMax
    {
        get { return _PMPPMax; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "PMPPMax");
            else if (_PMPPMax != value)
                _PMPPMax = value;
        }
    }

    #endregion
    #endregion --- Параметры известняка

    #region --- Доменный шлак

    #region -- Удельный выход шлака, кг/т чугуна
    protected double _UShlak;
    protected double _UShlakMin = 0d;
    protected double _UShlakMax = 1000d;
    /// <summary>
    /// Удельный выход шлака, кг/т чугуна 
    /// </summary>  
    public double UShlak
    {
        get { return _UShlak; }
        set
        {
            if (value < _UShlakMin || value > _UShlakMax)
                throw new ArgumentException("Ошибка ввода МУдельный выход шлака, кг/т чугуна ", "UShlak");
            else if (_UShlak != value)
                _UShlak = value;
        }
    }

    /// <summary>
    /// Ограничение на минимум: Удельный выход шлака, кг/т чугуна 
    /// </summary>  
    public double UShlakMin
    {
        get { return _UShlakMin; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "UShlakMin");
            else if (_UShlakMin != value)
                _UShlakMin = value;
        }
    }

    /// <summary>
    /// Ограничение на максимум: Удельный выход шлака, кг/т чугуна 
    /// </summary>  
    public double UShlakMax
    {
        get { return _UShlakMax; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "UShlakMax");
            else if (_UShlakMax != value)
                _UShlakMax = value;
        }
    }

    #endregion

    #region -- Содержание серы в шлаке (S), %
    protected double _SShlakPr;
    protected double _SShlakPrMin = 0d;
    protected double _SShlakPrMax = 100d;
    /// <summary>
    /// Содержание серы в шлаке (S), % 
    /// </summary>  
    public double SShlakPr
    {
        get { return _SShlakPr; }
        set
        {
            if (value < _SShlakPrMin || value > _SShlakPrMax)
                throw new ArgumentException("Ошибка ввода Содержание серы в шлаке (S), % ", "SShlakPr");
            else if (_SShlakPr != value)
                _SShlakPr = value;
        }
    }

    /// <summary>
    /// Ограничение на минимум: Содержание серы в шлаке (S), % 
    /// </summary>  
    public double SShlakPrMin
    {
        get { return _SShlakPrMin; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "SShlakPrMin");
            else if (_SShlakPrMin != value)
                _SShlakPrMin = value;
        }
    }

    /// <summary>
    /// Ограничение на максимум: Содержание серы в шлаке (S), % 
    /// </summary>  
    public double SShlakPrMax
    {
        get { return _SShlakPrMax; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "SShlakPrMax");
            else if (_SShlakPrMax != value)
                _SShlakPrMax = value;
        }
    }

    #endregion

    #region -- Теплоемкость шлака, кДж/(кг*К)
    protected double _CShlak;
    protected double _CShlakMin = 0d;
    protected double _CShlakMax = 20d;
    /// <summary>
    /// Теплоемкость шлака, кДж/(кг*К) 
    /// </summary>  
    public double CShlak
    {
        get { return _CShlak; }
        set
        {
            if (value < _CShlakMin || value > _CShlakMax)
                throw new ArgumentException("Ошибка ввода Теплоемкость шлака, кДж/(кг*К) ", "CShlak");
            else if (_CShlak != value)
                _CShlak = value;
        }
    }

    /// <summary>
    /// Ограничение на минимум: Теплоемкость шлака, кДж/(кг*К) 
    /// </summary>  
    public double CShlakMin
    {
        get { return _CShlakMin; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "CShlakMin");
            else if (_CShlakMin != value)
                _CShlakMin = value;
        }
    }

    /// <summary>
    /// Ограничение на максимум: Теплоемкость шлака, кДж/(кг*К) 
    /// </summary>  
    public double CShlakMax
    {
        get { return _CShlakMax; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "CShlakMax");
            else if (_CShlakMax != value)
                _CShlakMax = value;
        }
    }

    #endregion

    #endregion

    #region --- Колошниковый газ

    #region -- Температура колошникового газа, °С
    protected double _TKolGaz;
    protected double _TKolGazMin = 0d;
    protected double _TKolGazMax = 500d;
    /// <summary>
    /// Температура колошникового газа, °С
    /// </summary>  
    public double TKolGaz
    {
        get { return _TKolGaz; }
        set
        {
            if (value < _TKolGazMin || value > _TKolGazMax)
                throw new ArgumentException("Ошибка ввода Температура колошникового газа, °С", "TKolGaz");
            else if (_TKolGaz != value)
                _TKolGaz = value;
        }
    }

    /// <summary>
    /// Ограничение на минимум: Температура колошникового газа, °С
    /// </summary>  
    public double TKolGazMin
    {
        get { return _TKolGazMin; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "TKolGazMin");
            else if (_TKolGazMin != value)
                _TKolGazMin = value;
        }
    }

    /// <summary>
    /// Ограничение на максимум: Температура колошникового газа, °С
    /// </summary>  
    public double TKolGazMax
    {
        get { return _TKolGazMax; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "TKolGazMax");
            else if (_TKolGazMax != value)
                _TKolGazMax = value;
        }
    }

    #endregion
    #region -- Содержание СО2 в колошниковом газе, %
    protected double _CO2KolGaz;
    protected double _CO2KolGazMin = 0d;
    protected double _CO2KolGazMax = 100d;
    /// <summary>
    /// Содержание СО2 в колошниковом газе, %
    /// </summary>  
    public double CO2KolGaz
    {
        get { return _CO2KolGaz; }
        set
        {
            if (value < _CO2KolGazMin || value > _CO2KolGazMax)
                throw new ArgumentException("Ошибка ввода Содержание СО2 в колошниковом газе, %", "CO2KolGaz");
            else if (_CO2KolGaz != value)
                _CO2KolGaz = value;
        }
    }

    /// <summary>
    /// Ограничение на минимум: Содержание СО2 в колошниковом газе, %
    /// </summary>  
    public double CO2KolGazMin
    {
        get { return _CO2KolGazMin; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "CO2KolGazMin");
            else if (_CO2KolGazMin != value)
                _CO2KolGazMin = value;
        }
    }

    /// <summary>
    /// Ограничение на максимум: Содержание СО2 в колошниковом газе, %
    /// </summary>  
    public double CO2KolGazMax
    {
        get { return _CO2KolGazMax; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "CO2KolGazMax");
            else if (_CO2KolGazMax != value)
                _CO2KolGazMax = value;
        }
    }

    #endregion
    #region -- Содержание СО в колошниковом газе, %
    protected double _COKolGaz;
    protected double _COKolGazMin = 0d;
    protected double _COKolGazMax = 100d;
    /// <summary>
    /// Содержание СО в колошниковом газе, %
    /// </summary>  
    public double COKolGaz
    {
        get { return _COKolGaz; }
        set
        {
            if (value < _COKolGazMin || value > _COKolGazMax)
                throw new ArgumentException("Ошибка ввода Содержание СО в колошниковом газе, %", "COKolGaz");
            else if (_COKolGaz != value)
                _COKolGaz = value;
        }
    }

    /// <summary>
    /// Ограничение на минимум: Содержание СО в колошниковом газе, %
    /// </summary>  
    public double COKolGazMin
    {
        get { return _COKolGazMin; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "COKolGazMin");
            else if (_COKolGazMin != value)
                _COKolGazMin = value;
        }
    }

    /// <summary>
    /// Ограничение на максимум: Содержание СО в колошниковом газе, %
    /// </summary>  
    public double COKolGazMax
    {
        get { return _COKolGazMax; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "COKolGazMax");
            else if (_COKolGazMax != value)
                _COKolGazMax = value;
        }
    }

    #endregion
    #region -- Содержание H2 в колошниковом газе, %
    protected double _H2KolGaz;
    protected double _H2KolGazMin = 0d;
    protected double _H2KolGazMax = 100d;
    /// <summary>
    /// Содержание H2 в колошниковом газе, %
    /// </summary>  
    public double H2KolGaz
    {
        get { return _H2KolGaz; }
        set
        {
            if (value < _H2KolGazMin || value > _H2KolGazMax)
                throw new ArgumentException("Ошибка ввода Содержание H2 в колошниковом газе, %", "H2KolGaz");
            else if (_H2KolGaz != value)
                _H2KolGaz = value;
        }
    }

    /// <summary>
    /// Ограничение на минимум: Содержание H2 в колошниковом газе, %
    /// </summary>  
    public double H2KolGazMin
    {
        get { return _H2KolGazMin; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "H2KolGazMin");
            else if (_H2KolGazMin != value)
                _H2KolGazMin = value;
        }
    }

    /// <summary>
    /// Ограничение на максимум: Содержание H2 в колошниковом газе, %
    /// </summary>  
    public double H2KolGazMax
    {
        get { return _H2KolGazMax; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "H2KolGazMax");
            else if (_H2KolGazMax != value)
                _H2KolGazMax = value;
        }
    }

    #endregion
    #region -- Содержание N2 в колошниковом газе, %
    protected double _N2KolGaz;
    protected double _N2KolGazMin = 0d;
    protected double _N2KolGazMax = 100d;
    /// <summary>
    /// Содержание N2 в колошниковом газе, %
    /// </summary>  
    public double N2KolGaz
    {
        get { return _N2KolGaz; }
        set
        {
            if (value < _N2KolGazMin || value > _N2KolGazMax)
                throw new ArgumentException("Ошибка ввода Содержание N2 в колошниковом газе, %", "N2KolGaz");
            else if (_N2KolGaz != value)
                _N2KolGaz = value;
        }
    }

    /// <summary>
    /// Ограничение на минимум: Содержание N2 в колошниковом газе, %
    /// </summary>  
    public double N2KolGazMin
    {
        get { return _N2KolGazMin; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "N2KolGazMin");
            else if (_N2KolGazMin != value)
                _N2KolGazMin = value;
        }
    }

    /// <summary>
    /// Ограничение на максимум: Содержание N2 в колошниковом газе, %
    /// </summary>  
    public double N2KolGazMax
    {
        get { return _N2KolGazMax; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "N2KolGazMax");
            else if (_N2KolGazMax != value)
                _N2KolGazMax = value;
        }
    }

    #endregion
    #endregion --- Колошниковый газ

    #region --- Характеристики ЖРМ

    #region -- Удельный расход рудного материала, кг/т чугуна
    protected double _URuda;
    protected double _URudaMin = 0d;
    protected double _URudaMax = 3000d;
    /// <summary>
    /// Удельный расход рудного материала, кг/т чугуна 
    /// </summary>  
    public double URuda
    {
        get { return _URuda; }
        set
        {
            if (value < _URudaMin || value > _URudaMax)
                throw new ArgumentException("Ошибка ввода Удельный расход рудного материала, кг/т чугуна ", "URuda");
            else if (_URuda != value)
                _URuda = value;
        }
    }

    /// <summary>
    /// Ограничение на минимум: Удельный расход рудного материала, кг/т чугуна 
    /// </summary>  
    public double URudaMin
    {
        get { return _URudaMin; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "URudaMin");
            else if (_URudaMin != value)
                _URudaMin = value;
        }
    }

    /// <summary>
    /// Ограничение на максимум: Удельный расход рудного материала, кг/т чугуна 
    /// </summary>  
    public double URudaMax
    {
        get { return _URudaMax; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "URudaMax");
            else if (_URudaMax != value)
                _URudaMax = value;
        }
    }

    #endregion

    #region -- Удельный расход металлодобавок, кг/т чугуна
    protected double _UDobavki;
    protected double _UDobavkiMin = 0d;
    protected double _UDobavkiMax = 1000d;
    /// <summary>
    /// Удельный расход металлодобавок, кг/т чугуна 
    /// </summary>  
    public double UDobavki
    {
        get { return _UDobavki; }
        set
        {
            if (value < _UDobavkiMin || value > _UDobavkiMax)
                throw new ArgumentException("Ошибка ввода Удельный расход металлодобавок, кг/т чугуна", "UDobavki");
            else if (_UDobavki != value)
                _UDobavki = value;
        }
    }

    /// <summary>
    /// Ограничение на минимум: Удельный расход металлодобавок, кг/т чугуна 
    /// </summary>  
    public double UDobavkiMin
    {
        get { return _UDobavkiMin; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "UDobavkiMin");
            else if (_UDobavkiMin != value)
                _UDobavkiMin = value;
        }
    }

    /// <summary>
    /// Ограничение на максимум: Удельный расход металлодобавок, кг/т чугуна 
    /// </summary>  
    public double UDobavkiMax
    {
        get { return _UDobavkiMax; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "UDobavkiMax");
            else if (_UDobavkiMax != value)
                _UDobavkiMax = value;
        }
    }

    #endregion

    #region -- Содержание влаги в ЖРМ, % масс.
    protected double _VlagaGRM;
    protected double _VlagaGRMMin = 0d;
    protected double _VlagaGRMMax = 1000d;
    /// <summary>
    /// Содержание влаги в ЖРМ, % масс.
    /// </summary>  
    public double VlagaGRM
    {
        get { return _VlagaGRM; }
        set
        {
            if (value < _VlagaGRMMin || value > _VlagaGRMMax)
                throw new ArgumentException("Ошибка ввода Содержание влаги в ЖРМ, % масс.", "VlagaGRM");
            else if (_VlagaGRM != value)
                _VlagaGRM = value;
        }
    }

    /// <summary>
    /// Ограничение на минимум: Содержание влаги в ЖРМ, % масс.
    /// </summary>  
    public double VlagaGRMMin
    {
        get { return _VlagaGRMMin; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "VlagaGRMMin");
            else if (_VlagaGRMMin != value)
                _VlagaGRMMin = value;
        }
    }

    /// <summary>
    /// Ограничение на максимум: Содержание влаги в ЖРМ, % масс.
    /// </summary>  
    public double VlagaGRMMax
    {
        get { return _VlagaGRMMax; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ошибка ввода величины ограничения", "VlagaGRMMax");
            else if (_VlagaGRMMax != value)
                _VlagaGRMMax = value;
        }
    }

    #endregion

    /// <summary>
    /// Теплоемкость агломерата, кДж/(кг* К)
    /// </summary>
    public double Teploemk_Aglo { get; set; }

    /// <summary>
    /// Теплоемкость окатышей, кДж/(кг* К)
    /// </summary>
    public double Teploemk_Okat { get; set; }

    /// <summary>
    /// Доля окатышей в железорудной части шихты, доли ед.
    /// </summary>
    public double OkatDolya { get; set; }

    #endregion

    #endregion

    #region -- Расчетные формулы для составления теплового баланса

    #region ---Общая влажность дутья (естественная + за счет регулирования паром)
    /// <summary>
    /// Общая влажность дутья (естественная + за счет регулирования паром)
    /// </summary>  
    public double Get_VlagaDut()
    {
        double _Get_VlagaDut = 0d;
        _Get_VlagaDut = VlagaDutEst + VlagaDut;
        return _Get_VlagaDut;
    }
    #endregion
    #region ---Степень прямого восстановления (формула А.Д.Готлиба)
    /// <summary>
    /// Степень прямого восстановления
    /// </summary>  
    public double Get_rd()
    {
        double _Get_rd = 0d;
        _Get_rd = 0.54 - 0.00214 * VCH4Ud;
        return _Get_rd;
    }
    #endregion
    #region ---Содержание элементов в чугуе:[Fe], %
    /// <summary>
    /// Содержание элементов в чугуе:[Fe], %
    /// </summary>  
    public double Get_FeChugPr()
    {
        double _Get_FeChugPr = 0d;
        _Get_FeChugPr = 100d - SiChugPr - MnChugPr - SChugPr - PChugPr - TiChugPr - CrChugPr - VChugPr - CChugPr;
        return _Get_FeChugPr;
    }
    #endregion
    #region ---Расход С на прямое восстановление Fe, кг/т чугуна
    /// <summary>
    /// Расход С на прямое восстановление Fe, кг/т чугуна
    /// </summary>
    public double Get_C_out_vosstanFe()
    {
        double _Get_C_out_vosstanFe = 0d;
        _Get_C_out_vosstanFe = Get_FeChugPr() * 10d * Get_rd() * 12d / 56d;
        return _Get_C_out_vosstanFe;
    }
    #endregion
    #region ---Расход С на прямое восстановление примесей чугуна: Mn, P, Si, S, V, Ti, Cr
    /// <summary>
    /// Расход С на прямое восстановление примесей чугуна: Mn, P, Si, S, V, Ti, Cr
    /// </summary>  
    public double Get_C_out_vosstan()
    {
        double _Get_C_out_vosstan = 0d;
        _Get_C_out_vosstan = 10d * (MnChugPr * 12d / 55d + PChugPr * 60d / 62d + SiChugPr * 24d / 28d + SChugPr * 12d / 32d +
                            VChugPr * 60d / 110d + TiChugPr * 12d / 48d + CrChugPr * 48d / 104d);
        return _Get_C_out_vosstan;
    }
    #endregion
    #region ---Количество нелетучих элементов в коксе, %
    /// <summary>
    /// Количество нелетучих элементов в коксе, %
    /// </summary>  
    public double Get_C_nel()
    {
        double _Get_C_nel = 0d;
        _Get_C_nel = 100d - (ZolaKoksPr + SKoksPr + LetKoksPr);
        return _Get_C_nel;
    }
    #endregion

    #region ---Количество углерода (С), пришедшего в печь с коксом, кг/т
    /// <summary>
    /// Количество углерода (С), пришедшего в печь с коксом, кг/т
    /// </summary>  
    public double Get_C_input()
    {
        double _Get_C_input = 0d;
        _Get_C_input = 0.01 * UKoks * Get_C_nel();
        return _Get_C_input;
    }
    #endregion
    #region ---Расход С на образование метана, кг/т чугуна
    /// <summary>
    /// Расход С на образование метана, кг/т чугуна
    /// </summary> 
    public double Get_C_out_metan()
    {
        double _Get_C_out_metan = 0d;
        _Get_C_out_metan = 0.008 * Get_C_input();
        return _Get_C_out_metan;
    }
    #endregion
    #region ---Растворяется углерода в чугуне, кг/т чугуна
    /// <summary>
    /// Растворяется углерода в чугуне, кг/т чугуна
    /// </summary>  
    public double Get_C_out_chugun()
    {
        double _Get_C_out_chugun = 0d;
        _Get_C_out_chugun = 10d * CChugPr;
        return _Get_C_out_chugun;
    }
    #endregion
    #region ---Количество С кокса, сгорающего у фурм (Сф), кг/т чугуна
    /// <summary>
    /// Количество С кокса, сгорающего у фурм (Сф), кг/т чугуна
    /// </summary> 
    public double Get_C_out_furm()
    {
        double _Get_C_out_furm = 0d;
        _Get_C_out_furm = Get_C_input() - (Get_C_out_chugun() + Get_C_out_vosstanFe() + Get_C_out_vosstan() + Get_C_out_metan());
        return _Get_C_out_furm;
    }
    #endregion
    #region ---Расход сухого дутья на 1 кг С кокса, м3/кг Сф
    /// <summary>
    /// Расход сухого дутья на 1 кг С кокса, м3/кг Сф
    /// </summary>
    public double Get_rashod_dut_koks()
    {
        double _Get_rashod_dut_koks = 0d;
        _Get_rashod_dut_koks = 0.9333 / (0.01 * O2Dut + 0.00062 * Get_VlagaDut());
        return _Get_rashod_dut_koks;
    }
    #endregion
    #region ---Расход сухого дутья для сжигания (конверсии) 1 м3 природного газа в фурменном очаге, м3 дутья/м3 природного газа
    /// <summary>
    /// Расход сухого дутья для сжигания (конверсии) 1 м3 природного газа в фурменном очаге, м3 дутья/м3 природного газа
    /// </summary>
    public double Get_rashod_dut_out_prir_gaz()
    {
        double _Get_rashod_dut_out_prir_gaz = 0d;
        _Get_rashod_dut_out_prir_gaz = 0.5 / (0.01 * O2Dut + 0.00062 * Get_VlagaDut());
        return _Get_rashod_dut_out_prir_gaz;
    }
    #endregion
    #region ---Расход природного газа в расчете на 1 кг углерода кокса, сгорающего у фурм, м3/кг Сф
    /// <summary>
    /// Расход природного газа в расчете на 1 кг углерода кокса, сгорающего у фурм, м3/кг Сф
    /// </summary>
    public double Get_rashod_prir_gaz_out_koks()
    {
        double _Get_rashod_prir_gaz_out_koks = 0d;
        _Get_rashod_prir_gaz_out_koks = VCH4Ud / Get_C_out_furm();
        return _Get_rashod_prir_gaz_out_koks;
    }
    #endregion
    #region ---Суммарный расход сухого дутья в расчете на 1 кг кокса, сгорающего у фурм, м3/кг Сф
    /// <summary>
    /// Суммарный расход сухого дутья в расчете на 1 кг кокса, сгорающего у фурм, м3/кг Сф
    /// </summary>
    public double Get_rashod_dut_sum()
    {
        double _rashod_dut_sum = 0d;
        _rashod_dut_sum = Get_rashod_dut_koks() + Get_rashod_prir_gaz_out_koks() * Get_rashod_dut_out_prir_gaz();
        return _rashod_dut_sum;
    }
    #endregion
    #region ---Расчетный удельный расход дутья, м3/т чугуна
    /// <summary>
    /// Расчетный удельный расход дутья, м3/т чугуна
    /// </summary>
    public double Get_rashod_dut_udeln()
    {
        double _Get_rashod_dut_udeln = 0d;
        _Get_rashod_dut_udeln = Get_rashod_dut_sum() * Get_C_out_furm();
        return _Get_rashod_dut_udeln;
    }
    #endregion
    #region ---Расчетный удельный расход O2 в дутье, м3/т чугуна
    /// <summary>
    /// Расчетный удельный расход O2 в дутье, м3/т чугуна
    /// </summary>
    public double Get_rashod_O2_udeln()
    {
        double _Get_rashod_O2_udeln = 0d;
        _Get_rashod_O2_udeln = Get_rashod_dut_udeln() * O2Dut * 0.01;
        return _Get_rashod_O2_udeln;
    }
    #endregion
    #region ---Расчетный удельный расход N2 в дутье, м3/т чугуна
    /// <summary>
    /// Расчетный удельный расход N2 в дутье, м3/т чугуна
    /// </summary>
    public double Get_rashod_N2_udeln()
    {
        double _Get_rashod_N2_udeln = 0d;
        _Get_rashod_N2_udeln = Get_rashod_dut_udeln() * (100d - O2Dut) * 0.01;
        return _Get_rashod_N2_udeln;
    }
    #endregion
    #region ---Расчетный минутный расход дутья, м3/т мин.
    /// <summary>
    /// Расчетный минутный расход дутья, м3/т мин.
    /// </summary>
    public double Get_rashod_dut_rasch()
    {
        double _Get_rashod_dut_rasch = 0d;
        _Get_rashod_dut_rasch = Get_rashod_dut_udeln() * P / 1440d;
        return _Get_rashod_dut_rasch;
    }
    #endregion
    #region ---Выход фурменного газа на 1 кг С кокса, сгорающего у фурм, м3/кг Сф
    /// <summary>
    /// Выход фурменного газа на 1 кг С кокса, сгорающего у фурм, м3/кг Сф
    /// </summary>
    public double Get_furmgaz_koks()
    {
        double _furmgaz_koks = 0d;
        _furmgaz_koks = 1.8667 + Get_rashod_dut_koks() * (1 - 0.01 * O2Dut + 0.00124 * Get_VlagaDut());
        return _furmgaz_koks;
    }
    #endregion
    #region ---Выход фурменного газа при конверсии 1 м3 природного газа, м3/м3
    /// <summary>
    /// Выход фурменного газа при конверсии 1 м3 природного газа, м3/м3
    /// </summary>
    public double Get_furmgaz_prir_gaz()
    {
        double _furmgaz_prir_gaz = 0d;
        _furmgaz_prir_gaz = 3d + Get_rashod_dut_out_prir_gaz() * (1 - 0.01 * O2Dut + 0.00124 * Get_VlagaDut());
        return _furmgaz_prir_gaz;
    }
    #endregion
    #region ---Суммарный выход фурменного газа, м3/кг Сф
    /// <summary>
    /// Суммарный выход фурменного газа, м3/кг Сф
    /// </summary>
    public double Get_furmgaz_sum()
    {
        double _furmgaz_sum = 0d;
        _furmgaz_sum = Get_furmgaz_koks() + VCH4Ud / Get_C_out_furm() * Get_furmgaz_prir_gaz();
        return _furmgaz_sum;
    }
    #endregion
    #region ---Удельный выход фурменного (горнового) газа, м3/т чугуна
    /// <summary>
    /// Удельный выход фурменного (горнового) газа, м3/т чугуна
    /// </summary>
    public double Get_furmgaz_udeln()
    {
        double _furmgaz_udeln = 0d;
        _furmgaz_udeln = Get_C_out_furm() * Get_furmgaz_sum();
        return _furmgaz_udeln;
    }
    #endregion
    #region ---Состав фурменного (горнового) газа: CO, м3/кг Сф
    /// <summary>
    /// Состав фурменного (горнового) газа: CO, м3/кг Сф
    /// </summary>
    public double Get_furmgaz_CO_V()
    {
        double _furmgaz_CO_V = 0d;
        _furmgaz_CO_V = 1.8667 + VCH4Ud / Get_C_out_furm() * C_prir_gaz;
        return _furmgaz_CO_V;
    }
    #endregion
    #region ---Состав фурменного (горнового) газа: H2, м3/кг Сф
    /// <summary>
    /// Состав фурменного (горнового) газа: H2, м3/кг Сф
    /// </summary>
    public double Get_furmgaz_H2_V()
    {
        double _furmgaz_H2_V = 0d;
        _furmgaz_H2_V = (0.9333 + 0.5 * VCH4Ud / Get_C_out_furm()) / (0.01 * O2Dut + 0.00124 * Get_VlagaDut()) * 0.00124 * Get_VlagaDut() + VCH4Ud / Get_C_out_furm() * H2_prir_gaz;
        return _furmgaz_H2_V;
    }
    #endregion
    #region ---Состав фурменного (горнового) газа: N2, м3/кг Сф
    /// <summary>
    /// Состав фурменного (горнового) газа: N2, м3/кг Сф
    /// </summary>
    public double Get_furmgaz_N2_V()
    {
        double _furmgaz_N2_V = 0d;
        _furmgaz_N2_V = (0.9333 + 0.5 * VCH4Ud / Get_C_out_furm()) / (0.01 * O2Dut + 0.00124 * Get_VlagaDut()) * (1 - 0.01 * O2Dut);
        return _furmgaz_N2_V;
    }
    #endregion
    #region ---Содержание CO в горновом газе, м3/м3
    /// <summary>
    /// Содержание CO в горновом газе, м3/м3
    /// </summary>
    public double Get_furmgaz_CO()
    {
        double _furmgaz_CO = 0d;
        _furmgaz_CO = Get_furmgaz_CO_V() / (Get_furmgaz_CO_V() + Get_furmgaz_H2_V() + Get_furmgaz_N2_V());
        return _furmgaz_CO;
    }
    #endregion
    #region ---Содержание H2 в горновом газе, м3/м3
    /// <summary>
    /// Содержание H2 в горновом газе, м3/м3
    /// </summary>
    public double Get_furmgaz_H2()
    {
        double _furmgaz_H2 = 0d;
        _furmgaz_H2 = Get_furmgaz_H2_V() / (Get_furmgaz_CO_V() + Get_furmgaz_H2_V() + Get_furmgaz_N2_V());
        return _furmgaz_H2;
    }
    #endregion
    #region ---Содержание N2 в горновом газе, м3/м3
    /// <summary>
    /// Содержание N2 в горновом газе, м3/м3
    /// </summary>
    public double Get_furmgaz_N2()
    {
        double _furmgaz_N2 = 0d;
        _furmgaz_N2 = Get_furmgaz_N2_V() / (Get_furmgaz_CO_V() + Get_furmgaz_H2_V() + Get_furmgaz_N2_V()); ;
        return _furmgaz_N2;
    }
    #endregion
    #region ---Удельный объем CO2, образующийся при восстановлении оксидов Fe, Mn, Si, P, а также при десульфурации, м3/т чугуна
    /// <summary>
    /// Удельный объем CO2, образующийся при восстановлении оксидов Fe, Mn, Si, P, а также при десульфурации, м3/т чугуна
    /// </summary>
    public double Get_volume_CO2_pvost()
    {
        double _volume_CO2_pvost = 0d;
        _volume_CO2_pvost = 10d * 22.4 * (Get_FeChugPr() * Get_rd() / 56d + MnChugPr / 55d + 2d * SiChugPr / 28d + SShlakPr / 32d);
        return _volume_CO2_pvost;
    }
    #endregion
    #region ---Степень использования CO в колошниковом газе
    /// <summary>
    /// Степень использования CO в колошниковом газе
    /// </summary>
    public double Get_CO_KolGaz()
    {
        double _Get_CO_KolGaz = 0d;
        _Get_CO_KolGaz = CO2KolGaz / (CO2KolGaz + COKolGaz);
        return _Get_CO_KolGaz;
    }
    #endregion --- Степень использования CO в колошниковом газе
    #region ---Степень использования H2 в колошниковом газе
    /// <summary>
    /// Степень использования H2 в колошниковом газе
    /// </summary>
    public double Get_H2_KolGaz()
    {
        double _Get_H2_KolGaz = 0d;
        _Get_H2_KolGaz = 0.88 * Get_CO_KolGaz() + 0.1;
        return _Get_H2_KolGaz;
    }
    #endregion --- Степень использования H2 в колошниковом газе        
    #region ---Удельный объём CO при t=1000, м3/т чугуна
    /// <summary>
    /// Удельный объём CO при t=1000, м3/т чугуна
    /// </summary>
    public double Get_volume_CO_1000()
    {
        double _volume_CO_1000 = 0d;
        _volume_CO_1000 = Get_furmgaz_CO_V() * Get_C_out_furm() + Get_volume_CO2_pvost();
        return _volume_CO_1000;
    }
    #endregion
    #region ---Удельный объём Н2 при t=1000, м3/т чугуна
    /// <summary>
    /// Удельный объём Н2 при t=1000, м3/т чугуна
    /// </summary>
    public double Get_volume_H2_1000()
    {
        double _volume_H2_1000 = 0d;
        _volume_H2_1000 = Get_furmgaz_H2_V() * Get_C_out_furm() * (1d - Get_H2_KolGaz());
        return _volume_H2_1000;
    }
    #endregion
    #region ---Удельный объём N2 при t=1000, м3/т чугуна
    /// <summary>
    /// Удельный объём N2 при t=1000, м3/т чугуна
    /// </summary>
    public double Get_volume_N2_1000()
    {
        double _volume_N2_1000 = 0d;
        _volume_N2_1000 = Get_C_out_furm() * Get_furmgaz_N2_V();
        return _volume_N2_1000;
    }
    #endregion
    #region ---Суммарный объём газов в температурной зоне t=1000, м3/т чугуна
    /// <summary>
    /// Суммарный объём газов в температурной зоне t=1000, м3/т чугуна
    /// </summary>
    public double Get_volume_sum_1000()
    {
        double _volume_sum_1000 = 0d;
        _volume_sum_1000 = Get_volume_CO_1000() + Get_volume_H2_1000() + Get_volume_N2_1000();
        return _volume_sum_1000;
    }
    #endregion
    #region ---Удельный объем CO в составе доменного газа на горизонте t=1000, м3/м3
    /// <summary>
    /// Удельный объем CO в составе доменного газа на горизонте t=1000, м3/м3
    /// </summary>
    public double Get_domengaz_CO_1000()
    {
        double _domengaz_CO_1000 = 0d;
        _domengaz_CO_1000 = Get_volume_CO_1000() / Get_volume_sum_1000();
        return _domengaz_CO_1000;
    }
    #endregion
    #region ---Удельный объем H2 в составе доменного газа на горизонте t=1000, м3/м3
    /// <summary>
    /// Удельный объем H2 в составе доменного газа на горизонте t=1000, м3/м3
    /// </summary>
    public double Get_domengaz_H2_1000()
    {
        double _domengaz_H2_1000 = 0d;
        _domengaz_H2_1000 = Get_volume_H2_1000() / Get_volume_sum_1000();
        return _domengaz_H2_1000;
    }
    #endregion
    #region ---Удельный объем N2 в составе доменного газа на горизонте t=1000, м3/м3
    /// <summary>
    /// Удельный объем N2 в составе доменного газа на горизонте t=1000, м3/м3
    /// </summary>
    public double Get_domengaz_N2_1000()
    {
        double _domengaz_N2_1000 = 0d;
        _domengaz_N2_1000 = Get_volume_N2_1000() / Get_volume_sum_1000();
        return _domengaz_N2_1000;
    }
    #endregion
    #region ---Удельный выход СО2 при разложении известняка, м3/т чугуна
    /// <summary>
    /// Удельный выход СО2 при разложении известняка, м3/т чугуна
    /// </summary>
    public double Get_volume_CO2_izvest()
    {
        double _volume_CO2_izvest = 0d;
        _volume_CO2_izvest = 0.01 * UIzvest * 22.4 / 44d * PMPP;
        return _volume_CO2_izvest;
    }
    #endregion
    #region ---Удельный выход СО2 при косвенном восстановлении оксидов железа, м3/т чугуна
    /// <summary>
    /// Удельный выход СО2 при косвенном восстановлении оксидов железа, м3/т чугуна
    /// </summary>
    public double Get_volume_CO2_kvost()
    {
        double _volume_CO2_kvost = 0d;
        _volume_CO2_kvost = Get_volume_CO_1000() * Get_CO_KolGaz();
        return _volume_CO2_kvost;
    }
    #endregion
    #region ---Суммарный удельный выход СО2 в колошниковом газе, м3/т чугуна
    /// <summary>
    /// Суммарный удельный выход СО2 в колошниковом газе, м3/т чугуна
    /// </summary>
    public double Get_volume_CO2_kolgaz()
    {
        double _volume_CO2_kolgaz = 0d;
        _volume_CO2_kolgaz = Get_volume_CO2_izvest() + Get_volume_CO2_kvost();
        return _volume_CO2_kolgaz;
    }
    #endregion
    #region ---Удельный объем СО в колошниковом газе, м3/т чугуна
    /// <summary>
    /// Удельный объем СО в колошниковом газе, м3/т чугуна
    /// </summary>
    public double Get_volume_CO_kolgaz()
    {
        double _volume_CO_kolgaz = 0d;
        _volume_CO_kolgaz = Get_volume_CO_1000() - Get_volume_CO2_kvost();
        return _volume_CO_kolgaz;
    }
    #endregion
    #region ---Удельный объём СН4 в колошниковом газе, м3/т чугуна
    /// <summary>
    /// Удельный объём СН4 в колошниковом газе, м3/т чугуна
    /// </summary>
    public double Get_volume_CH4_kolgaz()
    {
        double _volume_CH4_kolgaz = 0d;
        _volume_CH4_kolgaz = Get_C_out_metan() * 22.4 / 12d;
        return _volume_CH4_kolgaz;
    }
    #endregion
    #region ---Удельный объём N2 в колошниковом газе, м3/т чугуна
    /// <summary>
    /// Удельный объём N2 в колошниковом газе, м3/т чугуна
    /// </summary>
    public double Get_volume_N2_kolgaz()
    {
        double _volume_N2_kolgaz = 0d;
        _volume_N2_kolgaz = Get_volume_N2_1000();
        return _volume_N2_kolgaz;
    }
    #endregion
    #region ---Удельный объём Н2 в колошниковом газе, м3/т чугуна
    /// <summary>
    /// Удельный объём Н2 в колошниковом газе, м3/т чугуна
    /// </summary>
    public double Get_volume_H2_kolgaz()
    {
        double _volume_H2_kolgaz = 0d;
        _volume_H2_kolgaz = Get_volume_H2_1000();
        return _volume_H2_kolgaz;
    }
    #endregion
    #region ---Удельный выход колошникового газа при  н.у., м3/т чугуна
    /// <summary>
    /// Удельный выход колошникового газа при  н.у., м3/т чугуна
    /// </summary>
    public double Get_udeln_kolgaz()
    {
        double _udeln_kolgaz = 0d;
        //_udeln_kolgaz = Get_rashod_dut_udeln() * (1d - 0.01 * O2Dut) /
        //      (1d - 0.01 * (CO2KolGaz + COKolGaz + H2KolGaz + 0.5));
        _udeln_kolgaz = Get_volume_CO2_kolgaz() + Get_volume_CO_kolgaz() + Get_volume_CH4_kolgaz() + Get_volume_N2_kolgaz() + Get_volume_H2_kolgaz();
        return _udeln_kolgaz;
    }
    #endregion

    #region --- Секундный выход колошникового газа, м3/с
    /// <summary>
    /// Секундный выход колошникового газа, м3/с
    /// </summary>
    public double GET_kolgaz_minut
    {
        get
        {
            double _kolgaz_minut = 0d;
            _kolgaz_minut = Get_udeln_kolgaz() * P / (24 * 60 * 60);
            return _kolgaz_minut;
        }
    }
    #endregion

    #region --- Средний диаметр верхней части печи, м
    /// <summary>
    /// Средний диаметр верхней части печи, м
    /// </summary>
    public double GET_diam_verh
    {
        get
        {
            double _diam_verh = 0d;
            _diam_verh = (D_Raspar + D_Kol) / 2;
            return _diam_verh;
        }
    }
    #endregion

    #region --- Скорость фильтрации газового потока в верхней зоне печи, м/с
    /// <summary>
    /// Скорость фильтрации газового потока в верхней зоне печи, м/с
    /// </summary>
    public double GET_speed_filtr_verh
    {
        get
        {
            double _speed_filtr_verh = 0d;
            _speed_filtr_verh = 4d * GET_kolgaz_minut / (Math.PI * Math.Pow(GET_diam_verh, 2));
            return _speed_filtr_verh;
        }
    }
    #endregion

    #region Приходная часть теплового баланса
    #region --- 1. Количество тепла, получающегося при горении углерода кокса, кДж/кг чугуна
    /// <summary>
    /// Приходная часть теплового баланса: 1. Количество тепла, получающегося при горении углерода кокса, кДж/кг чугуна
    /// </summary>
    public double GetInputQ_koks()
    {
        double _GetInputQ_koks = 0d;
        _GetInputQ_koks = Get_C_out_furm() * 9800d * 0.001;
        return _GetInputQ_koks;
    }
    #endregion --- 1. Количество тепла, получающегося при горении углерода кокса, кДж/кг чугуна
    #region --- 1. Количество тепла, получающегося при горении углерода кокса (процент)
    /// <summary>
    /// Приходная часть теплового баланса: 1. Количество тепла, получающегося при горении углерода кокса (процент)
    /// </summary>
    public double GetInputQ_koks_Pr()
    {
        double _GetInputQ_koks_Pr = 0d;
        _GetInputQ_koks_Pr = 100d * GetInputQ_koks() / GetInputQ();
        return _GetInputQ_koks_Pr;
    }
    #endregion --- 1. Количество тепла, получающегося при горении углерода кокса (процент)
    #region --- Теплоемкость O2 в дутье при температуре дутья, кДж/(м3*°С)
    /// <summary>
    /// Теплоемкость O2 в дутье при температуре дутья, кДж/(м3*°С)
    /// </summary>
    public double Get_c_O2_in_dut()
    {
        double _Get_c_O2_in_dut = 0d;
        _Get_c_O2_in_dut = 1.2897 + 0.000121 * TDut;
        return _Get_c_O2_in_dut;
    }
    #endregion --- Теплоемкость O2 в дутье при температуре дутья, кДж/(м3*°С)
    #region --- Теплоемкость N2 в дутье при температуре дутья, кДж/(м3*°С)
    /// <summary>
    /// Теплоемкость N2 в дутье при температуре дутья, кДж/(м3*°С)
    /// </summary>
    public double Get_c_N2_in_dut()
    {
        double _Get_c_N2_in_dut = 0d;
        _Get_c_N2_in_dut = 1.2897 + 0.000121 * TDut;
        return _Get_c_N2_in_dut;
    }
    #endregion
    #region --- Теплоемкость H2O в дутье при температуре дутья, кДж/(м3*°С)
    /// <summary>
    /// Теплоемкость H2O в дутье при температуре дутья, кДж/(м3*°С)
    /// </summary>
    public double Get_c_H2O_in_dut()
    {
        double _Get_c_H2O_in_dut = 0d;
        _Get_c_H2O_in_dut = 1.4560 + 0.000282 * TDut;
        return _Get_c_H2O_in_dut;
    }
    #endregion

    #region --- 2. Количество тепла от нагретого дутья, кДж/кг чугуна
    /// <summary>
    /// Приходная часть теплового баланса: 2. Количество тепла от нагретого дутья, кДж/кг чугуна
    /// </summary>
    public double GetInputQ_dut()
    {
        double _GetInputQ_dut = 0d;
        _GetInputQ_dut = 0.001 * Get_rashod_dut_udeln() * ((0.01 * O2Dut * Get_c_O2_in_dut() +
                            (1d - 0.01 * O2Dut) * Get_c_N2_in_dut()) *
                            (1d - 0.00124 * Get_VlagaDut()) + 0.00124 * Get_VlagaDut() * Get_c_H2O_in_dut()) *
                            TDut;
        return _GetInputQ_dut;
    }
    #endregion --- 2. Количество тепла от нагретого дутья, кДж/кг чугуна
    #region --- 2. Количество тепла от нагретого дутья (процент)
    /// <summary>
    /// Приходная часть теплового баланса: 2. Количество тепла от нагретого дутья (процент)
    /// </summary>
    public double GetInputQ_dut_Pr()
    {
        double _GetInputQ_dut_Pr = 0d;
        _GetInputQ_dut_Pr = 100d * GetInputQ_dut() / GetInputQ();
        return _GetInputQ_dut_Pr;
    }
    #endregion --- 2. Количество тепла от нагретого дутья (процент)
    #region --- 3. Количество тепла от конверсии природного газа, кДж/кг чугуна
    /// <summary>
    /// Приходная часть теплового баланса: 3. Количество тепла от конверсии природного газа, кДж/кг чугуна
    /// </summary>
    public double GetInputQ_prir_gaz()
    {
        double _GetInputQ_prir_gaz = 0d;
        _GetInputQ_prir_gaz = 0.001 * VCH4Ud * (0.01 * (1657d * CH4_in_prir_gaz + 6046 * C2H6_in_prir_gaz - 12644 * CO2_in_prir_gaz));
        return _GetInputQ_prir_gaz;
    }
    #endregion --- 3. Количество тепла от конверсии природного газа, кДж/кг чугуна
    #region --- 3. Количество тепла от конверсии природного газа (процент)
    /// <summary>
    /// Приходная часть теплового баланса: 3. Количество тепла от конверсии природного газа (процент)
    /// </summary>
    public double GetInputQ_prir_gaz_Pr()
    {
        double _GetInputQ_prir_gaz_Pr = 0d;
        _GetInputQ_prir_gaz_Pr = 100d * GetInputQ_prir_gaz() / GetInputQ();
        return _GetInputQ_prir_gaz_Pr;
    }
    #endregion --- 3. Количество тепла от конверсии природного газа (процент)
    #region --- 4. Количество тепла от шлакообразования, кДж/кг чугуна
    /// <summary>
    /// Приходная часть теплового баланса: 4. Количество тепла от шлакообразования, кДж/кг чугуна
    /// </summary>
    public double GetInputQ_shlak()
    {
        double _GetInputQ_shlak = 0d;
        _GetInputQ_shlak = 1128d * 0.00001 * UIzvest * PMPP;
        return _GetInputQ_shlak;
    }
    #endregion --- 4. Количество тепла от шлакообразования, кДж/кг чугуна
    #region --- 4. Количество тепла от шлакообразования (процент)
    /// <summary>
    /// Приходная часть теплового баланса: 4. Количество тепла от шлакообразования (процент)
    /// </summary>
    public double GetInputQ_shlak_Pr()
    {
        double _GetInputQ_shlak_Pr = 0d;
        _GetInputQ_shlak_Pr = 100d * GetInputQ_shlak() / GetInputQ();
        return _GetInputQ_shlak_Pr;
    }
    #endregion --- 4. Количество тепла от шлакообразования (процент)
    #region --- Сумма приходных статей теплового баланса, кДж/кг чугуна
    /// <summary>
    /// Сумма приходных статей теплового баланса, кДж/кг чугуна
    /// </summary>
    public double GetInputQ()
    {
        double _GetInputQ = 0d;
        _GetInputQ = GetInputQ_koks() + GetInputQ_dut() + GetInputQ_prir_gaz() + GetInputQ_shlak();
        return _GetInputQ;
    }
    #endregion --- Сумма приходных статей теплового баланса, кДж/кг чугуна
    #region --- Сумма приходных статей теплового баланса (процент)
    /// <summary>
    /// Сумма приходных статей теплового баланса (процент)
    /// </summary>
    public double GetInputQ_Pr()
    {
        double _GetInputQ_Pr = GetInputQ_koks_Pr() + GetInputQ_dut_Pr() + GetInputQ_prir_gaz_Pr() + GetInputQ_shlak_Pr();
        return _GetInputQ_Pr;
    }
    #endregion --- Сумма приходных статей теплового баланса (процент)
    #endregion - Приходная часть теплового баланса

    #region Расходная часть теплового баланса

    #region --- 1. Расход тепла на прямое восстановление оксидов железа, кДж/кг чугуна
    /// <summary>
    /// Расходная часть теплового баланса: 1. Расход тепла на прямое восстановление оксидов железа, кДж/кг чугуна
    /// </summary>
    public double GetOutputQ_Fe()
    {
        double _GetOutputQ_Fe = 0d;
        _GetOutputQ_Fe = 0.01 * Get_FeChugPr() * Get_rd() * 2716d;
        return _GetOutputQ_Fe;
    }
    #endregion --- 1. Расход тепла на прямое восстановление оксидов железа

    #region --- 1. Расход тепла на прямое восстановление оксидов железа (процент)
    /// <summary>
    /// Расходная часть теплового баланса: 1. Расход тепла на прямое восстановление оксидов железа (процент)
    /// </summary>
    public double GetOutputQ_Fe_Pr()
    {
        double _GetOutputQ_Fe_Pr = 0d;
        _GetOutputQ_Fe_Pr = 100d * GetOutputQ_Fe() / GetOutputQ();
        return _GetOutputQ_Fe_Pr;
    }
    #endregion --- 1. Расход тепла на прямое восстановление оксидов железа (процент)
    #region --- 2. Расход тепла на прямое восстановление примесей чугуна, кДж/кг чугуна
    /// <summary>
    /// Расходная часть теплового баланса: 2. Расход тепла на прямое восстановление примесей чугуна, кДж/кг чугуна
    /// </summary>
    public double GetOutputQ_prim()
    {
        double _GetOutputQ_prim = 0d;
        _GetOutputQ_prim = 0.01 * (5220d * MnChugPr + 22600d * SiChugPr + 15490d * PChugPr + 36167d * TiChugPr + 7982d * VChugPr);
        return _GetOutputQ_prim;
    }
    #endregion --- 2. Расход тепла на прямое восстановление примесей чугуна
    #region --- 2. Расход тепла на прямое восстановление примесей чугуна (процент)
    /// <summary>
    /// Расходная часть теплового баланса: 2. Расход тепла на прямое восстановление примесей чугуна (процент)
    /// </summary>
    public double GetOutputQ_prim_Pr()
    {
        double _GetOutputQ_prim_Pr = 0d;
        _GetOutputQ_prim_Pr = 100d * GetOutputQ_prim() / GetOutputQ();
        return _GetOutputQ_prim_Pr;
    }
    #endregion --- 2. Расход тепла на прямое восстановление примесей чугуна (процент)
    #region --- 3. Расход тепла на процесс десульфурации чугуна, кДж/кг чугуна
    /// <summary>
    /// Расходная часть теплового баланса: 3. Расход тепла на процесс десульфурации чугуна, кДж/кг чугуна
    /// </summary>
    public double GetOutputQ_desulf()
    {
        double _GetOutputQ_desulf = 0d;
        _GetOutputQ_desulf = 1734d * 0.00001 * UShlak * SShlakPr;
        return _GetOutputQ_desulf;
    }
    #endregion --- 3. Расход тепла на процесс десульфурации чугуна
    #region --- 3. Расход тепла на процесс десульфурации чугуна (процент)
    /// <summary>
    /// Расходная часть теплового баланса: 3. Расход тепла на процесс десульфурации чугуна (процент)
    /// </summary>
    public double GetOutputQ_desulf_Pr()
    {
        double _GetOutputQ_desulf_Pr = 0d;
        _GetOutputQ_desulf_Pr = 100d * GetOutputQ_desulf() / GetOutputQ();
        return _GetOutputQ_desulf_Pr;
    }
    #endregion --- 3. Расход тепла на процесс десульфурации чугуна (процент)
    #region --- 4. Расход тепла на восстановление оксидов железа водородом, кДж/кг чугуна
    /// <summary>
    /// Расходная часть теплового баланса: 4. Расход тепла на восстановление оксидов железа водородом, кДж/кг чугуна
    /// </summary>
    public double GetOutputQ_vosst_oksid()
    {
        double _GetOutputQ_vosst_oksid = 0d;
        _GetOutputQ_vosst_oksid = 1731d * 0.001 * (0.00124 * Get_VlagaDut() * Get_rashod_dut_udeln() +
                        0.01 * VCH4Ud * (2d * CH4_in_prir_gaz + 3d * C2H6_in_prir_gaz)) * Get_H2_KolGaz();
        return _GetOutputQ_vosst_oksid;
    }
    #endregion --- 4. Расход тепла на восстановление оксидов железа водородом
    #region --- 4. Расход тепла на восстановление оксидов железа водородом (процент)
    /// <summary>
    /// Расходная часть теплового баланса: 4. Расход тепла на восстановление оксидов железа водородом (процент)
    /// </summary>
    public double GetOutputQ_vosst_oksid_Pr()
    {
        double _GetOutputQ_vosst_oksid_Pr = 0d;
        _GetOutputQ_vosst_oksid_Pr = 100d * GetOutputQ_vosst_oksid() / GetOutputQ();
        return _GetOutputQ_vosst_oksid_Pr;
    }
    #endregion --- 4. Расход тепла на восстановление оксидов железа водородом (процент)
    #region --- 5. Расход тепла на нагрев жидкого чугуна, кДж/кг чугуна
    /// <summary>
    /// Расходная часть теплового баланса: 5. Расход тепла на нагрев жидкого чугуна, кДж/кг чугуна
    /// </summary>
    public double GetOutputQ_chug()
    {
        double _GetOutputQ_chug = 0d;
        _GetOutputQ_chug = 1d * CChug * TChug;
        return _GetOutputQ_chug;
    }
    #endregion --- 5. Расход тепла на нагрев жидкого чугуна
    #region --- 5. Расход тепла на нагрев жидкого чугуна (процент)
    /// <summary>
    /// Расходная часть теплового баланса: 5. Расход тепла на нагрев жидкого чугуна (процент)
    /// </summary>
    public double GetOutputQ_chug_Pr()
    {
        double _GetOutputQ_chug_Pr = 0d;
        _GetOutputQ_chug_Pr = 100d * GetOutputQ_chug() / GetOutputQ();
        return _GetOutputQ_chug_Pr;
    }
    #endregion --- 5. Расход тепла на нагрев жидкого чугуна (процент)
    #region --- 6. Расход тепла на нагрев жидкого шлака, кДж/кг чугуна
    /// <summary>
    /// Расходная часть теплового баланса: 6. Расход тепла на нагрев жидкого шлака, кДж/кг чугуна
    /// </summary>
    public double GetOutputQ_shlak()
    {
        double _GetOutputQ_shlak = 0d;
        _GetOutputQ_shlak = 0.001 * UShlak * CShlak * (TChug + 50d);
        return _GetOutputQ_shlak;
    }
    #endregion --- 6. Расход тепла на нагрев жидкого шлака
    #region --- 6. Расход тепла на нагрев жидкого шлака (процент)
    /// <summary>
    /// Расходная часть теплового баланса: 6. Расход тепла на нагрев жидкого шлака (процент)
    /// </summary>
    public double GetOutputQ_shlak_Pr()
    {
        double _GetOutputQ_shlak_Pr = 0d;
        _GetOutputQ_shlak_Pr = 100d * GetOutputQ_shlak() / GetOutputQ();
        return _GetOutputQ_shlak_Pr;
    }
    #endregion --- 6. Расход тепла на нагрев жидкого шлака (процент)
    #region --- 7. Расход тепла на разложение влаги дутья, кДж/кг чугуна
    /// <summary>
    /// Расходная часть теплового баланса: 7. Расход тепла на разложение влаги дутья, кДж/кг чугуна
    /// </summary>
    public double GetOutputQ_vlaga_dut()
    {
        double _GetOutputQ_vlaga_dut = 0d;
        _GetOutputQ_vlaga_dut = 1.24 * 0.000001 * Get_rashod_dut_udeln() * Get_VlagaDut() * 6912d;
        return _GetOutputQ_vlaga_dut;
    }
    #endregion --- 7. Расход тепла на на разложение влаги дутья
    #region --- 7. Расход тепла на разложение влаги дутья (процент)
    /// <summary>
    /// Расходная часть теплового баланса: 7. Расход тепла на разложение влаги дутья (процент)
    /// </summary>
    public double GetOutputQ_vlaga_dut_Pr()
    {
        double _GetOutputQ_vlaga_dut_Pr = 0d;
        _GetOutputQ_vlaga_dut_Pr = 100d * GetOutputQ_vlaga_dut() / GetOutputQ();
        return _GetOutputQ_vlaga_dut_Pr;
    }
    #endregion --- 7. Расход тепла на на разложение влаги дутья (процент)
    #region --- 8. Расход тепла на разложение известняка, кДж/кг чугуна
    /// <summary>
    /// Расходная часть теплового баланса: 8. Расход тепла на разложение известняка, кДж/кг чугуна
    /// </summary>
    public double GetOutputQ_izvest()
    {
        double _GetOutputQ_izvest = 0d;
        _GetOutputQ_izvest = 4042d * 0.000001 * UIzvest * PMPP;
        return _GetOutputQ_izvest;
    }
    #endregion --- 8. Расход тепла на на разложение известняка
    #region --- 8. Расход тепла на разложение известняка (процент)
    /// <summary>
    /// Расходная часть теплового баланса: 8. Расход тепла на разложение известняка (процент)
    /// </summary>
    public double GetOutputQ_izvest_Pr()
    {
        double _GetOutputQ_izvest_Pr = 0d;
        _GetOutputQ_izvest_Pr = 100d * GetOutputQ_izvest() / GetOutputQ();
        return _GetOutputQ_izvest_Pr;
    }
    #endregion --- 8. Расход тепла на на разложение известняка (процент)
    #region --- 9. Расход тепла на разложение влаги шихты, кДж/кг чугуна
    /// <summary>
    /// Расходная часть теплового баланса: 9. Расход тепла на разложение влаги шихты, кДж/кг чугуна
    /// </summary>
    public double GetOutputQ_vlaga_shiht()
    {
        double _GetOutputQ_vlaga_shiht = 0d;
        _GetOutputQ_vlaga_shiht = 2452d * 0.00001 * (URuda * VlagaGRM + UIzvest * VlagaIzvest + UKoks * VlagaKoksPr);
        return _GetOutputQ_vlaga_shiht;
    }
    #endregion --- 9. Расход тепла на на разложение влаги шихты
    #region --- 9. Расход тепла на разложение влаги шихты (процент)
    /// <summary>
    /// Расходная часть теплового баланса: 9. Расход тепла на разложение влаги шихты (процент)
    /// </summary>
    public double GetOutputQ_vlaga_shiht_Pr()
    {
        double _GetOutputQ_vlaga_shiht_Pr = 0d;
        _GetOutputQ_vlaga_shiht_Pr = 100d * GetOutputQ_vlaga_shiht() / GetOutputQ();
        return _GetOutputQ_vlaga_shiht_Pr;
    }
    #endregion --- 9. Расход тепла на на разложение влаги шихты (процент)
    #region --- Теплоемкость CO при температуре колошникового газа, кДж/(м3*К)
    /// <summary>
    /// Теплоемкость CO при температуре колошникового газа, кДж/(м3*К) 
    /// </summary>
    public double Get_C_CO_kol_gaz()
    {
        double _Get_C_CO_kol_gaz = 0d;
        _Get_C_CO_kol_gaz = 1.2938 + 0.0000895 * TKolGaz;
        return _Get_C_CO_kol_gaz;
    }
    #endregion --- Теплоемкость CO при температуре колошникового газа, кДж/(м3*К)
    #region --- Теплоемкость CO2 при температуре колошникового газа, кДж/(м3*К)
    /// <summary>
    /// Теплоемкость CO2 при температуре колошникового газа, кДж/(м3*К)
    /// </summary>
    public double Get_C_CO2_kol_gaz()
    {
        double _Get_C_CO2_kol_gaz = 0d;
        _Get_C_CO2_kol_gaz = 1.6448 + 0.0007065 * TKolGaz;
        return _Get_C_CO2_kol_gaz;
    }
    #endregion --- Теплоемкость CO2 при температуре колошникового газа, кДж/(м3*К)
    #region --- Теплоемкость H2 при температуре колошникового газа, кДж/(м3*К)
    /// <summary>
    /// Теплоемкость H2 при температуре колошникового газа, кДж/(м3*К)
    /// </summary>
    public double Get_C_H2_kol_gaz()
    {
        double _Get_C_H2_kol_gaz = 0d;
        _Get_C_H2_kol_gaz = 1.3012;
        return _Get_C_H2_kol_gaz;
    }
    #endregion --- Теплоемкость H2 при температуре колошникового газа, кДж/(м3*К)
    #region --- Теплоемкость H2O при температуре колошникового газа, кДж/(м3*К)
    /// <summary>
    /// Теплоемкость H2O при температуре колошникового газа, кДж/(м3*К)
    /// </summary>
    public double Get_C_H2O_kol_gaz()
    {
        double _Get_C_H2O_kol_gaz = 0d;
        _Get_C_H2O_kol_gaz = 1.4743 + 0.0002205 * TKolGaz;
        return _Get_C_H2O_kol_gaz;
    }
    #endregion --- Теплоемкость H2O при температуре колошникового газа, кДж/(м3*К)
    #region --- Теплоемкость N2 при температуре колошникового газа, кДж/(м3*К)
    /// <summary>
    /// Теплоемкость N2 при температуре колошникового газа, кДж/(м3*К)
    /// </summary>
    public double Get_C_N2_kol_gaz()
    {
        double _Get_C_N2_kol_gaz = 0d;
        _Get_C_N2_kol_gaz = 1.3080;
        return _Get_C_N2_kol_gaz;
    }
    #endregion --- Теплоемкость H2 при температуре колошникового газа, кДж/(м3*К)
    #region --- 10. Расход тепла, уносимое колошниковым газом, кДж/кг чугуна
    /// <summary>
    /// Расходная часть теплового баланса: 10. Расход тепла, уносимое колошниковым газом, кДж/кг чугуна
    /// </summary>
    public double GetOutputQ_kol_gaz()
    {
        double _GetOutputQ_kol_gaz = 0d;
        _GetOutputQ_kol_gaz = 0.00001 * ((CO2KolGaz * Get_C_CO2_kol_gaz() + COKolGaz * Get_C_CO_kol_gaz() +
                            N2KolGaz * Get_C_N2_kol_gaz() + H2KolGaz * Get_C_H2_kol_gaz()) * Get_udeln_kolgaz() +
                            (URuda * VlagaGRM + UIzvest * VlagaIzvest + UKoks * VlagaKoksPr +
                            Get_udeln_kolgaz() * H2KolGaz * Get_H2_KolGaz() / (1d - Get_H2_KolGaz())) * Get_C_H2O_kol_gaz()) * TKolGaz;

        //_GetOutputQ_kol_gaz = GetInputQ() - (GetOutputQ_Fe() + GetOutputQ_prim() + GetOutputQ_desulf() + GetOutputQ_vosst_oksid() +
        //            GetOutputQ_chug() + GetOutputQ_shlak() + GetOutputQ_vlaga_dut() + GetOutputQ_izvest() +
        //            GetOutputQ_vlaga_shiht() + GetPoteriQ()); 
        return _GetOutputQ_kol_gaz;
    }
    #endregion
    #region --- 10. Расход тепла, уносимое колошниковым газом (процент)
    /// <summary>
    /// Расходная часть теплового баланса: 10. Расход тепла, уносимое колошниковым газом (процент)
    /// </summary>
    public double GetOutputQ_kol_gaz_Pr()
    {
        double _GetOutputQ_kol_gaz_Pr = 0d;
        _GetOutputQ_kol_gaz_Pr = 100d * GetOutputQ_kol_gaz() / GetOutputQ();
        return _GetOutputQ_kol_gaz_Pr;
    }
    #endregion --- 10. Расход тепла, уносимое колошниковым газом (процент)
    #region --- Интенсивность плавки по сжигаемому коксу
    /// <summary>
    /// Интенсивность плавки по сжигаемому коксу
    /// </summary>
    public double Get_J()
    {
        double _Get_J = 0d;
        _Get_J = P * UKoks * 0.001 / Vp;
        return _Get_J;
    }
    #endregion --- Интенсивность плавки по сжигаемому коксу
    #region --- 11. Тепловые потери доменной печи, кДж/кг чугуна
    /// <summary>
    /// Расходная часть теплового баланса: 11. Тепловые потери доменной печи, кДж/кг чугуна
    /// </summary>
    public double GetPoteriQ()
    {
        double _GetPoteriQ = 0d;
        _GetPoteriQ = (J0 / Get_J()) * (UKoks * 0.001) * 1000d * (Get_C_nel() * 0.01) * 0.001;
        return _GetPoteriQ;
    }
    #endregion --- 11. Тепловые потери доменной печи
    #region --- 11. Тепловые потери доменной печи (процент)
    /// <summary>
    /// Расходная часть теплового баланса: 11. Тепловые потери доменной печи (процент)
    /// </summary>
    public double GetPoteriQ_Pr()
    {
        double _GetPoteriQ_Pr = 0d;
        _GetPoteriQ_Pr = 100d * GetPoteriQ() / GetOutputQ();
        return _GetPoteriQ_Pr;
    }
    #endregion --- 11. Тепловые потери доменной печи (процент)

    #region --- Сумма расходных статей теплового баланса, кДж/кг чугуна
    /// <summary>
    /// Сумма расходных статей теплового баланса
    /// </summary>
    public double GetOutputQ()
    {
        double _GetOutputQ = 0d;
        _GetOutputQ = GetOutputQ_Fe() + GetOutputQ_prim() + GetOutputQ_desulf() + GetOutputQ_vosst_oksid() +
                    GetOutputQ_chug() + GetOutputQ_shlak() + GetOutputQ_vlaga_dut() + GetOutputQ_izvest() +
                    GetOutputQ_vlaga_shiht() + GetOutputQ_kol_gaz() + GetPoteriQ();
        return _GetOutputQ;
    }
    #endregion --- Сумма расходных статей теплового баланса
    #region --- Сумма расходных статей теплового баланса (процент)
    /// <summary>
    /// Сумма расходных статей теплового баланса (процент)
    /// </summary>
    public double GetOutputQ_Pr()
    {
        double _GetOutputQ_Pr = 0d;
        _GetOutputQ_Pr = GetOutputQ_Fe_Pr() + GetOutputQ_prim_Pr() + GetOutputQ_desulf_Pr() + GetOutputQ_vosst_oksid_Pr() +
                    GetOutputQ_chug_Pr() + GetOutputQ_shlak_Pr() + GetOutputQ_vlaga_dut_Pr() + GetOutputQ_izvest_Pr() +
                    GetOutputQ_vlaga_shiht_Pr() + GetOutputQ_kol_gaz_Pr() + GetPoteriQ_Pr();
        return _GetOutputQ_Pr;
    }
    #endregion --- Сумма расходных статей теплового баланса (процент)

    #endregion - Расходная часть теплового баланса

    #region Невязка теплового баланса, кДж/кг чугуна
    /// <summary>
    /// Невязка теплового баланса, кДж/кг чугуна
    /// </summary>
    public double GetDeltaBalance()
    {
        double _GetDeltaBalance = 0d;
        _GetDeltaBalance = GetInputQ() - GetOutputQ();
        return _GetDeltaBalance;
    }
    #endregion Невязка теплового баланса, кДж/кг чугуна
    #region Невязка теплового баланса (процент)
    /// <summary>
    /// Невязка теплового баланса (процент)
    /// </summary>
    public double GetDeltaBalance_Pr()
    {
        double _GetDeltaBalance_Pr = 0d;
        _GetDeltaBalance_Pr = 100d * GetDeltaBalance() / GetInputQ();
        return _GetDeltaBalance_Pr;
    }
    #endregion Невязка теплового баланса (процент)

    #region -- Расчет индексов низа и верха

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public double GetQOptimal()
    {
        return 265500 * SiChugPr + 52250 * MnChugPr + 263000 * PChugPr + 598000 + UShlak * 0.001 * SChugPr + 1000 * (0.9 * 1450 + 1.26 * 1500 * 0.001 * UShlak);
    }

    public double GetQp()
    {
        // Доля тепловых потерь через нижнюю часть печи, ед.")]
        var Poteri_Niz = 0.121;

        var Teploemkost_TwoAtomGaz_RZ = 1.2897 + 0.000121 * TempRezervZona;
        var Q_VosstFe = 0.001 * 31750 * Get_FeChugPr() * Get_rd();
        var Q_NizShihta = 0.001 * (URuda * (1 - OkatDolya) * Teploemk_Aglo + URuda * OkatDolya * Teploemk_Okat + UKoks * Teploemk_Koks) * TempRezervZona;

        var Q_NizGorAndDut = (GetInputQ_koks() + GetInputQ_dut() + GetInputQ_prir_gaz() - (0.001 * Get_furmgaz_udeln() * Teploemkost_TwoAtomGaz_RZ * TempRezervZona + 940 * 22.4 * Get_rd() / 56));
        var Q_PoteriRaspZapl = (GetInputQ_koks() + GetInputQ_dut() + GetInputQ_prir_gaz()) * Poteri_Niz;

        return (Q_NizGorAndDut + Q_NizShihta - Q_VosstFe - Q_PoteriRaspZapl);
    }

    public double GetIndexNiz()
    {
        double _qOptimal = GetQOptimal();
        double _Qp = GetQp();

        return 1000 * _Qp / _qOptimal;
    }

    public double GetIndexVerh()
    {
        // Температура загружаемой шихты, &deg; С
        var T_shihta_begin = 100;
        // Эквивалентный диаметр куска шихты, мм
        var EkvD_Shihta = 18d;

        // Средняя площадь сечения шахты печи, м2
        var Pech_S_shahta_sr = 3.14 * 0.25 * Math.Pow((D_Kol + D_Raspar) * 0.5, 2);
        var Pech_S_kol = 3.14 * 0.25 * Math.Pow(D_Kol, 2);

        // Кинематическая вязкость колошникового газа, м2/с
        var KG_kinvis = 0.0000001 * (1.456 * TKolGaz + 5.14 * H2KolGaz - 35.43);

        // Теплопроводность колошникового газа, Вт/м*С
        var KG_teploprovodnost = 0.001 * (19.4 + 1.826 * H2KolGaz + 0.0073 * TKolGaz);

        // Истинная теплоемкость колошникового газа, кДж/ (м3 * С)
        var KG_Ud_teploemkost = 1.283 + 0.000214 * TKolGaz + (4.3 + 0.0073 * TKolGaz) * CO2KolGaz * 0.001;

        var K_teplootdachi = 0.259 * 0.001
            * (Math.Pow(KG_Ud_teploemkost, 0.333) * Math.Pow(KG_teploprovodnost, 0.667) * Math.Pow(GET_speed_filtr_verh, 0.9) * Math.Pow(1d + TKolGaz / 273, 0.57))
            / (Math.Pow(EkvD_Shihta / 1000, 1.1) * Math.Pow(KG_kinvis, 0.57));

        var Shihta_Rashod_sec = (URuda + UKoks) * P / (24 * 60 * 60);
        var Shihta_Teploemkost = 0.25 * (1 - OkatDolya) * Teploemk_Aglo + 0.25 * OkatDolya * Teploemk_Okat + 0.5 * Teploemk_Koks;

        // Высота верхней ступени теплообмена, м
        var Pech_H_VerhStupen = 9;

        //
        double t_Index_Verh_exp = -K_teplootdachi * Pech_S_shahta_sr * Pech_H_VerhStupen * (TKolGaz - T_shihta_begin) / (Shihta_Rashod_sec * Shihta_Teploemkost * (TempRezervZona - T_shihta_begin));

        // 
        var _Index_Verh = 1 - (Shihta_Rashod_sec * Shihta_Teploemkost * Math.Pow(TempRezervZona - T_shihta_begin, 2)) /
            (K_teplootdachi * Pech_S_shahta_sr * Pech_H_VerhStupen * TempRezervZona * (TKolGaz - T_shihta_begin)) *
            (1 - Math.Pow(2.718281828459045, t_Index_Verh_exp));

        return _Index_Verh;
    }

    #endregion

    #region --- Теплоемкость колошникового газа, кДж/(кг*К)
    /// <summary>
    /// Теплоемкость колошникового газа, кДж/(кг*К)
    /// </summary>
    public double GET_Teploemk_KolGaz
    {
        get
        {
            var kolGaz = new UBF_KolGaz
            {
                Temp = TKolGaz,
                CO = COKolGaz,
                CO2 = CO2KolGaz,
                H2 = H2KolGaz,
                N2 = (100 - COKolGaz - CO2KolGaz - H2KolGaz)
            };
            double _GetOutputQ_kol_gaz = 0d;
            _GetOutputQ_kol_gaz = 0.00001 * ((CO2KolGaz * kolGaz.Get_C_CO2_kol_gaz + COKolGaz * kolGaz.Get_C_CO_kol_gaz
                                + kolGaz.N2 * kolGaz.Get_C_N2_kol_gaz + H2KolGaz * kolGaz.Get_C_H2_kol_gaz) * Get_udeln_kolgaz());
            //                  + (URuda * VlagaGRM + UIzvest * VlagaIzvest + UKoks * VlagaKoksPr +
            //                  Get_udeln_kolgaz() * H2KolGaz * Get_H2_KolGaz() / (1d - Get_H2_KolGaz())) * Get_C_H2O_kol_gaz()) * TKolGaz;

            return _GetOutputQ_kol_gaz;
        }
    }
    #endregion

    #region --- Отношение теплоемкостей потоков шихты и газа на колошнике, ед.
    /// <summary>
    /// Отношение теплоемкостей потоков шихты и газа на колошнике, ед.
    /// </summary>
    public double GET_M_Kol
    {
        get
        {
            var Wmat = Teploemk_Aglo * URuda * (1d - OkatDolya)
                + Teploemk_Okat * URuda * OkatDolya
                + Teploemk_Koks * UKoks;
            var Wgaz = Get_udeln_kolgaz() * GET_Teploemk_KolGaz;

            return (Wmat / Wgaz);
        }
    }
    #endregion

    #region --- Отношение теплоемкостей потоков шихты и газа в верхней ступени теплообмена, ед.
    /// <summary>
    /// Отношение теплоемкостей потоков шихты и газа в верхней ступени теплообмена, ед.
    /// </summary>
    public double GET_M_Verh
    {
        get
        {
            return 0.5 * (GET_M_Kol + 1d);
        }
    }
    #endregion

    #region -- Влияние мероприятий на сокращение удельного расхода кокса

    #region --- Отношение балансового количества тепла к количеству углерода кокса, сгорающего у фурм, кДж/кг Сф
    /// <summary>
    /// Отношение балансового количества тепла к количеству углерода кокса, сгорающего у фурм, кДж/кг Сф
    /// </summary>
    public double Get_prih_tepla_on_C_furm()
    {
        double _Get_prih_tepla_on_C_furm = 0d;
        _Get_prih_tepla_on_C_furm = (GetInputQ_koks() + GetInputQ_dut() - GetOutputQ_kol_gaz()) * 1000d / Get_C_out_furm();
        return _Get_prih_tepla_on_C_furm;
    }
    #endregion

    #region ---Влияние степени прямого восстановления (снижение на 0.01), кДж/кг чугуна
    /// <summary>
    /// Влияние степени прямого восстановления (снижение на 0.01), кДж/кг чугуна
    /// </summary>
    public double Get_delta_koks_Rd_kDg()
    {
        double _Get_delta_koks_Rd_kDg = 0d;
        _Get_delta_koks_Rd_kDg = (GetOutputQ_Fe() * 0.01) / Get_rd();
        return _Get_delta_koks_Rd_kDg;
    }
    #endregion
    #region ---Влияние степени прямого восстановления (снижение на 0.01), кг/т чугуна
    /// <summary>
    /// Влияние степени прямого восстановления (снижение на 0.01), кг/т чугуна
    /// </summary>
    public double Get_delta_koks_Rd()
    {
        double _Get_delta_koks_Rd = 0d;
        _Get_delta_koks_Rd = Get_delta_koks_Rd_kDg() * 1000d / (Get_prih_tepla_on_C_furm() * Get_C_nel() * 0.01);
        return _Get_delta_koks_Rd;
    }
    #endregion
    #region ---Влияние степени прямого восстановления (снижение на 0.01), %
    /// <summary>
    /// Влияние степени прямого восстановления (снижение на 0.01), %
    /// </summary>
    public double Get_delta_koks_Rd_Pr()
    {
        double _Get_delta_koks_Rd_Pr = 0d;
        _Get_delta_koks_Rd_Pr = 100.0 * Get_delta_koks_Rd() / UKoks;
        return _Get_delta_koks_Rd_Pr;
    }
    #endregion

    #region ---Влияние увеличения температуры дутья на 10°С, кДж/кг чугуна
    /// <summary>
    /// Влияние увеличения температуры дутья на 10°С, кДж/кг чугуна
    /// </summary>
    public double Get_delta_koks_Tdut_kDg()
    {
        double _Get_delta_koks_Tdut_kDg = 0d;
        _Get_delta_koks_Tdut_kDg = GetInputQ_dut() * 10d / TDut;
        return _Get_delta_koks_Tdut_kDg;
    }
    #endregion
    #region ---Влияние увеличения температуры дутья на 10°С, кг/т чугуна
    /// <summary>
    /// Влияние увеличения температуры дутья на 10°С, кг/т чугуна
    /// </summary>
    public double Get_delta_koks_Tdut()
    {
        double _Get_delta_koks_Tdut = 0d;
        _Get_delta_koks_Tdut = Get_delta_koks_Tdut_kDg() * 1000d / (Get_prih_tepla_on_C_furm() * Get_C_nel() * 0.01);
        return _Get_delta_koks_Tdut;
    }
    #endregion
    #region ---Влияние увеличения температуры дутья на 10°С, %
    /// <summary>
    /// Влияние увеличения температуры дутья на 10°С, %
    /// </summary>
    public double Get_delta_koks_Tdut_Pr()
    {
        double _Get_delta_koks_Tdut_Pr = 0d;
        _Get_delta_koks_Tdut_Pr = 100.0 * Get_delta_koks_Tdut() / UKoks;
        return _Get_delta_koks_Tdut_Pr;
    }
    #endregion

    #region ---Влияние снижения [Si] на 0.1%, кДж/кг чугуна
    /// <summary>
    /// Влияние снижения [Si] на 0.1%, кДж/кг чугуна
    /// </summary>
    public double Get_delta_koks_Si_chug_kDg()
    {
        double _Get_delta_koks_Si_chug_kDg = 0d;
        _Get_delta_koks_Si_chug_kDg = GetOutputQ_prim() * 0.1 / SiChugPr;
        return _Get_delta_koks_Si_chug_kDg;
    }
    #endregion
    #region ---Влияние снижения [Si] на 0.1%, кг/т чугуна
    /// <summary>
    /// Влияние снижения [Si] на 0.1%, кг/т чугуна
    /// </summary>
    public double Get_delta_koks_Si_chug()
    {
        double _Get_delta_koks_Si_chug = 0d;
        _Get_delta_koks_Si_chug = Get_delta_koks_Si_chug_kDg() * 1000d / (Get_prih_tepla_on_C_furm() * Get_C_nel() * 0.01);
        return _Get_delta_koks_Si_chug;
    }
    #endregion
    #region ---Влияние снижения [Si] на 0.1%, %
    /// <summary>
    /// Влияние снижения [Si] на 0.1%, %
    /// </summary>
    public double Get_delta_koks_Si_chug_Pr()
    {
        double _Get_delta_koks_Si_chug_Pr = 0d;
        _Get_delta_koks_Si_chug_Pr = 100.0 * Get_delta_koks_Si_chug() / UKoks;
        return _Get_delta_koks_Si_chug_Pr;
    }
    #endregion

    #region ---Влияние снижения выхода шлака на 10 кг/т чугуна, кДж/кг чугуна
    /// <summary>
    /// Влияние снижения выхода шлака на 10 кг/т чугуна, кДж/кг чугуна
    /// </summary>
    public double Get_delta_koks_shlak_kDg()
    {
        double _Get_delta_koks_shlak_kDg = 0d;
        //_Get_delta_koks_shlak_kDg = (GetOutputQ_desulf() + GetOutputQ_shlak()) * 10d / UShlak ;
        _Get_delta_koks_shlak_kDg = GetOutputQ_shlak() * 10d / UShlak;
        return _Get_delta_koks_shlak_kDg;
    }
    #endregion
    #region ---Влияние снижения выхода шлака на 10 кг/т чугуна, кг/т чугуна
    /// <summary>
    /// Влияние снижения выхода шлака на 10 кг/т чугуна, кг/т чугуна
    /// </summary>
    public double Get_delta_koks_shlak()
    {
        double _Get_delta_koks_shlak = 0d;
        _Get_delta_koks_shlak = Get_delta_koks_shlak_kDg() * 1000d / (Get_prih_tepla_on_C_furm() * Get_C_nel() * 0.01);
        return _Get_delta_koks_shlak;
    }
    #endregion
    #region ---Влияние снижения выхода шлака на 10 кг/т чугуна, %
    /// <summary>
    /// Влияние снижения выхода шлака на 10 кг/т чугуна, %
    /// </summary>
    public double Get_delta_koks_shlak_Pr()
    {
        double _Get_delta_koks_shlak_Pr = 0d;
        _Get_delta_koks_shlak_Pr = 100.0 * Get_delta_koks_shlak() / UKoks;
        return _Get_delta_koks_shlak_Pr;
    }
    #endregion

    #region ---Влияние снижения влажности дутья на 1 г/м3, кДж/кг чугуна
    /// <summary>
    /// Влияние снижения влажности дутья на 1 г/м3, кДж/кг чугуна
    /// </summary>
    public double Get_delta_koks_vlaga_dut_kDg()
    {
        double _Get_delta_koks_vlaga_dut_kDg = 0d;
        //_Get_delta_koks_vlaga_dut_kDg = (GetOutputQ_vosst_oksid() + GetOutputQ_vlaga_dut()) * 1d / Get_VlagaDut();
        _Get_delta_koks_vlaga_dut_kDg = GetOutputQ_vlaga_dut() / Get_VlagaDut();
        return _Get_delta_koks_vlaga_dut_kDg;
    }
    #endregion
    #region ---Влияние снижения влажности дутья на 1 г/м3, кг/т чугуна
    /// <summary>
    /// Влияние снижения влажности дутья на 1 г/м3, кг/т чугуна
    /// </summary>
    public double Get_delta_koks_vlaga_dut()
    {
        double _Get_delta_koks_vlaga_dut = 0d;
        _Get_delta_koks_vlaga_dut = Get_delta_koks_vlaga_dut_kDg() * 1000d / (Get_prih_tepla_on_C_furm() * Get_C_nel() * 0.01);
        return _Get_delta_koks_vlaga_dut;
    }
    #endregion
    #region ---Влияние снижения влажности дутья на 1 г/м3, %
    /// <summary>
    /// Влияние снижения влажности дутья на 1 г/м3, %
    /// </summary>
    public double Get_delta_koks_vlaga_dut_Pr()
    {
        double _Get_delta_koks_vlaga_dut_Pr = 0d;
        _Get_delta_koks_vlaga_dut_Pr = 100.0 * Get_delta_koks_vlaga_dut() / UKoks;
        return _Get_delta_koks_vlaga_dut_Pr;
    }
    #endregion

    #region ---Влияние снижения тепловых потерь на 1 %, кДж/кг чугуна
    /// <summary>
    /// Влияние снижения тепловых потерь на 1 %, кДж/кг чугуна
    /// </summary>
    public double Get_delta_koks_poteri_tepla_kDg()
    {
        double _Get_delta_koks_poteri_tepla_kDg = 0d;
        _Get_delta_koks_poteri_tepla_kDg = GetPoteriQ() * 1d / GetPoteriQ_Pr();
        return _Get_delta_koks_poteri_tepla_kDg;
    }
    #endregion
    #region ---Влияние снижения тепловых потерь на 1 %, кг/т чугуна
    /// <summary>
    /// Влияние снижения тепловых потерь на 1 %, кг/т чугуна
    /// </summary>
    public double Get_delta_koks_poteri_tepla()
    {
        double _Get_delta_koks_poteri_tepla = 0d;
        _Get_delta_koks_poteri_tepla = Get_delta_koks_poteri_tepla_kDg() * 1000d / (Get_prih_tepla_on_C_furm() * Get_C_nel() * 0.01);
        return _Get_delta_koks_poteri_tepla;
    }
    #endregion
    #region ---Влияние снижения тепловых потерь на 1 %, %
    /// <summary>
    /// Влияние снижения тепловых потерь на 1 %, %
    /// </summary>
    public double Get_delta_koks_poteri_tepla_Pr()
    {
        double _Get_delta_koks_poteri_tepla_Pr = 0d;
        _Get_delta_koks_poteri_tepla_Pr = 100.0 * Get_delta_koks_poteri_tepla() / UKoks;
        return _Get_delta_koks_poteri_tepla_Pr;
    }
    #endregion

    #region ---Влияние увеличения расхода природного газа на 10 м3/т чугуна, кДж/кг чугуна
    /// <summary>
    /// Влияние увеличения расхода природного газа на 10 м3/т чугуна, кДж/кг чугуна
    /// </summary>
    public double Get_delta_koks_prir_gaz_kDg()
    {
        double _Get_delta_koks_prir_gaz_kDg = 0d;
        _Get_delta_koks_prir_gaz_kDg = GetInputQ_prir_gaz() * 10d / VCH4Ud;
        return _Get_delta_koks_prir_gaz_kDg;
    }
    #endregion
    #region ---Влияние увеличения расхода природного газа на 10 м3/т чугуна, кг/т чугуна
    /// <summary>
    /// Влияние увеличения расхода природного газа на 10 м3/т чугуна, кг/т чугуна
    /// </summary>
    public double Get_delta_koks_prir_gaz()
    {
        double _Get_delta_koks_prir_gaz = 0d;
        _Get_delta_koks_prir_gaz = Get_delta_koks_prir_gaz_kDg() * 1000d / (Get_prih_tepla_on_C_furm() * Get_C_nel() * 0.01);
        return _Get_delta_koks_prir_gaz;
    }
    #endregion
    #region ---Влияние увеличения расхода природного газа на 10 м3/т чугуна, %
    /// <summary>
    /// Влияние увеличения расхода природного газа на 10 м3/т чугуна, %
    /// </summary>
    public double Get_delta_koks_prir_gaz_Pr()
    {
        double _Get_delta_koks_prir_gaz_Pr = 0d;
        _Get_delta_koks_prir_gaz_Pr = 100.0 * Get_delta_koks_prir_gaz() / UKoks;
        return _Get_delta_koks_prir_gaz_Pr;
    }
    #endregion

    #endregion Влияние мероприятий на сокращение удельного расхода кокса

    #endregion
}
