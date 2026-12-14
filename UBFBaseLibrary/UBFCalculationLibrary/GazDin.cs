using System.ComponentModel;

namespace UBFCalculationLibrary;

[Serializable]
public class GazDin : ICloneable
{
    public GazDin() { }

    #region --Исходные данные
    #region --- Жидкие продукты доменной плавки: чугун

    #region ---Содержание элементов:[Si], %
    protected double _Si_chugun;
    protected double _Si_chugunMin = 0d;
    protected double _Si_chugunMax = 100d;
    /// <summary>
    /// Содержание [Si] в чугуне, %
    /// </summary>
    public double Si_chugun
    {
        get { return _Si_chugun; }
        set
        {
            if (value < _Si_chugunMin || value > _Si_chugunMax)
                throw new ArgumentException("Ошибка ввода: Содержание элементов:[Si]", "Si_chugun");
            else if (_Si_chugun != value)
                _Si_chugun = value;
        }
    }
    #endregion

    #region ---Содержание элементов:[Mn], %
    protected double _Mn_chugun;
    protected double _Mn_chugunMin = 0d;
    protected double _Mn_chugunMax = 100d;
    /// <summary>
    /// Содержание [Mn] в чугуне, %
    /// </summary>
    public double Mn_chugun
    {
        get { return _Mn_chugun; }
        set
        {
            if (value < _Mn_chugunMin || value > _Mn_chugunMax)
                throw new ArgumentException("Ошибка ввода: Содержание элементов:[Mn]", "Mn_chugun");
            else if (_Mn_chugun != value)
                _Mn_chugun = value;
        }
    }
    #endregion

    #region ---Содержание элементов:[S], %
    protected double _S_chugun;
    protected double _S_chugunMin = 0d;
    protected double _S_chugunMax = 100d;
    /// <summary>
    /// Содержание [S] в чугуне, %
    /// </summary>
    public double S_chugun
    {
        get { return _S_chugun; }
        set
        {
            if (value < _S_chugunMin || value > _S_chugunMax)
                throw new ArgumentException("Ошибка ввода: Содержание элементов:[S]", "S_chugun");
            else if (_S_chugun != value)
                _S_chugun = value;
        }
    }
    #endregion

    #region ---Содержание элементов:[P], %
    protected double _P_chugun;
    protected double _P_chugunMin = 0d;
    protected double _P_chugunMax = 100d;
    /// <summary>
    /// Содержание [P] в чугуне, %
    /// </summary>
    public double P_chugun
    {
        get { return _P_chugun; }
        set
        {
            if (value < _P_chugunMin || value > _P_chugunMax)
                throw new ArgumentException("Ошибка ввода: Содержание элементов:[P]", "P_chugun");
            else if (_P_chugun != value)
                _P_chugun = value;
        }
    }
    #endregion

    #region ---Содержание элементов:[Ti], %
    protected double _Ti_chugun;
    protected double _Ti_chugunMin = 0d;
    protected double _Ti_chugunMax = 100d;
    /// <summary>
    /// Содержание [Ti] в чугуне, %
    /// </summary>
    public double Ti_chugun
    {
        get { return _Ti_chugun; }
        set
        {
            if (value < _Ti_chugunMin || value > _Ti_chugunMax)
                throw new ArgumentException("Ошибка ввода: Содержание элементов:[Ti]", "Ti_chugun");
            else if (_Ti_chugun != value)
                _Ti_chugun = value;
        }
    }
    #endregion

    #region ---Содержание элементов:[Cr], %
    protected double _Cr_chugun;
    protected double _Cr_chugunMin = 0d;
    protected double _Cr_chugunMax = 100d;
    /// <summary>
    /// Содержание [Cr] в чугуне, %
    /// </summary>
    public double Cr_chugun
    {
        get { return _Cr_chugun; }
        set
        {
            if (value < _Cr_chugunMin || value > _Cr_chugunMax)
                throw new ArgumentException("Ошибка ввода: Содержание элементов:[Cr]", "Cr_chugun");
            else if (_Cr_chugun != value)
                _Cr_chugun = value;
        }
    }
    #endregion

    #region ---Содержание элементов:[C], %
    protected double _C_chugun;
    protected double _C_chugunMin = 0d;
    protected double _C_chugunMax = 100d;
    /// <summary>
    /// Содержание [C] в чугуне, %
    /// </summary>
    public double C_chugun
    {
        get { return _C_chugun; }
        set
        {
            if (value < _C_chugunMin || value > _C_chugunMax)
                throw new ArgumentException("Ошибка ввода: Содержание элементов:[C]", "C_chugun");
            else if (_C_chugun != value)
                _C_chugun = value;
        }
    }
    #endregion

    #endregion --- Жидкие продукты доменной плавки: чугун

    #region --- Геометрические параметры доменной печи

    #region ---Диаметр горна, м
    protected double _diam_gorn;
    protected double _diam_gornMin = 0d;
    protected double _diam_gornMax = 20d;
    /// <summary>
    /// Диаметр горна доменной печи, м
    /// </summary>
    public double diam_gorn
    {
        get { return _diam_gorn; }
        set
        {
            if (value < _diam_gornMin || value > _diam_gornMax)
                throw new ArgumentException("Ошибка ввода: Диаметр горна", "diam_gorn");
            else if (_diam_gorn != value)
                _diam_gorn = value;
        }
    }
    #endregion

    #region ---Диаметр распара, м
    protected double _diam_raspar;
    protected double _diam_rasparMin = 0d;
    protected double _diam_rasparMax = 20d;
    /// <summary>
    /// Диаметр распара доменной печи, м
    /// </summary>
    public double diam_raspar
    {
        get { return _diam_raspar; }
        set
        {
            if (value < _diam_rasparMin || value > _diam_rasparMax)
                throw new ArgumentException("Ошибка ввода: Диаметр распара", "diam_raspar");
            else if (_diam_raspar != value)
                _diam_raspar = value;
        }
    }
    #endregion

    #region ---Диаметр колошника, м
    protected double _diam_koloshnik;
    protected double _diam_koloshnikMin = 0d;
    protected double _diam_koloshnikMax = 20d;
    /// <summary>
    /// Диаметр колошника доменной печи, м
    /// </summary>
    public double diam_koloshnik
    {
        get { return _diam_koloshnik; }
        set
        {
            if (value < _diam_koloshnikMin || value > _diam_koloshnikMax)
                throw new ArgumentException("Ошибка ввода: Диаметр колошника", "diam_koloshnik");
            else if (_diam_koloshnik != value)
                _diam_koloshnik = value;
        }
    }
    #endregion

    #region ---Высота заплечиков, м
    protected double _height_zaplechik;
    protected double _height_zaplechikMin = 0d;
    protected double _height_zaplechikMax = 10d;
    /// <summary>
    /// Высота заплечиков доменной печи, м
    /// </summary>
    public double height_zaplechik
    {
        get { return _height_zaplechik; }
        set
        {
            if (value < _height_zaplechikMin || value > _height_zaplechikMax)
                throw new ArgumentException("Ошибка ввода: Высота заплечиков ", "height_zaplechik");
            else if (_height_zaplechik != value)
                _height_zaplechik = value;
        }
    }
    #endregion

    #region ---Высота распара, м
    protected double _height_raspar;
    protected double _height_rasparMin = 0d;
    protected double _height_rasparMax = 10d;
    /// <summary>
    /// Высота распара доменной печи, м
    /// </summary>
    public double height_raspar
    {
        get { return _height_raspar; }
        set
        {
            if (value < _height_rasparMin || value > _height_rasparMax)
                throw new ArgumentException("Ошибка ввода: Высота  распара", "height_raspar");
            else if (_height_raspar != value)
                _height_raspar = value;
        }
    }
    #endregion

    #region ---Высота шахты, м
    protected double _height_shahta;
    protected double _height_shahtaMin = 0d;
    protected double _height_shahtaMax = 40d;
    /// <summary>
    /// Высота шахты доменной печи, м
    /// </summary>
    public double height_shahta
    {
        get { return _height_shahta; }
        set
        {
            if (value < _height_shahtaMin || value > _height_shahtaMax)
                throw new ArgumentException("Ошибка ввода: Высота шахты", "height_shahta");
            else if (_height_shahta != value)
                _height_shahta = value;
        }
    }
    #endregion

    #region --- Расстояние от летки до импульсного отверстия, м
    protected double _height_ImpulseHole;
    protected double _height_ImpulseHoleMin = 0d;
    protected double _height_ImpulseHoleMax = 40d;
    /// <summary>
    /// Расстояние от летки до импульсного отверстия, м
    /// </summary>
    public double HeightImpulseHole
    {
        get { return _height_ImpulseHole; }
        set
        {
            if (value < _height_ImpulseHoleMin || value > _height_ImpulseHoleMax)
                throw new ArgumentException("Ошибка ввода: Расстояние от летки до импульсного отверстия", "HeightImpulseHole");
            else if (_height_ImpulseHole != value)
                _height_ImpulseHole = value;
        }
    }
    #endregion

    #region ---Высота колошника, м
    protected double _height_koloshnik;
    protected double _height_koloshnikMin = 0d;
    protected double _height_koloshnikMax = 10d;
    /// <summary>
    /// Высота колошника доменной печи, м
    /// </summary>
    public double height_koloshnik
    {
        get { return _height_koloshnik; }
        set
        {
            if (value < _height_koloshnikMin || value > _height_koloshnikMax)
                throw new ArgumentException("Ошибка ввода: Высота колошника ", "height_koloshnik");
            else if (_height_koloshnik != value)
                _height_koloshnik = value;
        }
    }
    #endregion

    #endregion

    #region --- Режимные параметры плавки

    #region ---Суточная производительность печи по чугуну, т/сут
    protected double _proizvodit_chugun;
    protected double _proizvodit_chugunMin = 0d;
    protected double _proizvodit_chugunMax = 10000d;
    /// <summary>
    /// Суточная производительность печи по чугуну, т/сут
    /// </summary>
    public double proizvodit_chugun
    {
        get { return _proizvodit_chugun; }
        set
        {
            if (value < _proizvodit_chugunMin || value > _proizvodit_chugunMax)
                throw new ArgumentException("Ошибка ввода: Суточная производительность печи по чугуну", "proizvodit_chugun");
            else if (_proizvodit_chugun != value)
                _proizvodit_chugun = value;
        }
    }
    #endregion

    #region ---Удельный расход кокса, кг/т чугуна
    protected double _udeln_koks;
    protected double _udeln_koksMin = 0d;
    protected double _udeln_koksMax = 2000d;
    /// <summary>
    /// Удельный расход кокса, кг/т чугуна
    /// </summary>
    public double udeln_koks
    {
        get { return _udeln_koks; }
        set
        {
            if (value < _udeln_koksMin || value > _udeln_koksMax)
                throw new ArgumentException("Ошибка ввода: Удельный расход кокса", "udeln_koks");
            else if (_udeln_koks != value)
                _udeln_koks = value;
        }
    }
    #endregion

    #region ---Номинальное время работы, сут.
    protected double _nomin_time;
    protected double _nomin_timeMin = 0d;
    protected double _nomin_timeMax = 31d;
    /// <summary>
    /// Номинальное время работы доменной печи, сут.
    /// </summary> 
    public double nomin_time
    {
        get { return _nomin_time; }
        set
        {
            if (value < _nomin_timeMin || value > _nomin_timeMax)
                throw new ArgumentException("Ошибка ввода: Номинальное время работы, сут.", "nomin_time");
            else if (_nomin_time != value)
                _nomin_time = value;
        }
    }
    #endregion

    #region ---Текущие простои, % к номинальному времени
    protected double _tek_prostoi_time;
    protected double _tek_prostoi_timeMin = 0d;
    protected double _tek_prostoi_timeMax = 100d;
    /// <summary>
    /// Текущие простои, % к номинальному времени
    /// </summary> 
    public double tek_prostoi_time
    {
        get { return _tek_prostoi_time; }
        set
        {
            if (value < _tek_prostoi_timeMin || value > _tek_prostoi_timeMax)
                throw new ArgumentException("Ошибка ввода: Текущие простои, % к номинальному времени", "tek_prostoi_time");
            else if (_tek_prostoi_time != value)
                _tek_prostoi_time = value;
        }
    }
    #endregion

    #region ---Тихий ход, % к номинальному времени
    protected double _tih_hod_time;
    protected double _tih_hod_timeMin = 0d;
    protected double _tih_hod_timeMax = 100d;
    /// <summary>
    /// Тихий ход, % к номинальному времени
    /// </summary> 
    public double tih_hod_time
    {
        get { return _tih_hod_time; }
        set
        {
            if (value < _tih_hod_timeMin || value > _tih_hod_timeMax)
                throw new ArgumentException("Ошибка ввода: Тихий ход, % к номинальному времени", "tih_hod_time");
            else if (_tih_hod_time != value)
                _tih_hod_time = value;
        }
    }
    #endregion

    #region ---Уровень засыпи, м
    protected double _uroven_zasypi;
    protected double _uroven_zasypiMin = 0d;
    protected double _uroven_zasypiMax = 20d;
    /// <summary>
    /// Уровень засыпи доменной печи, м
    /// </summary>
    public double uroven_zasypi
    {
        get { return _uroven_zasypi; }
        set
        {
            if (value < _uroven_zasypiMin || value > _uroven_zasypiMax)
                throw new ArgumentException("Ошибка ввода: Уровень засыпи", "uroven_zasypi");
            else if (_uroven_zasypi != value)
                _uroven_zasypi = value;
        }
    }
    #endregion

    #region ---Избыточное давление горячего дутья, ати
    protected double _davlen_izb_dut;
    protected double _davlen_izb_dutMin = 0d;
    protected double _davlen_izb_dutMax = 10d;
    /// <summary>
    /// Избыточное давление горячего дутья, ати
    /// </summary>
    public double davlen_izb_dut
    {
        get { return _davlen_izb_dut; }
        set
        {
            if (value < _davlen_izb_dutMin || value > _davlen_izb_dutMax)
                throw new ArgumentException("Ошибка ввода: Избыточное давление горячего дутья", "davlen_izb_dut");
            else if (_davlen_izb_dut != value)
                _davlen_izb_dut = value;
        }
    }
    #endregion

    #region ---Избыточное давление колошникового газа, ати
    protected double _davlen_izb_koloshnik_gaz;
    protected double _davlen_izb_koloshnik_gazMin = 0d;
    protected double _davlen_izb_koloshnik_gazMax = 10d;
    /// <summary>
    /// Избыточное давление колошникового газа, ати
    /// </summary>
    public double davlen_izb_koloshnik_gaz
    {
        get { return _davlen_izb_koloshnik_gaz; }
        set
        {
            if (value < _davlen_izb_koloshnik_gazMin || value > _davlen_izb_koloshnik_gazMax)
                throw new ArgumentException("Ошибка ввода: Избыточное давление колошникового газа", "davlen_izb_koloshnik_gaz");
            else if (_davlen_izb_koloshnik_gaz != value)
                _davlen_izb_koloshnik_gaz = value;
        }
    }
    #endregion

    #region ---Потери давления горячего дутья по тракту подачи, доли ед.
    protected double _poteri_dut;
    protected double _poteri_dutMin = 0d;
    protected double _poteri_dutMax = 100d;
    /// <summary>
    /// Потери давления горячего дутья по тракту подачи, %
    /// </summary>
    public double poteri_dut
    {
        get { return _poteri_dut; }
        set
        {
            if (value < _poteri_dutMin || value > _poteri_dutMax)
                throw new ArgumentException("Ошибка ввода: Потери давления горячего дутья по тракту подачи", "poteri_dut");
            else if (_poteri_dut != value)
                _poteri_dut = value;
        }
    }
    #endregion

    #region ---Число работающих воздушных фурм, шт
    protected double _kolvo_furm;
    protected double _kolvo_furmMin = 0d;
    protected double _kolvo_furmMax = 50d;
    /// <summary>
    /// Количество работающих воздушных фурм на доменной печи, шт.
    /// </summary>
    public double kolvo_furm
    {
        get { return _kolvo_furm; }
        set
        {
            if (value < _kolvo_furmMin || value > _kolvo_furmMax)
                throw new ArgumentException("Ошибка ввода: Число работающих воздушных фурм", "kolvo_furm");
            else if (_kolvo_furm != value)
                _kolvo_furm = value;
        }
    }
    #endregion

    #region ---Диаметр воздушных фурм, мм
    protected double _diam_furm;
    protected double _diam_furmMin = 0d;
    protected double _diam_furmMax = 1000d;
    /// <summary>
    /// Диаметр воздушных фурм доменной печи, мм
    /// </summary>
    public double diam_furm
    {
        get { return _diam_furm; }
        set
        {
            if (value < _diam_furmMin || value > _diam_furmMax)
                throw new ArgumentException("Ошибка ввода: Диаметр воздушных фурм", "diam_furm");
            else if (_diam_furm != value)
                _diam_furm = value;
        }
    }
    #endregion

    #region ---Длина фурм, мм
    protected double _dlina_furm;
    protected double _dlina_furmMin = 0d;
    protected double _dlina_furmMax = 500d;
    /// <summary>
    /// Длина воздушной фурмы доменной печи, мм
    /// </summary>
    public double dlina_furm
    {
        get { return _dlina_furm; }
        set
        {
            if (value < _dlina_furmMin || value > _dlina_furmMax)
                throw new ArgumentException("Ошибка ввода: Длина фурм", "dlina_furm");
            else if (_dlina_furm != value)
                _dlina_furm = value;
        }
    }
    #endregion

    #region ---Критическая степень уравновешивания шихты, %
    protected double _stepen_urav_krit;
    protected double _stepen_urav_kritMin = 0d;
    protected double _stepen_urav_kritMax = 100d;
    /// <summary>
    /// Критическая степень уравновешивания шихты, %
    /// </summary>
    public double stepen_urav_krit
    {
        get { return _stepen_urav_krit; }
        set
        {
            if (value < _stepen_urav_kritMin || value > _stepen_urav_kritMax)
                throw new ArgumentException("Ошибка ввода: Критическая степень уравновешивания шихты", "stepen_urav_krit");
            else if (_stepen_urav_krit != value)
                _stepen_urav_krit = value;
        }
    }
    #endregion

    #region ---Перепад давления общий, атм
    protected double _perepad_all;
    protected double _perepad_allMin = 0d;
    protected double _perepad_allMax = 12d;
    /// <summary>
    /// Перепад давления общий, атм
    /// </summary>
    public double perepad_all
    {
        get { return _perepad_all; }
        set
        {
            if (value < _perepad_allMin || value > _perepad_allMax)
                throw new ArgumentException("Ошибка ввода: Перепад давления общий (расч.)", "perepad_all");
            else if (_perepad_all != value)
                _perepad_all = value;
        }
    }
    #endregion

    #region ---Перепад давления нижний, атм
    protected double _perepad_niz;
    protected double _perepad_nizMin = 0d;
    protected double _perepad_nizMax = 12d;
    /// <summary> 
    /// Перепад давления нижний, атм
    /// </summary>
    public double perepad_niz
    {
        get { return _perepad_niz; }
        set
        {
            if (value < _perepad_nizMin || value > _perepad_nizMax)
                throw new ArgumentException("Ошибка ввода: Нижний перепад давления (расч.)", "perepad_niz");
            else if (_perepad_niz != value)
                _perepad_niz = value;
        }
    }
    #endregion

    #region ---Перепад давления верхний, атм
    protected double _perepad_verh;
    protected double _perepad_verhMin = 0d;
    protected double _perepad_verhMax = 12d;
    /// <summary> 
    /// Перепад давления верхний, атм
    /// </summary>
    public double perepad_verh
    {
        get { return _perepad_verh; }
        set
        {
            if (value < _perepad_verhMin || value > _perepad_verhMax)
                throw new ArgumentException("Ошибка ввода: Верхний перепад давления (расч.)", "perepad_verh");
            else if (_perepad_verh != value)
                _perepad_verh = value;
        }
    }
    #endregion

    #region ---Теплота неполного горения природного газа, кДж/м3
    protected double _teplota_nepoln_prir_gaz;
    protected double _teplota_nepoln_prir_gazMin = 0d;
    protected double _teplota_nepoln_prir_gazMax = 5000d;
    /// <summary>
    /// Теплота неполного горения природного газа, кДж/м3
    /// </summary>
    public double teplota_nepoln_prir_gaz
    {
        get { return _teplota_nepoln_prir_gaz; }
        set
        {
            if (value < _teplota_nepoln_prir_gazMin || value > _teplota_nepoln_prir_gazMax)
                throw new ArgumentException("Ошибка ввода: Теплота неполного горения природного газа", "teplota_nepoln_prir_gaz");
            else if (_teplota_nepoln_prir_gaz != value)
                _teplota_nepoln_prir_gaz = value;
        }
    }
    #endregion

    #endregion --- Режимные параметры плавки

    #region --- Характеристики ЖРМ

    #region --- Теплоемкость агломерата, кДж/(кг* К)
    /// <summary>
    /// Теплоемкость агломерата, кДж/(кг* К)
    /// </summary>
    public double Teploemk_Aglo { get; set; }
    #endregion

    #region --- Теплоемкость окатышей, кДж/(кг* К)
    /// <summary>
    /// Теплоемкость окатышей, кДж/(кг* К)
    /// </summary>
    public double Teploemk_Okat { get; set; }
    #endregion

    #region ---Удельный расход железорудного материала, кг/т чугуна
    protected double _udeln_zhelezorud;
    protected double _udeln_zhelezorudMin = 0d;
    protected double _udeln_zhelezorudMax = 5000d;
    /// <summary>
    /// Удельный расход железорудного материала, кг/т чугуна
    /// </summary>
    public double udeln_zhelezorud
    {
        get { return _udeln_zhelezorud; }
        set
        {
            if (value < _udeln_zhelezorudMin || value > _udeln_zhelezorudMax)
                throw new ArgumentException("Ошибка ввода: Удельный расход железорудного материала", "udeln_zhelezorud");
            else if (_udeln_zhelezorud != value)
                _udeln_zhelezorud = value;
        }
    }
    #endregion

    #region ---Доля окатышей в железорудной части шихты
    protected double _dolya_okat;
    protected double _dolya_okatMin = 0d;
    protected double _dolya_okatMax = 100d;
    /// <summary>
    /// Доля окатышей в железорудной части шихты, доли ед.
    /// </summary>
    public double dolya_okat
    {
        get { return _dolya_okat; }
        set
        {
            if (value < _dolya_okatMin || value > _dolya_okatMax)
                throw new ArgumentException("Ошибка ввода: Доля окатышей в железорудной части шихты", "dolya_okat");
            else if (_dolya_okat != value)
                _dolya_okat = value;
        }
    }
    #endregion

    #region ---Плотность окатышей, т/м3
    protected double _plotn_okat;
    protected double _plotn_okatMin = 0d;
    protected double _plotn_okatMax = 10d;
    /// <summary>
    /// Плотность окатышей, т/м3
    /// </summary>
    public double plotn_okat
    {
        get { return _plotn_okat; }
        set
        {
            if (value < _plotn_okatMin || value > _plotn_okatMax)
                throw new ArgumentException("Ошибка ввода: Плотность окатышей", "plotn_okat");
            else if (_plotn_okat != value)
                _plotn_okat = value;
        }
    }
    #endregion

    #region ---Плотность агломерата, т/м3
    protected double _plotn_aglo;
    protected double _plotn_agloMin = 0d;
    protected double _plotn_agloMax = 10d;
    /// <summary>
    /// Плотность агломерата, т/м3
    /// </summary>
    public double plotn_aglo
    {
        get { return _plotn_aglo; }
        set
        {
            if (value < _plotn_agloMin || value > _plotn_agloMax)
                throw new ArgumentException("Ошибка ввода: Плотность агломерата", "plotn_aglo");
            else if (_plotn_aglo != value)
                _plotn_aglo = value;
        }
    }
    #endregion

    #region ---Содержание агломерата, куски более 25 мм, %
    protected double _aglo_25Plus;
    protected double _aglo_25PlusMin = 0d;
    protected double _aglo_25PlusMax = 100d;
    /// <summary>
    /// Фракция агломерата более 25 мм, %
    /// </summary>
    public double aglo_25Plus
    {
        get { return _aglo_25Plus; }
        set
        {
            if (value < _aglo_25PlusMin || value > _aglo_25PlusMax)
                throw new ArgumentException("Ошибка ввода: Содержание агломерата, куски более 25 мм", "aglo_25Plus");
            else if (_aglo_25Plus != value)
                _aglo_25Plus = value;
        }
    }
    #endregion

    #region ---Содержание агломерата, куски 25-10 мм, %
    protected double _aglo_25_10;
    protected double _aglo_25_10Min = 0d;
    protected double _aglo_25_10Max = 100d;
    /// <summary>
    /// Фракция агломерата 10-25 мм, %
    /// </summary>
    public double aglo_25_10
    {
        get { return _aglo_25_10; }
        set
        {
            if (value < _aglo_25_10Min || value > _aglo_25_10Max)
                throw new ArgumentException("Ошибка ввода: Содержание агломерата, куски 25-10 мм", "aglo_10");
            else if (_aglo_25_10 != value)
                _aglo_25_10 = value;
        }
    }
    #endregion

    #region ---Содержание агломерата, куски 10-5 мм, %
    protected double _aglo_10_5;
    protected double _aglo_10_5Min = 0d;
    protected double _aglo_10_5Max = 100d;
    /// <summary>
    /// Фракция агломерата 5-10 мм, %
    /// </summary>
    public double aglo_10_5
    {
        get { return _aglo_10_5; }
        set
        {
            if (value < _aglo_10_5Min || value > _aglo_10_5Max)
                throw new ArgumentException("Ошибка ввода: Содержание агломерата, куски 10-5 мм", "aglo_10_5");
            else if (_aglo_10_5 != value)
                _aglo_10_5 = value;
        }
    }
    #endregion

    #region ---Содержание агломерата, куски 5-0 мм, %
    protected double _aglo_5_0;
    protected double _aglo_5_0Min = 0d;
    protected double _aglo_5_0Max = 100d;
    /// <summary>
    /// Фракция агломерата менее 5 мм, %
    /// </summary>
    public double aglo_5_0
    {
        get { return _aglo_5_0; }
        set
        {
            if (value < _aglo_5_0Min || value > _aglo_5_0Max)
                throw new ArgumentException("Ошибка ввода: Содержание агломерата, куски 5-0 мм", "aglo_5_0");
            else if (_aglo_5_0 != value)
                _aglo_5_0 = value;
        }
    }
    #endregion

    #region ---Содержание окатышей, куски более 10 мм, %
    protected double _okat_10Plus;
    protected double _okat_10PlusMin = 0d;
    protected double _okat_10PlusMax = 100d;
    /// <summary>
    /// Фракция окатышей более 10 мм, %
    /// </summary>
    public double okat_10Plus
    {
        get { return _okat_10Plus; }
        set
        {
            if (value < _okat_10PlusMin || value > _okat_10PlusMax)
                throw new ArgumentException("Ошибка ввода: Содержание окатышей, куски более 10 мм", "okat_10Plus");
            else if (_okat_10Plus != value)
                _okat_10Plus = value;
        }
    }
    #endregion

    #region ---Содержание окатышей, куски 10-5 мм, %
    protected double _okat_10_5;
    protected double _okat_10_5Min = 0d;
    protected double _okat_10_5Max = 100d;
    /// <summary>
    /// Фракция окатышей 5-10 мм, %
    /// </summary>
    public double okat_10_5
    {
        get { return _okat_10_5; }
        set
        {
            if (value < _okat_10_5Min || value > _okat_10_5Max)
                throw new ArgumentException("Ошибка ввода: Содержание окатышей, куски 10-5 мм", "okat_10_5");
            else if (_okat_10_5 != value)
                _okat_10_5 = value;
        }
    }
    #endregion

    #region ---Содержание окатышей, куски 5-0 мм, %
    protected double _okat_5_0;
    protected double _okat_5_0Min = 0d;
    protected double _okat_5_0Max = 100d;
    /// <summary>
    /// Фракция окатышей менее 5 мм, %
    /// </summary>
    public double okat_5_0
    {
        get { return _okat_5_0; }
        set
        {
            if (value < _okat_5_0Min || value > _okat_5_0Max)
                throw new ArgumentException("Ошибка ввода: Содержание окатышей, куски 5-0 мм", "okat_5_0");
            else if (_okat_5_0 != value)
                _okat_5_0 = value;
        }
    }
    #endregion

    #region ---Содержание железа в железорудной части шихты, %
    protected double _FeInGRM;
    protected double _FeInGRMMin = 0d;
    protected double _FeInGRMMax = 100d;
    /// <summary>
    /// Содержание железа в железорудной части шихты, %
    /// </summary>
    public double FeInGRM
    {
        get { return _FeInGRM; }
        set
        {
            if (value < _FeInGRMMin || value > _FeInGRMMax)
                throw new ArgumentException("Ошибка ввода: Содержание железа в железорудной части шихты, %", "FeInGRM");
            else if (_FeInGRM != value)
                _FeInGRM = value;
        }
    }
    #endregion

    #endregion

    #region --- Характеристики кокса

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
    #endregion

    #region ---Плотность кокса, т/м3
    protected double _plotn_koks;
    protected double _plotn_koksMin = 0d;
    protected double _plotn_koksMax = 10d;
    public double plotn_koks
    {
        get { return _plotn_koks; }
        set
        {
            if (value < _plotn_koksMin || value > _plotn_koksMax)
                throw new ArgumentException("Ошибка ввода: Плотность кокса", "plotn_koks");
            else if (_plotn_koks != value)
                _plotn_koks = value;
        }
    }
    #endregion

    #region ---Теплоёмкость кокса, кДж/(кг*К)
    protected double _teploemk_koks;
    protected double _teploemk_koksMin = 0d;
    protected double _teploemk_koksMax = 5d;
    /// <summary>
    /// Теплоемкость кокса, кДж/(кг*К)
    /// </summary>
    public double teploemk_koks
    {
        get { return _teploemk_koks; }
        set
        {
            if (value < _teploemk_koksMin || value > _teploemk_koksMax)
                throw new ArgumentException("Ошибка ввода: Теплоёмкость кокса", "teploemk_koks");
            else if (_teploemk_koks != value)
                _teploemk_koks = value;
        }
    }
    #endregion

    #region ---Температура кокса, пришедшего к фурмам, °С
    protected double _temp_koks;
    protected double _temp_koksMin = 0d;
    protected double _temp_koksMax = 2500d;
    /// <summary>
    /// Температура кокса, пришедшего к фурмам, °С
    /// </summary>
    public double temp_koks
    {
        get { return _temp_koks; }
        set
        {
            if (value < _temp_koksMin || value > _temp_koksMax)
                throw new ArgumentException("Ошибка ввода: Температура кокса, пришедшего к фурмам", "temp_koks");
            else if (_temp_koks != value)
                _temp_koks = value;
        }
    }
    #endregion

    #region ---Теплота неполного горения С кокса, кДж/кг
    protected double _teplota_nepoln_koks;
    protected double _teplota_nepoln_koksMin = 0d;
    protected double _teplota_nepoln_koksMax = 15000d;
    /// <summary>
    /// Теплота неполного горения С кокса, кДж/кг
    /// </summary>
    public double teplota_nepoln_koks
    {
        get { return _teplota_nepoln_koks; }
        set
        {
            if (value < _teplota_nepoln_koksMin || value > _teplota_nepoln_koksMax)
                throw new ArgumentException("Ошибка ввода: Теплота неполного горения С кокса", "teplota_nepoln_koks");
            else if (_teplota_nepoln_koks != value)
                _teplota_nepoln_koks = value;
        }
    }
    #endregion

    #region ---Содержание фракции кокса более 80 мм, %
    protected double _koks_80;
    protected double _koks_80Min = 0d;
    protected double _koks_80Max = 100d;
    /// <summary>
    /// Содержание фракции кокса более 80 мм, %
    /// </summary>
    public double koks_80
    {
        get { return _koks_80; }
        set
        {
            if (value < _koks_80Min || value > _koks_80Max)
                throw new ArgumentException("Ошибка ввода: Содержание фракции кокса более 80 мм", "koks_80");
            else if (_koks_80 != value)
                _koks_80 = value;
        }
    }
    #endregion

    #region ---Содержание фракции кокса 60-80 мм, %
    protected double _koks_60;
    protected double _koks_60Min = 0d;
    protected double _koks_60Max = 100d;
    /// <summary>
    /// Содержание фракции кокса 60-80 мм, %
    /// </summary>
    public double koks_60
    {
        get { return _koks_60; }
        set
        {
            if (value < _koks_60Min || value > _koks_60Max)
                throw new ArgumentException("Ошибка ввода: Содержание фракции кокса 60-80 мм", "koks_60");
            else if (_koks_60 != value)
                _koks_60 = value;
        }
    }
    #endregion

    #region ---Содержание фракции кокса 40-60 мм, %
    protected double _koks_40;
    protected double _koks_40Min = 0d;
    protected double _koks_40Max = 100d;
    /// <summary>
    /// Содержание фракции кокса 40-60 мм, %
    /// </summary>
    public double koks_40
    {
        get { return _koks_40; }
        set
        {
            if (value < _koks_40Min || value > _koks_40Max)
                throw new ArgumentException("Ошибка ввода: Содержание фракции кокса 40-60 мм, %", "koks_40");
            else if (_koks_40 != value)
                _koks_40 = value;
        }
    }
    #endregion

    #region ---Содержание фракции кокса 25-40 мм, %
    protected double _koks_25;
    protected double _koks_25Min = 0d;
    protected double _koks_25Max = 100d;
    /// <summary>
    /// Содержание фракции кокса 25-40 мм, %
    /// </summary>
    public double koks_25
    {
        get { return _koks_25; }
        set
        {
            if (value < _koks_25Min || value > _koks_25Max)
                throw new ArgumentException("Ошибка ввода: Содержание фракции кокса 25-40 мм, %", "koks_25");
            else if (_koks_25 != value)
                _koks_25 = value;
        }
    }
    #endregion

    #region ---Содержание фракции кокса менее 25 мм, %
    protected double _koks_0;
    protected double _koks_0Min = 0d;
    protected double _koks_0Max = 100d;
    /// <summary>
    /// Содержание фракции кокса менее 25 мм %
    /// </summary>
    public double koks_0
    {
        get { return _koks_0; }
        set
        {
            if (value < _koks_0Min || value > _koks_0Max)
                throw new ArgumentException("Ошибка ввода: Содержание фракции кокса менее 25 мм, %", "koks_0");
            else if (_koks_0 != value)
                _koks_0 = value;
        }
    }
    #endregion

    #region ---Горячая прочность кокса (CSR), %
    protected double _koks_CSR;
    protected double _koks_CSRMin = 0d;
    protected double _koks_CSRMax = 100d;
    /// <summary>
    /// Горячая прочность кокса (CSR), %
    /// </summary>
    public double koks_CSR
    {
        get { return _koks_CSR; }
        set
        {
            if (value < _koks_CSRMin || value > _koks_CSRMax)
                throw new ArgumentException("Ошибка ввода: Горячая прочность кокса (CSR), %", "koks_CSR");
            else if (_koks_CSR != value)
                _koks_CSR = value;
        }
    }
    #endregion

    #region ---Реакционная способность кокса (CRI), %
    protected double _koks_CRI;
    protected double _koks_CRIMin = 0d;
    protected double _koks_CRIMax = 100d;
    /// <summary>
    /// Реакционная способность кокса (CRI), %
    /// </summary>
    public double koks_CRI
    {
        get { return _koks_CRI; }
        set
        {
            if (value < _koks_CRIMin || value > _koks_CRIMax)
                throw new ArgumentException("Ошибка ввода: Реакционная способность кокса (CRI), %", "koks_CRI");
            else if (_koks_CRI != value)
                _koks_CRI = value;
        }
    }
    #endregion

    #endregion --- Характеристики кокса

    #region --- Параметры известняка

    #region ---Удельный расход известняка, т/т чугуна
    protected double _udeln_izvest = 0;
    protected double _udeln_izvestMin = 0d;
    protected double _udeln_izvestMax = 10d;
    /// <summary>
    /// Удельный расход известняка, т/т чугуна
    /// </summary>
    public double udeln_izvest
    {
        get { return _udeln_izvest; }
        set
        {
            if (value < _udeln_izvestMin || value > _udeln_izvestMax)
                throw new ArgumentException("Ошибка ввода: Удельный расход известняка", "udeln_izvest");
            else if (_udeln_izvest != value)
                _udeln_izvest = value;
        }
    }
    #endregion

    #region ---Потеря массы при прокаливании, %
    protected double _poteri_prokalivanie;
    protected double _poteri_prokalivanieMin = 0d;
    protected double _poteri_prokalivanieMax = 100d;
    /// <summary>
    /// Потеря массы при прокаливании известняка, %
    /// </summary>
    public double poteri_prokalivanie
    {
        get { return _poteri_prokalivanie; }
        set
        {
            if (value < _poteri_prokalivanieMin || value > _poteri_prokalivanieMax)
                throw new ArgumentException("Ошибка ввода: Потеря массы при прокаливании", "poteri_prokalivanie");
            else if (_poteri_prokalivanie != value)
                _poteri_prokalivanie = value;
        }
    }
    #endregion

    #endregion --- Параметры известняка

    #region --- Дутьевые параметры

    #region ---Минутный расход дутья, м3/мин
    protected double _rashod_dut;
    protected double _rashod_dutMin = 0d;
    protected double _rashod_dutMax = 10000d;
    /// <summary>
    /// Минутный расход дутья, м3/мин
    /// </summary>
    public double rashod_dut
    {
        get { return _rashod_dut; }
        set
        {
            if (value < _rashod_dutMin || value > _rashod_dutMax)
                throw new ArgumentException("Ошибка ввода: Минутный расход дутья", "rashod_dut");
            else if (_rashod_dut != value)
                _rashod_dut = value;
        }
    }
    #endregion

    #region ---Температура горячего дутья, °С
    protected double _temp_dut;
    protected double _temp_dutMin = 0d;
    protected double _temp_dutMax = 2000d;
    /// <summary>
    /// Температура горячего дутья, °С
    /// </summary>
    public double temp_dut
    {
        get { return _temp_dut; }
        set
        {
            if (value < _temp_dutMin || value > _temp_dutMax)
                throw new ArgumentException("Ошибка ввода: Температура горячего дутья", "temp_dut");
            else if (_temp_dut != value)
                _temp_dut = value;
        }
    }
    #endregion

    #region ---Влажность дутья, г/м3
    protected double _vlazhn_dut;
    protected double _vlazhn_dutMin = 0d;
    protected double _vlazhn_dutMax = 50d;
    /// <summary>
    /// Влажность дутья, г/м3
    /// </summary>
    public double vlazhn_dut
    {
        get { return _vlazhn_dut; }
        set
        {
            if (value < _vlazhn_dutMin || value > _vlazhn_dutMax)
                throw new ArgumentException("Ошибка ввода: Влажность дутья", "vlazhn_dut");
            else if (_vlazhn_dut != value)
                _vlazhn_dut = value;
        }
    }
    #endregion

    #region ---Содержание кислорода в дутье, %
    protected double _kislorod_dut;
    protected double _kislorod_dutMin = 0d;
    protected double _kislorod_dutMax = 100d;
    /// <summary>
    /// Содержание кислорода в дутье, %
    /// </summary>
    public double kislorod_dut
    {
        get { return _kislorod_dut; }
        set
        {
            if (value < _kislorod_dutMin || value > _kislorod_dutMax)
                throw new ArgumentException("Ошибка ввода: Содержание кислорода в дутье", "kislorod_dut");
            else if (_kislorod_dut != value)
                _kislorod_dut = value;
        }
    }
    #endregion

    #region ---Удельный расход природного газа, м3/т чугуна
    protected double _udeln_prir_gaz;
    protected double _udeln_prir_gazMin = 0d;
    protected double _udeln_prir_gazMax = 500d;
    /// <summary>
    /// Удельный расход природного газа, м3/т чугуна
    /// </summary>
    public double udeln_prir_gaz
    {
        get { return _udeln_prir_gaz; }
        set
        {
            if (value < _udeln_prir_gazMin || value > _udeln_prir_gazMax)
                throw new ArgumentException("Ошибка ввода: Удельный расход  природного газа", "udeln_prir_gaz");
            else if (_udeln_prir_gaz != value)
                _udeln_prir_gaz = value;
        }
    }
    #endregion

    #region ---Содержание С в природном газе (состоит из одного СН4), м3/м3
    protected double _C_prir_gaz;
    protected double _C_prir_gazMin = 0d;
    protected double _C_prir_gazMax = 50d;
    /// <summary>
    /// Содержание С в природном газе, м3/м3
    /// </summary>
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
    /// <summary>
    /// Содержание H2 в природном газе, м3/м3
    /// </summary>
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

    #region ---Кинетическая энергия дутья, кг/м с
    protected double _kinet_dut;
    protected double _kinet_dutMin = 0d;
    protected double _kinet_dutMax = 600000d;
    /// <summary>
    /// Кинетическая энергия дутья, кг/м с
    /// </summary>
    public double kinet_dut
    {
        get { return _kinet_dut; }
        set
        {
            if (value < _kinet_dutMin || value > _kinet_dutMax)
                throw new ArgumentException("Ошибка ввода: Кинетическая энергия дутья)", "kinet_dut");
            else if (_kinet_dut != value)
                _kinet_dut = value;
        }
    }
    #endregion

    #region ---Теоретическая температуре горения, °С
    protected double _temp_teor;
    protected double _temp_teorMin = 0d;
    protected double _temp_teorMax = 3000d;
    /// <summary>
    /// Теоретическая температуре горения, °С
    /// </summary>
    public double temp_teor
    {
        get
        {
            if (_temp_teor > 0)
            {
                return _temp_teor;
            }

            return GET_temp_teor;
        }

        set
        {
            if (value < _temp_teorMin || value > _temp_teorMax)
                throw new ArgumentException("Ошибка ввода: Теоретическая температуре горения, °С)", "temp_teor");
            else if (_temp_teor != value)
                _temp_teor = value;
        }
    }
    #endregion

    #endregion --- Дутьевые параметры

    #region --- Доменный шлак

    #region ---Удельный выход шлака, кг/т чугуна
    protected double _udeln_vyhod_shlak;
    protected double _udeln_vyhod_shlakMin = 0d;
    protected double _udeln_vyhod_shlakMax = 2000d;
    /// <summary>
    /// Удельный выход шлака, кг/т чугуна
    /// </summary>
    public double udeln_vyhod_shlak
    {
        get { return _udeln_vyhod_shlak; }
        set
        {
            if (value < _udeln_vyhod_shlakMin || value > _udeln_vyhod_shlakMax)
                throw new ArgumentException("Ошибка ввода: Удельный выход шлака", "udeln_vyhod_shlak");
            else if (_udeln_vyhod_shlak != value)
                _udeln_vyhod_shlak = value;
        }
    }
    #endregion

    #region ---Содержание серы в шлаке (S), %
    protected double _S_shlak;
    protected double _S_shlakMin = 0d;
    protected double _S_shlakMax = 100d;
    /// <summary>
    /// Содержание серы в шлаке (S), %
    /// </summary>
    public double S_shlak
    {
        get { return _S_shlak; }
        set
        {
            if (value < _S_shlakMin || value > _S_shlakMax)
                throw new ArgumentException("Ошибка ввода: Содержание серы в шлаке(S)", "S_shlak");
            else if (_S_shlak != value)
                _S_shlak = value;
        }
    }
    #endregion

    #region ---Плотность шлака, кг/м3
    protected double _plotn_shlak;
    protected double _plotn_shlakMin = 0d;
    protected double _plotn_shlakMax = 5000d;
    /// <summary>
    /// Плотность шлака, кг/м3
    /// </summary>
    public double plotn_shlak
    {
        get { return _plotn_shlak; }
        set
        {
            if (value < _plotn_shlakMin || value > _plotn_shlakMax)
                throw new ArgumentException("Ошибка ввода: Плотность шлака", "plotn_shlak");
            else if (_plotn_shlak != value)
                _plotn_shlak = value;
        }
    }
    #endregion

    #endregion --- Доменный шлак

    #region --- Колошниковый газ

    #region ---Температура колошникового газа, °С
    protected double _temp_koloshnik_gaz;
    protected double _temp_koloshnik_gazMin = 0d;
    protected double _temp_koloshnik_gazMax = 1000d;
    /// <summary>
    /// Температура колошникового газа, °С
    /// </summary>
    public double temp_koloshnik_gaz
    {
        get { return _temp_koloshnik_gaz; }
        set
        {
            if (value < _temp_koloshnik_gazMin || value > _temp_koloshnik_gazMax)
                throw new ArgumentException("Ошибка ввода: Температура колошникового газа", "temp_koloshnik_gaz");
            else if (_temp_koloshnik_gaz != value)
                _temp_koloshnik_gaz = value;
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
    #endregion

    #endregion --- Колошниковый газ

    #endregion

    #region --Расчетные формулы рабочие
    #region ---Содержание элементов в чугуе: [Fe], %
    /// <summary>
    /// Содержание элементов в чугуе: [Fe], %
    /// </summary>  
    [Description("Содержание элементов в чугуе: [Fe], %")]
    [DisplayName("Содержание элементов в чугуе: [Fe], %")]
    public double Get_Fe_chugun
    {
        get
        {
            double _Get_Fe_chugun = 0d;
            _Get_Fe_chugun = 100d - _Si_chugun - _Mn_chugun - _S_chugun - _P_chugun - _Ti_chugun - _Cr_chugun - _C_chugun;
            return _Get_Fe_chugun;
        }
    }
    #endregion
    #region ---Степень использования CO в колошниковом газе
    /// <summary>
    /// Степень использования CO в колошниковом газе
    /// </summary>
    [Description("Степень использования CO в колошниковом газе")]
    [DisplayName("Степень использования CO в колошниковом газе")]
    public double Get_CO_KolGaz
    {
        get
        {
            double _Get_CO_KolGaz = 0d;
            _Get_CO_KolGaz = CO2KolGaz / (CO2KolGaz + COKolGaz);
            return _Get_CO_KolGaz;
        }
    }
    #endregion --- Степень использования CO в колошниковом газе
    #region ---Степень использования H2 в колошниковом газе
    /// <summary>
    /// Степень использования H2 в колошниковом газе
    /// </summary>
    [Description("Степень использования H2 в колошниковом газе")]
    [DisplayName("Степень использования H2 в колошниковом газе")]
    public double Get_H2_KolGaz
    {
        get
        {
            double _Get_H2_KolGaz = 0d;
            _Get_H2_KolGaz = 0.88 * Get_CO_KolGaz + 0.1;
            return _Get_H2_KolGaz;
        }
    }
    #endregion --- Степень использования H2 в колошниковом газе
    #region ---Степень прямого восстановления
    /// <summary>
    /// Степень прямого восстановления
    /// </summary>  
    public double Get_Rd
    {
        get
        {
            double _Get_Rd = 0d;
            _Get_Rd = 0.54 - 0.00214 * udeln_prir_gaz;
            return _Get_Rd;
        }
    }
    #endregion
    #region ---Количество нелетучих элементов в коксе, %
    /// <summary>
    /// Количество нелетучих элементов в коксе, %
    /// </summary>  
    public double Get_C_nel
    {
        get
        {
            double _Get_C_nel = 0d;
            _Get_C_nel = 100d - (ZolaKoksPr + SKoksPr + LetKoksPr);
            return _Get_C_nel;
        }
    }
    #endregion
    #region ---Среднее значение поперечного сечения нижней зоны печи, м2
    /// <summary>
    /// Среднее значение поперечного сечения нижней зоны печи, м2
    /// </summary>  
    public double GET_s_sech_niz
    {
        get
        {
            double _s_sech_niz = 0d;
            _s_sech_niz = Math.PI * Math.Pow(GET_diam_niz, 2d) / 4;
            return _s_sech_niz;
        }
    }
    #endregion
    #region ---Удельный расход агломерата, т/т чугуна
    /// <summary>
    /// Удельный расход агломерата, т/т чугуна
    /// </summary>
    public double GET_udeln_aglo
    {
        get
        {
            double _udeln_aglo = 0d;
            // поскольку удельный расход ЖРМ задан в кг/т чуг, то переводим в т/т чуг.
            _udeln_aglo = (0.001 * udeln_zhelezorud) - GET_udeln_okat - GET_udeln_izvest;
            return _udeln_aglo;
        }
    }
    #endregion
    #region ---Удельный расход окатышей, т/т чугуна
    /// <summary>
    /// Удельный расход окатышей, т/т чугуна
    /// </summary>
    public double GET_udeln_okat
    {
        get
        {
            double _udeln_okat = 0d;
            // поскольку удельный расход ЖРМ задан в кг/т чуг, то переводим в т/т чуг.
            _udeln_okat = (0.001 * udeln_zhelezorud) * dolya_okat;
            return _udeln_okat;
        }
    }
    #endregion
    #region ---Удельный расход известняка, т/т чугуна
    /// <summary>
    /// Удельный расход известняка, т/т чугуна
    /// </summary>
    public double GET_udeln_izvest
    {
        get
        {
            double _udeln_izvest = 0d;
            _udeln_izvest = udeln_izvest;
            return _udeln_izvest;
        }
    }
    #endregion
    #region ---Количество углерода (С), пришедшего в печь с коксом, кг/т
    /// <summary>
    /// Количество углерода (С), пришедшего в печь с коксом, кг/т
    /// </summary>
    public double GET_C_input
    {
        get
        {
            double _C_input = 0d;
            _C_input = 0.01 * udeln_koks * Get_C_nel;
            return _C_input;
        }
    }
    #endregion
    #region ---Расход С на прямое восстановление оксидов Fe, Mn,Si, а также на десульфурацию, кг/т
    /// <summary>
    /// Расход С на прямое восстановление оксидов Fe, Mn,Si, а также на десульфурацию, кг/т
    /// </summary>
    public double GET_C_out_vosstan
    {
        get
        {
            double _C_out_vosstan = 0d;
            _C_out_vosstan = Get_Fe_chugun * 10d * Get_Rd * 12d / 56d + 10d * Mn_chugun * 12d / 55d + 10d * P_chugun * 60d / 62d + 10d * Si_chugun * 24d / 28d + 10d * S_shlak * 12d / 32d;
            return _C_out_vosstan;
        }
    }
    #endregion
    #region ---Растворяется углерода в чугуне, кг/т чугуна
    /// <summary>
    /// Растворяется углерода в чугуне, кг/т чугуна
    /// </summary>
    public double GET_C_out_chugun
    {
        get
        {
            double _C_out_chugun = 0d;
            _C_out_chugun = 10d * C_chugun;
            return _C_out_chugun;
        }
    }
    #endregion
    #region ---Расход С кокса на образование метана, кг/т чугуна
    /// <summary>
    /// Расход С кокса на образование метана, кг/т чугуна
    /// </summary>
    public double GET_C_out_metan
    {
        get
        {
            double _C_out_metan = 0d;
            _C_out_metan = 0.008 * GET_C_input;
            return _C_out_metan;
        }
    }
    #endregion
    #region ---Количество С кокса, сгорающего у фурм, кг/т чугуна
    /// <summary>
    /// Количество С кокса, сгорающего у фурм, кг/т чугуна
    /// </summary>
    public double GET_C_out_furm
    {
        get
        {
            double _C_out_furm = 0d;
            _C_out_furm = GET_C_input - (GET_C_out_vosstan + GET_C_out_chugun + GET_C_out_metan);
            return _C_out_furm;
        }
    }
    #endregion
    #region ---Расход сухого дутья на 1 кг С кокса, м3/кг Сф
    /// <summary>
    /// Расход сухого дутья на 1 кг С кокса, м3/кг Сф
    /// </summary>
    public double GET_rashod_dut_koks
    {
        get
        {
            double _rashod_dut_koks = 0d;
            _rashod_dut_koks = 0.9333 / (0.01 * kislorod_dut + 0.00063 * vlazhn_dut);
            return _rashod_dut_koks;
        }
    }
    #endregion
    #region ---Расход сухого дутья для конверсии 1 м3 прир. газа., м3/м3
    /// <summary>
    /// Расход сухого дутья для конверсии 1 м3 прир. газа., м3/м3
    /// </summary>
    public double GET_rashod_dut_prir_gaz
    {
        get
        {
            double _rashod_dut_prir_gaz = 0d;
            _rashod_dut_prir_gaz = 0.5 / (0.01 * kislorod_dut + 0.00063 * vlazhn_dut);
            return _rashod_dut_prir_gaz;
        }
    }
    #endregion
    #region ---Суммарный расход сухого дутья, м3/кг Сф
    /// <summary>
    /// Суммарный расход сухого дутья, м3/кг Сф
    /// </summary>
    public double GET_rashod_dut_sum
    {
        get
        {
            double _rashod_dut_sum = 0d;
            _rashod_dut_sum = GET_rashod_dut_koks + udeln_prir_gaz / GET_C_out_furm * GET_rashod_dut_prir_gaz;
            return _rashod_dut_sum;
        }
    }
    #endregion
    #region ---Расчетный удельный расход дутья, м3/т чугуна
    /// <summary>
    /// Расчетный удельный расход дутья, м3/т чугуна
    /// </summary>
    public double GET_rashod_dut_udeln
    {
        get
        {
            double _rashod_dut_udeln = 0d;
            _rashod_dut_udeln = GET_C_out_furm * GET_rashod_dut_sum;
            return _rashod_dut_udeln;
        }
    }
    #endregion
    #region ---Выход фурменного газа на 1 кг С кокса, сгорающего у фурм, м3/кг Сф
    /// <summary>
    /// Выход фурменного газа на 1 кг С кокса, сгорающего у фурм, м3/кг Сф
    /// </summary>
    public double GET_furmgaz_koks
    {
        get
        {
            double _furmgaz_koks = 0d;
            _furmgaz_koks = 1.8667 + GET_rashod_dut_koks * (1d - 0.01 * kislorod_dut + 0.00124 * vlazhn_dut);
            return _furmgaz_koks;
        }
    }
    #endregion
    #region ---Выход фурменного газа при конверсии 1 м3 природного газа, м3/м3
    /// <summary>
    /// Выход фурменного газа при конверсии 1 м3 природного газа, м3/м3
    /// </summary>
    public double GET_furmgaz_prir_gaz
    {
        get
        {
            double _furmgaz_prir_gaz = 0d;
            _furmgaz_prir_gaz = 3d + GET_rashod_dut_prir_gaz * (1d - 0.01 * kislorod_dut + 0.00124 * vlazhn_dut);
            return _furmgaz_prir_gaz;
        }
    }
    #endregion
    #region ---Суммарный выход фурменного газа, м3/кг Сф
    /// <summary>
    /// Суммарный выход фурменного газа, м3/кг Сф
    /// </summary>
    public double GET_furmgaz_sum
    {
        get
        {
            double _furmgaz_sum = 0d;
            _furmgaz_sum = GET_furmgaz_koks + udeln_prir_gaz / GET_C_out_furm * GET_furmgaz_prir_gaz;
            return _furmgaz_sum;
        }
    }
    #endregion
    #region ---Удельный выход фурменного (горнового) газа, м3/т чугуна
    /// <summary>
    /// Удельный выход фурменного (горнового) газа, м3/т чугуна
    /// </summary>
    public double GET_furmgaz_udeln
    {
        get
        {
            double _furmgaz_udeln = 0d;
            _furmgaz_udeln = GET_C_out_furm * GET_furmgaz_sum;
            return _furmgaz_udeln;
        }
    }
    #endregion
    #region ---Состав фурменного (горнового) газа CO, м3/кг Сф
    /// <summary>
    /// Состав фурменного (горнового) газа CO, м3/кг Сф
    /// </summary>
    public double GET_furmgaz_CO_V
    {
        get
        {
            double _furmgaz_CO_V = 0d;
            _furmgaz_CO_V = 1.8667 + udeln_prir_gaz / GET_C_out_furm * C_prir_gaz;
            return _furmgaz_CO_V;
        }
    }
    #endregion
    #region ---Состав фурменного (горнового) газа H2, м3/кг Сф
    /// <summary>
    /// Состав фурменного (горнового) газа H2, м3/кг Сф
    /// </summary>
    public double GET_furmgaz_H2_V
    {
        get
        {
            double _furmgaz_H2_V = 0d;
            _furmgaz_H2_V = (0.9333 + 0.5 * udeln_prir_gaz / GET_C_out_furm) / (0.01 * kislorod_dut + 0.00124 * vlazhn_dut) * 0.00124 * vlazhn_dut + udeln_prir_gaz / GET_C_out_furm * H2_prir_gaz;
            return _furmgaz_H2_V;
        }
    }
    #endregion
    #region ---Состав фурменного (горнового) газа N2, м3/кг Сф
    /// <summary>
    /// Состав фурменного (горнового) газа N2, м3/кг Сф
    /// </summary>
    public double GET_furmgaz_N2_V
    {
        get
        {
            double _furmgaz_N2_V = 0d;
            _furmgaz_N2_V = (0.9333 + 0.5 * udeln_prir_gaz / GET_C_out_furm) / (0.01 * kislorod_dut + 0.00124 * vlazhn_dut) * (1 - 0.01 * kislorod_dut);
            return _furmgaz_N2_V;
        }
    }
    #endregion
    #region ---Содержание отдельных составляющих в горновом газе CO, м3/м3
    /// <summary>
    /// Содержание отдельных составляющих в горновом газе CO, м3/м3
    /// </summary>
    public double GET_furmgaz_CO
    {
        get
        {
            double _furmgaz_CO = 0d;
            _furmgaz_CO = GET_furmgaz_CO_V / (GET_furmgaz_CO_V + GET_furmgaz_H2_V + GET_furmgaz_N2_V);
            return _furmgaz_CO;
        }
    }
    #endregion
    #region ---Содержание отдельных составляющих в горновом газе H2, м3/м3
    /// <summary>
    /// Содержание отдельных составляющих в горновом газе H2, м3/м3
    /// </summary>
    public double GET_furmgaz_H2
    {
        get
        {
            double _furmgaz_H2 = 0d;
            _furmgaz_H2 = GET_furmgaz_H2_V / (GET_furmgaz_CO_V + GET_furmgaz_H2_V + GET_furmgaz_N2_V);
            return _furmgaz_H2;
        }
    }
    #endregion
    #region ---Содержание отдельных составляющих в горновом газе N2, м3/м3
    /// <summary>
    /// Содержание отдельных составляющих в горновом газе N2, м3/м3
    /// </summary>
    public double GET_furmgaz_N2
    {
        get
        {
            double _furmgaz_N2 = 0d;
            _furmgaz_N2 = GET_furmgaz_N2_V / (GET_furmgaz_CO_V + GET_furmgaz_H2_V + GET_furmgaz_N2_V);
            return _furmgaz_N2;
        }
    }
    #endregion
    #region ---CO2, образующийся при восстановлении оксидов Fe, Mn, Si, P, а также при десульфурации, м3/т чугуна
    /// <summary>
    /// CO2, образующийся при восстановлении оксидов Fe, Mn, Si, P, а также при десульфурации, м3/т чугуна
    /// </summary>
    public double GET_volume_CO_pvost
    {
        get
        {
            double _volume_CO_pvost = 0d;
            _volume_CO_pvost = 10 * 22.4 * (Get_Fe_chugun * Get_Rd / 56d + Mn_chugun / 55d + 2d * Si_chugun / 28d + S_shlak / 32d);
            return _volume_CO_pvost;
        }
    }
    #endregion
    #region ---Объём Vсо при t=1000, м3/т чугуна
    /// <summary>
    /// Объём Vсо при t=1000, м3/т чугуна
    /// </summary>
    public double GET_volume_CO_1000
    {
        get
        {
            double _volume_CO_1000 = 0d;
            _volume_CO_1000 = GET_furmgaz_CO_V * GET_C_out_furm + GET_volume_CO_pvost;
            return _volume_CO_1000;
        }
    }
    #endregion
    #region ---Объём Н2 при t=1000, м3/т чугуна
    /// <summary>
    /// Объём Н2 при t=1000, м3/т чугуна
    /// </summary>
    public double GET_volume_H2_1000
    {
        get
        {
            double _volume_H2_1000 = 0d;
            _volume_H2_1000 = GET_furmgaz_H2_V * GET_C_out_furm * (1d - Get_H2_KolGaz);
            return _volume_H2_1000;
        }
    }
    #endregion
    #region ---Объём N2 при t=1000, м3/т чугуна
    /// <summary>
    /// Объём N2 при t=1000, м3/т чугуна
    /// </summary>
    public double GET_volume_N2_1000
    {
        get
        {
            double _volume_N2_1000 = 0d;
            _volume_N2_1000 = GET_C_out_furm * GET_furmgaz_N2_V;
            return _volume_N2_1000;
        }
    }
    #endregion
    #region ---Суммарный объём газов на температурной зоне t=1000, м3/т чугуна
    /// <summary>
    /// Суммарный объём газов на температурной зоне t=1000, м3/т чугуна
    /// </summary>
    public double GET_volume_sum_1000
    {
        get
        {
            double _volume_sum_1000 = 0d;
            _volume_sum_1000 = GET_volume_CO_1000 + GET_volume_H2_1000 + GET_volume_N2_1000;
            return _volume_sum_1000;
        }
    }
    #endregion
    #region ---Состав доменного газа (CO) на горизонте t=1000, м3/м3
    /// <summary>
    /// Состав доменного газа (CO) на горизонте t=1000, м3/м3
    /// </summary>
    public double GET_domengaz_CO_1000
    {
        get
        {
            double _domengaz_CO_1000 = 0d;
            _domengaz_CO_1000 = GET_volume_CO_1000 / GET_volume_sum_1000;
            return _domengaz_CO_1000;
        }
    }
    #endregion
    #region ---Состав доменного газа (H2) на горизонте t=1000, м3/м3
    /// <summary>
    /// Состав доменного газа (H2) на горизонте t=1000, м3/м3
    /// </summary>
    public double GET_domengaz_H2_1000
    {
        get
        {
            double _domengaz_H2_1000 = 0d;
            _domengaz_H2_1000 = GET_volume_H2_1000 / GET_volume_sum_1000;
            return _domengaz_H2_1000;
        }
    }
    #endregion
    #region ---Состав доменного газа (N2) на горизонте t=1000, м3/м3
    /// <summary>
    /// Состав доменного газа (N2) на горизонте t=1000, м3/м3
    /// </summary>
    public double GET_domengaz_N2_1000
    {
        get
        {
            double _domengaz_N2_1000 = 0d;
            _domengaz_N2_1000 = GET_volume_N2_1000 / GET_volume_sum_1000;
            return _domengaz_N2_1000;
        }
    }
    #endregion
    #region ---Плотность газа на горизонте 1000 °С при н.у., кг/м3
    /// <summary>
    /// Плотность газа на горизонте 1000 °С при н.у., кг/м3
    /// </summary>
    public double GET_domengaz_plotn_1000
    {
        get
        {
            double _domengaz_plotn_1000 = 0d;
            _domengaz_plotn_1000 = 28d / 22.4 * GET_domengaz_N2_1000 + 28d / 22.4 * GET_domengaz_CO_1000 + 2d / 22.4 * GET_domengaz_H2_1000;
            return _domengaz_plotn_1000;
        }
    }
    #endregion
    #region ---Секундный расход доменного газа на горизонте 1000 °С, м3/с
    /// <summary>
    /// Секундный расход доменного газа на горизонте 1000 °С, м3/с
    /// </summary>
    public double GET_domengaz_rashod_1000
    {
        get
        {
            double _domengaz_rashod_1000 = 0d;
            _domengaz_rashod_1000 = GET_volume_sum_1000 * proizvodit_chugun / (24d * 60d * 60d);
            return _domengaz_rashod_1000;
        }
    }
    #endregion
    #region ---Средний диаметр нижней части доменной печи, м
    /// <summary>
    /// Средний диаметр нижней части доменной печи, м
    /// </summary>
    public double GET_diam_niz
    {
        get
        {
            double _diam_niz = 0d;
            _diam_niz = (diam_gorn + diam_raspar) * 0.5;
            return _diam_niz;
        }
    }
    #endregion
    #region ---Скорость фильтрации газового потока в нижней зоне печи при  н.у., м/с
    /// <summary>
    /// Скорость фильтрации газового потока в нижней зоне печи при  н.у., м/с
    /// </summary>
    public double GET_speed_filtr_niz
    {
        get
        {
            double _speed_filtr_niz = 0d;
            _speed_filtr_niz = 4d * GET_domengaz_rashod_1000 / (Math.PI * Math.Pow(GET_diam_niz, 2));
            return _speed_filtr_niz;
        }
    }
    #endregion
    #region ---Теплоёмкость двуатомных газов при температуре горячего дутья, кДж/(м3*К)
    /// <summary>
    /// Теплоёмкость двуатомных газов при температуре горячего дутья, кДж/(м3*К)
    /// </summary>
    public double GET_teploemk_2atom
    {
        get
        {
            double _teploemk_2atom = 0d;
            _teploemk_2atom = 1.2897 + 0.000121 * temp_dut;
            return _teploemk_2atom;
        }
    }
    #endregion
    #region ---Теплоёмкость паров воды при температуре горячего дутья, кДж/(м3*К)
    /// <summary>
    /// Теплоёмкость паров воды при температуре горячего дутья, кДж/(м3*К)
    /// </summary>
    public double GET_teploemk_voda
    {
        get
        {
            double _teploemk_voda = 0d;
            _teploemk_voda = 1.456 + 0.000282 * temp_dut;
            return _teploemk_voda;
        }
    }
    #endregion
    #region ---Теплосодержание горячего дутья за вычетом теплоты разложения влаги дутья, кДж/м3
    /// <summary>
    /// Теплосодержание горячего дутья за вычетом теплоты разложения влаги дутья, кДж/м3
    /// </summary>
    public double GET_teplosod_dut
    {
        get
        {
            double _teplosod_dut = 0d;
            _teplosod_dut = GET_teploemk_2atom * temp_dut - 0.00124 * vlazhn_dut * (10800d - GET_teploemk_voda * temp_dut);
            return _teplosod_dut;
        }
    }
    #endregion
    #region ---Теплосодержание углеродо кокса, пришедшего к фурмам, кДж/кг
    /// <summary>
    /// Теплосодержание углеродо кокса, пришедшего к фурмам, кДж/кг
    /// </summary>
    public double GET_teplosod_koks
    {
        get
        {
            double _teplosod_koks = 0d;
            _teplosod_koks = teploemk_koks * temp_koks;
            return _teplosod_koks;
        }
    }
    #endregion
    #region ---Расход природного газа в расчёте на 1кг кокса, сгорающего у фурм, м3/кг Сф
    /// <summary>
    /// Расход природного газа в расчёте на 1кг кокса, сгорающего у фурм, м3/кг Сф
    /// </summary>
    public double GET_rashod_prir_gaz
    {
        get
        {
            double _rashod_prir_gaz = 0d;
            _rashod_prir_gaz = udeln_prir_gaz / GET_C_out_furm;
            return _rashod_prir_gaz;
        }
    }
    #endregion

    #region ---Теплосодержание горновых газов при теоретической температуре горения, кДж/м3!!!! Проверить_сложно
    /// <summary>
    /// Теплосодержание горновых газов при теоретической температуре горения, кДж/м3!!!! Проверить_сложно
    /// </summary>
    public double GET_teplosod_furmgaz
    {
        get
        {
            double _teplosod_furmgaz = 0d;
            _teplosod_furmgaz = (teplota_nepoln_koks + GET_rashod_dut_koks * GET_teplosod_dut + GET_teplosod_koks + GET_rashod_prir_gaz *
                    (teplota_nepoln_prir_gaz + GET_rashod_dut_prir_gaz * GET_teplosod_dut)) / (GET_furmgaz_koks + GET_rashod_prir_gaz * GET_furmgaz_prir_gaz);
            return _teplosod_furmgaz;
        }
    }
    #endregion

    #region -- Закомментировал Лавров В.В. 14.03.2016 г. Причина: показатель "Теоретическая температуре горения, °С" рассчитывается на сервере в БД Report

    #region ---Теоретическая температуре горения, °С
    /// <summary>
    /// Теоретическая температуре горения, °С
    /// </summary>
    public double GET_temp_teor
    {
        get
        {
            double _temp_teor = 0d;
            _temp_teor = 165.0 + 0.6113 * GET_teplosod_furmgaz;
            return _temp_teor;
        }
    }
    #endregion

    #endregion

    #region ---Средняя температура газов в нижней зоне печи, °С
    /// <summary>
    /// Средняя температура газов в нижней зоне печи, °С
    /// </summary>
    public double GET_temp_sredn_niz
    {
        get
        {
            double _temp_sredn_niz = 0d;
            _temp_sredn_niz = (temp_teor + 1000d) * 0.5;
            return _temp_sredn_niz;
        }
    }
    #endregion
    #region ---Расчетное значение минутного расхода дутья, м3/мин
    /// <summary>
    /// Расчетное значение минутного расхода дутья, м3/мин
    /// </summary>
    public double GET_rashod_dut_minut
    {
        get
        {
            double _rashod_dut_minut = 0d;
            _rashod_dut_minut = GET_rashod_dut_udeln * proizvodit_chugun / 1440d;
            return _rashod_dut_minut;
        }
    }
    #endregion
    #region ---Скорость истечения дутья из фурмы, м/с
    /// <summary>
    /// Скорость истечения дутья из фурмы, м/с
    /// </summary>
    public double GET_speed_dut_furm
    {
        get
        {
            double _speed_dut_furm = 0d;
            _speed_dut_furm = ((GET_rashod_dut_minut + (udeln_prir_gaz * proizvodit_chugun / 1440.0)) * (temp_dut + 273) * 77.73) / (kolvo_furm * Math.Pow(diam_furm, 2) * (1 + davlen_izb_dut));
            return _speed_dut_furm;
        }
    }
    #endregion
    #region ---Кинетическая энергия дутья, кг/м с
    /// <summary>
    /// Кинетическая энергия дутья, кг/м с
    /// </summary>
    public double GET_kinet_dut
    {
        get
        {
            double _GET_kinet_dut = 0d;
            _GET_kinet_dut = ((GET_rashod_dut_minut * 1.293 + 0.717 * udeln_prir_gaz * proizvodit_chugun / 1440.0) * Math.Pow(GET_speed_dut_furm, 2)) / (1177.0 * kolvo_furm);
            return _GET_kinet_dut;
        }
    }
    #endregion

    /// <summary>
    /// Протяженность окислительной зоны фурменного очага (по 2% О2), м
    /// </summary>
    public double GET_ZonaO2_poO2
    {
        get
        {
            return (0.6386 + 0.0001 * GET_kinet_dut - 0.000000002 * Math.Pow(GET_kinet_dut, 2));
        }
    }

    /// <summary>
    /// Протяженность циркуляционной зоны фурменного очага (по 2% CО2), м
    /// </summary>
    public double GET_ZonaO2_poCO2
    {
        get
        {
            return GET_ZonaO2_poO2 + (0.0187 * koks_CRI - 0.3531);
        }
    }

    #region ---Кинематическая вязкость дутья, м2/с
    /// <summary>
    /// Кинематическая вязкость дутья, м2/с
    /// </summary>
    public double GET_vyazkost_dut
    {
        get
        {
            double _vyazkost_dut = 0d;
            _vyazkost_dut = -9.1 * Math.Pow(10, -5) + temp_dut * 2.65 * Math.Pow(10, -7);
            return _vyazkost_dut;
        }
    }
    #endregion
    #region ---Величина критерия Рейнольдса
    /// <summary>
    /// Величина критерия Рейнольдса
    /// </summary>
    public double GET_reinolds
    {
        get
        {
            double _reinolds = 0d;
            _reinolds = 0.001 * GET_speed_dut_furm * diam_furm / GET_vyazkost_dut;
            return _reinolds;
        }
    }
    #endregion
    #region ---Величина коэффициента трения
    /// <summary>
    /// Величина коэффициента трения
    /// </summary>
    public double GET_tren_koef
    {
        get
        {
            double _tren_koef = 0d;
            _tren_koef = 0.0032 + (0.221 / Math.Pow(GET_reinolds, 0.237));
            return _tren_koef;
        }
    }
    #endregion

    #region ---Величина коэффициента трения с учетом потерь на тракте
    /// <summary>
    /// Величина коэффициента трения с учетом потерь на тракте
    /// </summary>
    public double GET_tren_sum
    {
        get
        {
            double _tren_sum = 0d;
            _tren_sum = GET_tren_koef * (100d + poteri_dut) / 100d;
            return _tren_sum;
        }
    }
    #endregion

    #region ---Потери напора дутья на воздушных фурмах, атм
    /// <summary>
    /// Потери напора дутья на воздушных фурмах, атм
    /// </summary>
    public double GET_poteri_furm
    {
        get
        {
            double _poteri_furm = 0d;
            _poteri_furm = (kolvo_furm * (GET_tren_sum * dlina_furm * 0.001 / (0.001 * diam_furm)) * GET_domengaz_plotn_1000 * (Math.Pow(GET_speed_dut_furm, 2) / 2d) * ((temp_dut + 273d) / 273d) * (1d / (1d + davlen_izb_dut))) / 98066.5;
            return _poteri_furm;
        }
    }
    #endregion

    #region ---Нижний перепад давления газов по высоте слоя шихты, атм
    /// <summary>
    /// Нижний перепад давления газов по высоте слоя шихты, атм
    /// </summary>
    public double GET_perepad_niz_itog
    {
        get
        {
            double _perepad_niz_itog = 0d;
            //_perepad_niz_itog = perepad_niz - GET_poteri_furm;
            // 05.12.2015 г. Вставил по просьбе Спирирна Н.А. без учета потерь давления на фурмах.
            _perepad_niz_itog = perepad_niz;

            return _perepad_niz_itog;
        }
    }
    #endregion
    #region ---Доля нижнего перепада давления газов от общего перепада, доли ед.
    /// <summary>
    /// Доля нижнего перепада давления газов от общего перепада, доли ед.
    /// </summary>
    public double GET_perepad_niz_dolya
    {
        get
        {
            double _perepad_niz_dolya = 0d;
            _perepad_niz_dolya = GET_perepad_niz_itog / (GET_perepad_niz_itog + perepad_verh);
            return _perepad_niz_dolya;
        }
    }
    #endregion
    #region ---Избыточное давление газа на горизонте 1000 °С, атм
    /// <summary>
    /// Избыточное давление газа на горизонте 1000 °С, атм
    /// </summary>
    public double GET_davlen_izb_1000
    {
        get
        {
            double _davlen_izb_1000 = 0d;
            // Закомментировал Лавров В.В. Дата 06.12.2015 г. Надо сделать без учета потерь на фурмах
            //_davlen_izb_1000 = davlen_izb_dut - GET_poteri_furm - GET_perepad_niz_itog;

            _davlen_izb_1000 = davlen_izb_dut - GET_perepad_niz_itog;
            return _davlen_izb_1000;
        }
    }
    #endregion
    #region ---Среднее значение абсолютного давления газа в нижней зоне печи, атм
    /// <summary>
    /// Среднее значение абсолютного давления газа в нижней зоне печи, атм
    /// </summary>
    public double GET_davlen_niz
    {
        get
        {
            double _davlen_niz = 0d;

            //_davlen_niz = ((davlen_izb_dut - GET_poteri_furm + 1d) + (GET_davlen_izb_1000 + 1d)) / 2d;

            // 05.12.2015 г. Вставил по просьбе Спирирна Н.А.: без учета потерь давления на фурмах.
            _davlen_niz = ((davlen_izb_dut + 1d) + (GET_davlen_izb_1000 + 1d)) / 2d;
            return _davlen_niz;
        }
    }
    #endregion
    #region ---Высота слоя шихты в нижней зоне печи, м
    /// <summary>
    /// Высота слоя шихты в нижней зоне печи, м
    /// </summary>
    public double GET_height_shihta_niz
    {
        get
        {
            double _height_shihta_niz = 0d;
            _height_shihta_niz = height_zaplechik + height_raspar + 0.5;
            return _height_shihta_niz;
        }
    }
    #endregion
    #region ---Эквивалентный диаметр кусков кокса, мм
    /// <summary>
    /// Эквивалентный диаметр кусков кокса, мм
    /// </summary>
    public double GET_diam_koks
    {
        get
        {
            double _diam_koks = 0d;
            _diam_koks = 100d / (koks_80 / 80d + koks_60 / 70d + koks_40 / 50d + koks_25 / 32.5 + koks_0 / 12.5);
            return _diam_koks;
        }
    }
    #endregion
    #region ---Порозность слоя кокса, м3/м3
    /// <summary>
    /// Порозность слоя кокса, м3/м3
    /// </summary>
    public double GET_porozn_koks
    {
        get
        {
            double _porozn_koks = 0d;
            _porozn_koks = 0.3 * Math.Pow(0.1 * GET_diam_koks, 0.252);
            return _porozn_koks;
        }
    }
    #endregion
    #region ---Удельный объём образующегося шлака, м3/т чугуна
    /// <summary>
    /// Удельный объём образующегося шлака, м3/т чугуна
    /// </summary>
    public double GET_volume_udeln_shlak
    {
        get
        {
            double _volume_udeln_shlak = 0d;
            _volume_udeln_shlak = udeln_vyhod_shlak / plotn_shlak;
            return _volume_udeln_shlak;
        }
    }
    #endregion
    #region ---Удельный объём кокса на получение 1 т чугуна, м3/т чугуна
    /// <summary>
    /// Удельный объём кокса на получение 1 т чугуна, м3/т чугуна
    /// </summary>
    public double GET_volume_udeln_koks
    {
        get
        {
            double _volume_udeln_koks = 0d;
            _volume_udeln_koks = udeln_koks / GET_massa_nasyp_koks;
            return _volume_udeln_koks;
        }
    }
    #endregion
    #region ---Удельный объём межкусковых пространств коксовой насадки, м3/т чугуна
    /// <summary>
    /// Удельный объём межкусковых пространств коксовой насадки, м3/т чугуна
    /// </summary>
    public double GET_volume_udeln_nasadka
    {
        get
        {
            double _volume_udeln_nasadka = 0d;
            _volume_udeln_nasadka = GET_volume_udeln_koks * GET_porozn_koks;
            return _volume_udeln_nasadka;
        }
    }
    #endregion
    #region ---Оставшийся удельный объём межкусковых пространств коксовой насадки, м3/т чугуна
    /// <summary>
    /// Оставшийся удельный объём межкусковых пространств коксовой насадки, м3/т чугуна
    /// </summary>
    public double GET_volume_udeln_ost
    {
        get
        {
            double _volume_udeln_ost = 0d;
            _volume_udeln_ost = GET_volume_udeln_nasadka - GET_volume_udeln_shlak;
            return _volume_udeln_ost;
        }
    }
    #endregion
    #region ---Скоректированная порозность слоя (с учетом нахождения в насадке шлакового расплава), м3/м3
    /// <summary>
    /// Скоректированная порозность слоя (с учетом нахождения в насадке шлакового расплава), м3/м3
    /// </summary>
    public double GET_porozn_sloy_korrekt
    {
        get
        {
            double _porozn_sloy_korrekt = 0d;
            _porozn_sloy_korrekt = GET_volume_udeln_ost / GET_volume_udeln_koks;
            return _porozn_sloy_korrekt;
        }
    }
    #endregion
    #region ---Коэффициент сопротивления движению газов в нижней части печи
    /// <summary>
    /// Коэффициент сопротивления движению газов в нижней части печи
    /// </summary>
    public double GET_koef_soprot_niz
    {
        get
        {
            double _koef_soprot_niz = 0d;
            _koef_soprot_niz = GET_perepad_niz_itog / ((Math.Pow(GET_speed_filtr_niz, 2) / 2) * (GET_domengaz_plotn_1000 * GET_height_shihta_niz / GET_diam_koks) * ((1 - GET_porozn_sloy_korrekt) / Math.Pow(GET_porozn_sloy_korrekt, 3)) * (GET_temp_sredn_niz + 273) / 273 * (1 / GET_davlen_niz));
            return _koef_soprot_niz;
        }
    }
    #endregion
    #region ---Коэффициент пропорциональности между минутным расходом дутья и скоростью фильтрации газа в нижнеи зоне печи
    /// <summary>
    /// Коэффициент пропорциональности между минутным расходом дутья и скоростью фильтрации газа в нижнеи зоне печи
    /// </summary>
    public double GET_koef_proporc_dut_filtr_niz
    {
        get
        {
            double _koef_proporc_dut_filtr_niz = 0d;
            _koef_proporc_dut_filtr_niz = rashod_dut / (GET_speed_filtr_niz * GET_s_sech_niz);
            return _koef_proporc_dut_filtr_niz;
        }
    }
    #endregion
    #region ---АН - коэффициент сопротивления слоя шихты в нижней зоне доменной печи
    /// <summary>
    /// АН - коэффициент сопротивления слоя шихты в нижней зоне доменной печи
    /// </summary>
    public double GET_koef_an
    {
        get
        {
            double _koef_an = 0d;
            _koef_an = GET_koef_soprot_niz * (GET_height_shihta_niz / GET_diam_koks) * (GET_domengaz_plotn_1000 / 2d) *
                    Math.Pow(1d / (GET_s_sech_niz * GET_koef_proporc_dut_filtr_niz), 2) *
                    ((1d - GET_porozn_sloy_korrekt) / Math.Pow(GET_porozn_sloy_korrekt, 3)) *
                    ((GET_temp_sredn_niz + 273d) / 273d) * (1d / GET_davlen_niz);
            // закомментировал 13.09.2011: упростил расчет                
            //_koef_an = perepad_niz / (rashod_dut * rashod_dut);                    
            return _koef_an;
        }
    }
    #endregion
    #region ---Объём СО2 при разложении известняка, м3/т чугуна
    /// <summary>
    /// Объём СО2 при разложении известняка, м3/т чугуна
    /// </summary>
    public double GET_volume_CO2_izvest
    {
        get
        {
            double _volume_CO2_izvest = 0d;
            _volume_CO2_izvest = 0.01 * GET_udeln_izvest * 22.4 / 44d * poteri_prokalivanie;
            return _volume_CO2_izvest;
        }
    }
    #endregion
    #region ---Объём СО2 при косвенном восстановлении оксидов железа, м3/т чугуна
    /// <summary>
    /// Объём СО2 при косвенном восстановлении оксидов железа, м3/т чугуна
    /// </summary>
    public double GET_volume_CO2_kvost
    {
        get
        {
            double _volume_CO2_kvost = 0d;
            _volume_CO2_kvost = GET_volume_CO_1000 * Get_CO_KolGaz;
            return _volume_CO2_kvost;
        }
    }
    #endregion
    #region ---Объём СО2 в колошниковом газе, м3/т чугуна
    /// <summary>
    /// Объём СО2 в колошниковом газе, м3/т чугуна
    /// </summary>
    public double GET_volume_CO2_kolgaz
    {
        get
        {
            double _volume_CO2_kolgaz = 0d;
            _volume_CO2_kolgaz = GET_volume_CO2_izvest + GET_volume_CO2_kvost;
            return _volume_CO2_kolgaz;
        }
    }
    #endregion
    #region ---Объём СО в колошниковом газе, м3/т чугуна
    /// <summary>
    /// Объём СО в колошниковом газе, м3/т чугуна
    /// </summary>
    public double GET_volume_CO_kolgaz
    {
        get
        {
            double _volume_CO_kolgaz = 0d;
            _volume_CO_kolgaz = GET_volume_CO_1000 - GET_volume_CO2_kvost;
            return _volume_CO_kolgaz;
        }
    }
    #endregion
    #region ---Объём СН4 в колошниковом газе, м3/т чугуна
    /// <summary>
    /// Объём СН4 в колошниковом газе, м3/т чугуна
    /// </summary>
    public double GET_volume_CH4_kolgaz
    {
        get
        {
            double _volume_CH4_kolgaz = 0d;
            _volume_CH4_kolgaz = GET_C_out_metan * 22.4 / 12d;
            return _volume_CH4_kolgaz;
        }
    }
    #endregion
    #region ---Объём N2 в колошниковом газе, м3/т чугуна
    /// <summary>
    /// Объём N2 в колошниковом газе, м3/т чугуна
    /// </summary>
    public double GET_volume_N2_kolgaz
    {
        get
        {
            double _volume_N2_kolgaz = 0d;
            _volume_N2_kolgaz = GET_volume_N2_1000;
            return _volume_N2_kolgaz;
        }
    }
    #endregion
    #region ---Объём Н2 в колошниковом газе, м3/т чугуна
    /// <summary>
    /// Объём Н2 в колошниковом газе, м3/т чугуна
    /// </summary>
    public double GET_volume_H2_kolgaz
    {
        get
        {
            double _volume_H2_kolgaz = 0d;
            _volume_H2_kolgaz = GET_volume_H2_1000;
            return _volume_H2_kolgaz;
        }
    }
    #endregion
    #region ---Удельный выход колошникового газа при  н.у., м3/т чугуна
    /// <summary>
    /// Удельный выход колошникового газа при  н.у., м3/т чугуна
    /// </summary>
    public double GET_udeln_kolgaz
    {
        get
        {
            double _udeln_kolgaz = 0d;
            _udeln_kolgaz = GET_volume_CO2_kolgaz + GET_volume_CO_kolgaz + GET_volume_CH4_kolgaz + GET_volume_N2_kolgaz + GET_volume_H2_kolgaz;
            return _udeln_kolgaz;
        }
    }
    #endregion
    #region ---Расчётный состав колошникового газа, м3/м3
    /// <summary>
    /// Расчётный состав колошникового газа, м3/м3
    /// </summary>
    public double GET_kolgaz_CO2
    {
        get
        {
            double _kolgaz_CO2 = 0d;
            _kolgaz_CO2 = GET_volume_CO2_kolgaz / GET_udeln_kolgaz;
            return _kolgaz_CO2;
        }
    }
    #endregion
    #region ---Расчётный состав колошникового газа (CO), м3/м3
    /// <summary>
    /// Расчётный состав колошникового газа (CO), м3/м3
    /// </summary>
    public double GET_kolgaz_CO
    {
        get
        {
            double _kolgaz_CO = 0d;
            _kolgaz_CO = GET_volume_CO_kolgaz / GET_udeln_kolgaz;
            return _kolgaz_CO;
        }
    }
    #endregion
    #region ---Расчётный состав колошникового газа (H2), м3/м3
    /// <summary>
    /// Расчётный состав колошникового газа (H2), м3/м3
    /// </summary>
    public double GET_kolgaz_H2
    {
        get
        {
            double _kolgaz_H2 = 0d;
            _kolgaz_H2 = GET_volume_H2_kolgaz / GET_udeln_kolgaz; ;
            return _kolgaz_H2;
        }
    }
    #endregion
    #region ---Расчётный состав колошникового газа (CH4), м3/м3
    /// <summary>
    /// Расчётный состав колошникового газа (CH4), м3/м3
    /// </summary>
    public double GET_kolgaz_CH4
    {
        get
        {
            double _kolgaz_CH4 = 0d;
            _kolgaz_CH4 = GET_volume_CH4_kolgaz / GET_udeln_kolgaz; ;
            return _kolgaz_CH4;
        }
    }
    #endregion
    #region ---Расчётный состав колошникового газа (N2), м3/м3
    /// <summary>
    /// Расчётный состав колошникового газа (N2), м3/м3
    /// </summary>
    public double GET_kolgaz_N2
    {
        get
        {
            double _kolgaz_N2 = 0d;
            _kolgaz_N2 = GET_volume_N2_kolgaz / GET_udeln_kolgaz; ;
            return _kolgaz_N2;
        }
    }
    #endregion
    #region ---Плотность колошникового газа при н.у. в верхней зоне, кг/м3
    /// <summary>
    /// Плотность колошникового газа при н.у. в верхней зоне, кг/м3
    /// </summary>
    public double GET_kolgaz_plotn
    {
        get
        {
            double _kolgaz_plotn = 0d;
            _kolgaz_plotn = 44d / 22.4 * GET_kolgaz_CO2 + 28d / 22.4 * GET_kolgaz_CO + 2d / 22.4 * GET_kolgaz_H2 + 16d / 22.4 * GET_kolgaz_CH4 + 28d / 22.4 * GET_kolgaz_N2;
            return _kolgaz_plotn;
        }
    }
    #endregion
    #region ---Секундный выход колошникового газа, м3/с
    /// <summary>
    /// Секундный выход колошникового газа, м3/с
    /// </summary>
    public double GET_kolgaz_minut
    {
        get
        {
            double _kolgaz_minut = 0d;
            _kolgaz_minut = GET_udeln_kolgaz * proizvodit_chugun / (24 * 60 * 60);
            return _kolgaz_minut;
        }
    }
    #endregion
    #region ---Средний диаметр верхней части печи, м
    /// <summary>
    /// Средний диаметр верхней части печи, м
    /// </summary>
    public double GET_diam_verh
    {
        get
        {
            double _diam_verh = 0d;
            _diam_verh = (diam_raspar + diam_koloshnik) / 2;
            return _diam_verh;
        }
    }
    #endregion
    #region ---Скорость фильтрации газового потока в верхней зоне печи, м/с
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
    #region ---Эквивалентный диаметр куска агломерата, мм
    /// <summary>
    /// Эквивалентный диаметр куска агломерата, мм
    /// </summary>
    public double GET_diam_aglo
    {
        get
        {
            double _diam_aglo = 0d;
            _diam_aglo = 100d / (aglo_25Plus / 25d + aglo_25_10 / 17.5 + aglo_10_5 / 7.5 + aglo_5_0 / 2.5);
            return _diam_aglo;
        }
    }
    #endregion
    #region ---Порозность слоя агломерата, м3/м3
    /// <summary>
    /// Порозность слоя агломерата, м3/м3
    /// </summary>
    public double GET_porozn_aglo
    {
        get
        {
            double _porozn_aglo = 0d;
            _porozn_aglo = 1d - 0.00543 * aglo_25Plus - (0.0055 * aglo_25_10 *
                    (0.618 + 0.18 * (aglo_25Plus / aglo_25_10) - 0.015 * (aglo_25Plus / aglo_25_10) * (aglo_25Plus / aglo_25_10)) +
                    0.0055 * aglo_10_5 * (0.9908 + 0.18 * (aglo_25Plus / aglo_10_5) - 0.015 * (aglo_25Plus / aglo_10_5) * (aglo_25Plus / aglo_10_5)) +
                    0.00656 * 8.1 * (1.3552 + 0.18 * (aglo_25Plus / aglo_5_0) - 0.015 * (aglo_25Plus / aglo_5_0) * (aglo_25Plus / aglo_5_0)));
            return _porozn_aglo;
        }
    }
    #endregion
    #region ---Порозность слоя окатышей, м3/м3
    /// <summary>
    /// Порозность слоя окатышей, м3/м3
    /// </summary>
    public double GET_porozn_okat
    {
        get
        {
            double _porozn_okat = 0d;
            _porozn_okat = 0.4 - 0.29 * 0.01 * okat_5_0;
            return _porozn_okat;
        }
    }
    #endregion
    #region ---Эквивалентный диаметр куска окатышей, мм
    /// <summary>
    /// Эквивалентный диаметр куска окатышей, мм
    /// </summary>
    public double GET_diam_okat
    {
        get
        {
            double _diam_okat = 0d;
            //_diam_okat = 100d / (okat_25Plus / 25d + okat_25_10 / 17.5 + okat_10_5 / 7.5 + okat_5_0 / 2.5);
            _diam_okat = 100d / (okat_10Plus / 10d + okat_10_5 / 7.5 + okat_5_0 / 2.5);
            return _diam_okat;
        }
    }
    #endregion
    #region ---Масса шихты на 1 тонну чугуна, т/т чугуна
    /// <summary>
    /// Масса шихты на 1 тонну чугуна, т/т чугуна
    /// </summary>
    public double GET_udeln_sum
    {
        get
        {
            double _udeln_sum = 0d;
            _udeln_sum = GET_udeln_aglo + GET_udeln_okat + GET_udeln_izvest + udeln_koks * 0.001;
            return _udeln_sum;
        }
    }
    #endregion
    #region ---Объёмы шихтовых материалов на 1 тонну чугуна: агломерат, м3/т чугуна
    /// <summary>
    /// Объёмы шихтовых материалов на 1 тонну чугуна: агломерат, м3/т чугуна
    /// </summary>
    public double GET_volume_aglo_1chugun
    {
        get
        {
            double _volume_aglo_1chugun = 0d;
            _volume_aglo_1chugun = GET_udeln_aglo / GET_massa_nasyp_aglo;
            return _volume_aglo_1chugun;
        }
    }
    #endregion
    #region ---Объёмы шихтовых материалов на 1 тонну чугуна: окатыши, м3/т чугуна
    /// <summary>
    /// Объёмы шихтовых материалов на 1 тонну чугуна: окатыши, м3/т чугуна
    /// </summary>
    public double GET_volume_okat_1chugun
    {
        get
        {
            double _volume_okat_1chugun = 0d;
            _volume_okat_1chugun = GET_udeln_okat / GET_massa_nasyp_okat;
            return _volume_okat_1chugun;
        }
    }
    #endregion
    #region ---Объёмы шихтовых материалов на 1 тонну чугуна: кокс, м3/т чугуна
    /// <summary>
    /// Объёмы шихтовых материалов на 1 тонну чугуна: кокс, м3/т чугуна
    /// </summary>
    public double GET_volume_koks_1chugun
    {
        get
        {
            double _volume_koks_1chugun = 0d;
            _volume_koks_1chugun = 0.001 * udeln_koks / GET_massa_nasyp_koks;
            return _volume_koks_1chugun;
        }
    }
    #endregion
    #region ---Суммарный объём шихты на получение 1 тонны чугуна, м3/т чугуна
    /// <summary>
    /// Суммарный объём шихты на получение 1 тонны чугуна, м3/т чугуна
    /// </summary>
    public double GET_volume_sum_1chugun
    {
        get
        {
            double _volume_sum_1chugun = 0d;
            _volume_sum_1chugun = GET_volume_aglo_1chugun + GET_volume_okat_1chugun + GET_volume_koks_1chugun;
            return _volume_sum_1chugun;
        }
    }
    #endregion
    #region ---Насыпная масса слоя агломерата, т/м3
    /// <summary>
    /// Насыпная масса слоя агломерата, т/м3
    /// </summary>
    public double GET_massa_nasyp_aglo
    {
        get
        {
            double _massa_nasyp_aglo = 0d;
            _massa_nasyp_aglo = (1d - GET_porozn_aglo) * plotn_aglo;
            return _massa_nasyp_aglo;
        }
    }
    #endregion
    #region ---Насыпная масса слоя окатышей, т/м3
    /// <summary>
    /// Насыпная масса слоя окатышей, т/м3
    /// </summary>
    public double GET_massa_nasyp_okat
    {
        get
        {
            double _massa_nasyp_okat = 0d;
            _massa_nasyp_okat = (1d - GET_porozn_okat) * plotn_okat;
            return _massa_nasyp_okat;
        }
    }
    #endregion
    #region ---Насыпная масса слоя кокса, т/м3
    /// <summary>
    /// Насыпная масса слоя кокса, т/м3
    /// </summary>
    public double GET_massa_nasyp_koks
    {
        get
        {
            double _massa_nasyp_koks = 0d;
            _massa_nasyp_koks = (1d - GET_porozn_koks) * plotn_koks;
            return _massa_nasyp_koks;
        }
    }
    #endregion
    #region ---Насыпная масса слоя шихты, т/м3
    /// <summary>
    /// Насыпная масса слоя шихты, т/м3
    /// </summary>
    public double GET_massa_nasyp_shihta
    {
        get
        {
            double _massa_nasyp_shihta = 0d;
            _massa_nasyp_shihta = GET_udeln_sum / GET_volume_sum_1chugun;
            return _massa_nasyp_shihta;
        }
    }
    #endregion
    #region ---Объёмные доли компонентов шихты: агломерат, м3/м3
    /// <summary>
    /// Объёмные доли компонентов шихты: агломерат, м3/м3
    /// </summary>
    public double GET_shihta_dolya_aglo
    {
        get
        {
            double _shihta_dolya_aglo = 0d;
            _shihta_dolya_aglo = GET_volume_aglo_1chugun / GET_volume_sum_1chugun;
            return _shihta_dolya_aglo;
        }
    }
    #endregion
    #region ---Объёмные доли компонентов шихты: окатыши, м3/м3
    /// <summary>
    /// Объёмные доли компонентов шихты: окатыши, м3/м3
    /// </summary>
    public double GET_shihta_dolya_okat
    {
        get
        {
            double _shihta_dolya_okat = 0d;
            _shihta_dolya_okat = GET_volume_okat_1chugun / GET_volume_sum_1chugun;
            return _shihta_dolya_okat;
        }
    }
    #endregion
    #region ---Объёмные доли компонентов шихты: кокс, м3/м3
    /// <summary>
    /// Объёмные доли компонентов шихты: кокс, м3/м3
    /// </summary>
    public double GET_shihta_dolya_koks
    {
        get
        {
            double _shihta_dolya_koks = 0d;
            _shihta_dolya_koks = GET_volume_koks_1chugun / GET_volume_sum_1chugun;
            return _shihta_dolya_koks;
        }
    }
    #endregion
    #region ---Порозность слоя шихты в печи в верхней зоне, м3/м3
    /// <summary> 
    /// Порозность слоя шихты в печи в верхней зоне, м3/м3
    /// </summary>
    public double GET_shihta_porozn_verh
    {
        get
        {
            double _shihta_porozn_verh = 0d;
            _shihta_porozn_verh = (GET_volume_aglo_1chugun * GET_porozn_aglo + GET_porozn_koks * GET_volume_koks_1chugun + GET_volume_okat_1chugun * GET_porozn_okat) / GET_volume_sum_1chugun;
            return _shihta_porozn_verh;
        }
    }
    #endregion
    #region ---Эквивалентный диаметр куска шихты в верхней зоне, мм
    /// <summary> 
    /// Эквивалентный диаметр куска шихты в верхней зоне, мм
    /// </summary>  
    public double GET_shihta_diam_verh
    {
        get
        {
            double _shihta_diam_verh = 0d;
            _shihta_diam_verh = 1d / (GET_shihta_dolya_aglo / GET_diam_aglo + GET_shihta_dolya_koks / GET_diam_koks);
            return _shihta_diam_verh;
        }
    }
    #endregion
    #region ---Высота слоя шихты в верхней зоне печи, м
    /// <summary>
    /// Высота слоя шихты в верхней зоне печи, м
    /// </summary>
    public double GET_shihta_height_verh
    {
        get
        {
            double _shihta_height_verh = 0d;
            _shihta_height_verh = height_shahta + height_koloshnik - uroven_zasypi;
            return _shihta_height_verh;
        }
    }
    #endregion
    #region ---Средняя температура газов в верхней зоне, °С
    /// <summary>
    /// Средняя температура газов в верхней зоне, °С
    /// </summary>
    public double GET_temp_verh
    {
        get
        {
            double _temp_verh = 0d;
            _temp_verh = (temp_koloshnik_gaz + 1000d) / 2d;
            return _temp_verh;
        }
    }
    #endregion
    #region ---Абсолютное среднее давление в верхней зоне, атм
    /// <summary>
    /// Абсолютное среднее давление в верхней зоне, атм
    /// </summary>
    public double GET_davlen_verh
    {
        get
        {
            double _davlen_verh = 0d;
            _davlen_verh = ((GET_davlen_izb_1000 + 1d) + (davlen_izb_koloshnik_gaz + 1d)) / 2d;
            return _davlen_verh;
        }
    }
    #endregion
    #region ---Коэффициент сопротивления слоя шихты в верхней зоне доменной печи
    /// <summary>
    /// Коэффициент сопротивления слоя шихты в верхней зоне доменной печи
    /// </summary>
    public double GET_koef_soprot_verh
    {
        get
        {
            double _koef_soprot_verh = 0d;
            _koef_soprot_verh = perepad_verh / ((Math.Pow(GET_speed_filtr_verh, 2) / 2d) * GET_kolgaz_plotn * (GET_shihta_height_verh / GET_shihta_diam_verh) * ((1d - GET_shihta_porozn_verh) / Math.Pow(GET_shihta_porozn_verh, 3)) * ((GET_temp_verh + 273d) / 273d) * (1d / GET_davlen_verh));
            return _koef_soprot_verh;
        }
    }
    #endregion
    #region ---Коэффициент пропорциональности между минутным расходом дутья и скоростью фильтрации газа в верхней зоне печи
    /// <summary>
    /// Коэффициент пропорциональности между минутным расходом дутья и скоростью фильтрации газа в верхней зоне печи
    /// </summary>
    public double GET_koef_proporc_dut_filtr_verh
    {
        get
        {
            double _koef_proporc_dut_filtr_verh = 0d;
            _koef_proporc_dut_filtr_verh = 4d * rashod_dut / (GET_speed_filtr_verh * Math.PI * Math.Pow(GET_diam_verh, 2));
            return _koef_proporc_dut_filtr_verh;
        }
    }
    #endregion
    #region ---АВ - коэффициент сопротивления слоя шихты в верхней зоне доменной печи
    /// <summary>
    /// АВ - коэффициент сопротивления слоя шихты в верхней зоне доменной печи
    /// </summary>
    public double GET_koef_av
    {
        get
        {
            double _koef_av = 0d;
            // закомментировал 13.09.2011: упростил расчеты
            _koef_av = GET_koef_soprot_verh * GET_shihta_height_verh / GET_shihta_diam_verh * GET_kolgaz_plotn / 2d *
                    Math.Pow(4d / (Math.PI * GET_diam_verh * GET_diam_verh * GET_koef_proporc_dut_filtr_verh), 2) *
                    (1d - GET_shihta_porozn_verh) / Math.Pow(GET_shihta_porozn_verh, 3) * (GET_temp_verh + 273d) / 273d *
                    1d / GET_davlen_verh;
            //_koef_av = perepad_verh / (rashod_dut * rashod_dut);
            return _koef_av;
        }
    }
    #endregion
    #region ---Активная высота слоя шихты, продуваемая газами, м
    /// <summary>
    /// Активная высота слоя шихты, продуваемая газами, м
    /// </summary>
    public double GET_height_aktiv
    {
        get
        {
            double _height_akriv = 0d;
            _height_akriv = height_zaplechik + height_raspar + height_shahta + height_koloshnik - uroven_zasypi + 0.5;
            return _height_akriv;
        }
    }
    #endregion
    #region ---Степень уравновешивания шихты, %
    /// <summary>
    /// Степень уравновешивания шихты, %
    /// </summary>
    public double GET_stepen_urav
    {
        get
        {
            double _stepen_urav = 0d;
            //_stepen_urav = 1000d * (davlen_izb_dut - GET_poteri_furm - davlen_izb_koloshnik_gaz) /
            //        (GET_height_aktiv * GET_massa_nasyp_shihta);

            // 05.12.2015 г. Вставил по просьбе Спирирна Н.А.: без учета потерь давления на фурмах.
            _stepen_urav = 1000d * (perepad_niz + perepad_verh) /
                    (GET_height_aktiv * GET_massa_nasyp_shihta);
            return _stepen_urav;
        }
    }
    #endregion
    #region --- Степень уравновешивания шихты в нижней части печи, %
    /// <summary>
    /// Степень уравновешивания шихты в нижней части печи, %
    /// </summary>
    public double GET_StepenUravNiz
    {
        get
        {
            return (1000d * perepad_niz) / (HeightImpulseHole * GET_massa_nasyp_shihta);
        }
    }
    #endregion
    #region --- Степень уравновешивания шихты в верхней части печи, %
    /// <summary>
    /// Степень уравновешивания шихты в верхней части печи, %
    /// </summary>
    public double GET_StepenUravVerh
    {
        get
        {
            return (1000d * perepad_verh) / ((GET_height_aktiv - HeightImpulseHole) * GET_massa_nasyp_shihta);
        }
    }
    #endregion

    #region ---Перепад давления газов по высоте слоя шихты, атм
    /// <summary>
    /// Перепад давления газов по высоте слоя шихты, атм
    /// </summary>
    public double GET_perepad_davlen
    {
        get
        {
            double _perepad_davlen = 0d;
            _perepad_davlen = stepen_urav_krit * GET_height_aktiv * GET_massa_nasyp_shihta / (1000d * (1d - poteri_dut * 0.01));

            // 05.12.2015 г. Вставил по просьбе Спирирна Н.А.: без учета потерь давления на фурмах.
            //_perepad_davlen = stepen_urav_krit * GET_height_aktiv * GET_massa_nasyp_shihta / 1000d;
            return _perepad_davlen;
        }
    }
    #endregion
    #region ---Критический расход дутья, м3/мин
    /// <summary>
    /// Критический расход дутья, м3/мин
    /// </summary>
    public double GET_rashod_dut_krit
    {
        get
        {
            double _rashod_dut_krit = 0d;
            _rashod_dut_krit = Math.Sqrt(GET_perepad_davlen / (GET_koef_an + GET_koef_av));
            return _rashod_dut_krit;
        }
    }
    #endregion
    #region ---Скорость фильтрации газового потока через верхнюю часть горна при н.у., м/с
    /// <summary>
    /// Скорость фильтрации газового потока через верхнюю часть горна при н.у., м/с
    /// </summary>
    public double GET_speed_filtr_gorn
    {
        get
        {
            double _speed_filtr_gorn = 0d;
            _speed_filtr_gorn = 4 * GET_furmgaz_udeln * proizvodit_chugun / (Math.PI * Math.Pow(diam_gorn, 2) * 24 * 60 * 60);
            return _speed_filtr_gorn;
        }
    }
    #endregion
    #region ---Действительная скорость движения газа в верхней части горна печи, м/с
    /// <summary>
    /// Действительная скорость движения газа в верхней части горна печи, м/с
    /// </summary>
    public double GET_speed_real_verh
    {
        get
        {
            double _speed_real_verh = 0d;
            _speed_real_verh = GET_speed_filtr_gorn * (temp_teor + 273d) / (273d * (1 + davlen_izb_dut) * GET_porozn_koks);
            return _speed_real_verh;
        }
    }
    #endregion
    #region ---Скорость фильтрации газового потока в области распара печи, м/с
    /// <summary>
    /// Скорость фильтрации газового потока в области распара печи, м/с
    /// </summary>
    public double GET_speed_filtr_raspar
    {
        get
        {
            double _speed_filtr_raspar = 0d;
            _speed_filtr_raspar = 4d * GET_volume_sum_1000 * proizvodit_chugun / (24d * 60d * 60d * Math.PI * Math.Pow(diam_raspar, 2));
            return _speed_filtr_raspar;
        }
    }
    #endregion
    #region ---Скорость движения газа в области распара с учётом действительных параметров газа и сучётом порозности слоя, м/с
    /// <summary>
    /// Скорость движения газа в области распара с учётом действительных параметров газа и сучётом порозности слоя, м/с
    /// </summary>
    public double GET_speed_real_raspar
    {
        get
        {
            double _speed_real_raspar = 0d;
            _speed_real_raspar = GET_speed_filtr_raspar * (1000d + 273d) / (273d * (1d + GET_davlen_izb_1000) * GET_porozn_sloy_korrekt);
            return _speed_real_raspar;
        }
    }
    #endregion
    #region ---Скорость фильтрации газового потока через колошник печи, м/с
    /// <summary>
    /// Скорость фильтрации газового потока через колошник печи, м/с
    /// </summary>
    public double GET_speed_filtr_koloshnik
    {
        get
        {
            double _speed_filtr_koloshnik = 0d;
            _speed_filtr_koloshnik = 4d * GET_udeln_kolgaz * proizvodit_chugun / (24d * 60d * 60d * Math.PI * Math.Pow(diam_koloshnik, 2));
            return _speed_filtr_koloshnik;
        }
    }
    #endregion
    #region ---Скорость движения газа через колошник с учётом действительных параметров газа и с учётом порозности слоя, м/с
    /// <summary>
    /// Скорость движения газа через колошник с учётом действительных параметров газа и с учётом порозности слоя, м/с
    /// </summary>
    public double GET_speed_real_koloshnik
    {
        get
        {
            double _speed_real_koloshnik = 0d;
            _speed_real_koloshnik = GET_speed_filtr_koloshnik * (temp_koloshnik_gaz + 273d) /
                        (273d * (1 + davlen_izb_koloshnik_gaz) * GET_shihta_porozn_verh);
            return _speed_real_koloshnik;
        }
    }
    #endregion

    #region ---Прогнозный режим
    public double GET_prognoz(double _new_dut)
    {
        double _prognoz = 0d;
        _prognoz = (1440d * (GET_rashod_dut_krit - _new_dut) / proizvodit_chugun) / proizvodit_chugun * 100d;
        return _prognoz;
    }
    #endregion
    #region ---Получение кординат
    public double GET_point_niz(double _x)
    {
        double _point_niz = 0d;
        _point_niz = Math.Pow(_x, 2) * GET_koef_an;
        return _point_niz;
    }
    public double GET_point_verh(double _x)
    {
        double _point_verh = 0d;
        _point_verh = Math.Pow(_x, 2) * GET_koef_av;
        return _point_verh;
    }
    public double GET_point_sum(double _x)
    {
        double _point_sum = 0d;
        _point_sum = GET_point_niz(_x) + GET_point_verh(_x);
        return _point_sum;
    }

    #endregion
    #endregion

    public object Clone()
    {
        return MemberwiseClone();
        //throw new Exception("The method or operation is not implemented.");
    }
}

public class Coeff
{
    #region -- Коэффициенты влияния факторов на ПРОИЗВОДИТЕЛЬНОСТЬ

    protected double _CoeffOnProduct_RaschKvartcit;
    /// <summary>
    /// Коэффициент влияния фактора на производительность доменной печи в проектном периоде.
    /// Увеличение расхода кварцита, (% производства) / (10 кг/т чугуна)
    /// </summary>
    public double CoeffOnProduct_RaschKvartcit
    {
        get { return _CoeffOnProduct_RaschKvartcit; }
        set { _CoeffOnProduct_RaschKvartcit = value; }
    }

    protected double _CoeffOnProduct_RaschIzvest;
    /// <summary>
    /// Коэффициент влияния фактора на производительность доменной печи в проектном периоде.
    /// Увеличение расхода сырого известняка, (% производства) / (10 кг/т чугуна)
    /// </summary>
    public double CoeffOnProduct_RaschIzvest
    {
        get { return _CoeffOnProduct_RaschIzvest; }
        set { _CoeffOnProduct_RaschIzvest = value; }
    }

    protected double _CoeffOnProduct_PKol;
    /// <summary>
    /// Коэффициент влияния фактора на производительность доменной печи в проектном периоде.
    /// Повышение давления газа под колошником на 0.01 МПа, (% производства) / МПа
    /// </summary>
    public double CoeffOnProduct_PKol
    {
        get { return _CoeffOnProduct_PKol; }
        set { _CoeffOnProduct_PKol = value; }
    }

    protected double _CoeffOnProduct_DutT;
    /// <summary>
    /// Коэффициент влияния фактора на производительность доменной печи в проектном периоде.
    /// Повышение температуры горячего дутья на 100 градусов, % производства / град. С
    /// </summary>
    public double CoeffOnProduct_DutT(double DutT)
    {
        //get
        //{
        double _CoeffOnProduct_DutT = 0.0;
        if (DutT <= 900d)
        {
            _CoeffOnProduct_DutT = CoeffOnProduct_DutT_800_900;
        }
        if (DutT > 900d && DutT <= 1000d)
        {
            _CoeffOnProduct_DutT = CoeffOnProduct_DutT_901_1000;
        }
        if (DutT > 1000d && DutT <= 1100d)
        {
            _CoeffOnProduct_DutT = CoeffOnProduct_DutT_1001_1100;
        }
        if (DutT > 1100d)
        {
            _CoeffOnProduct_DutT = CoeffOnProduct_DutT_1101_1200;
        }
        return _CoeffOnProduct_DutT;
        //}
    }

    protected double _CoeffOnProduct_DutT_800_900;
    /// <summary>
    /// Коэффициент влияния фактора на производительность доменной печи в проектном периоде.
    /// Повышение температуры горячего дутья на 100 градусов в пределах 800-900 град. С, % производства / град. С
    /// </summary>
    public double CoeffOnProduct_DutT_800_900
    {
        get { return _CoeffOnProduct_DutT_800_900; }
        set { _CoeffOnProduct_DutT_800_900 = value; }
    }

    protected double _CoeffOnProduct_DutT_901_1000;
    /// <summary>
    /// Коэффициент влияния фактора на производительность доменной печи в проектном периоде.
    /// Повышение температуры горячего дутья на 100 градусов в пределах 901-1000 град. С, % производства / град. С
    /// </summary>
    public double CoeffOnProduct_DutT_901_1000
    {
        get { return _CoeffOnProduct_DutT_901_1000; }
        set { _CoeffOnProduct_DutT_901_1000 = value; }
    }

    protected double _CoeffOnProduct_DutT_1001_1100;
    /// <summary>
    /// Коэффициент влияния фактора на производительность доменной печи в проектном периоде.
    /// Повышение температуры горячего дутья на 100 градусов в пределах 1001-1100 град. С, % производства / град. С
    /// </summary>
    public double CoeffOnProduct_DutT_1001_1100
    {
        get { return _CoeffOnProduct_DutT_1001_1100; }
        set { _CoeffOnProduct_DutT_1001_1100 = value; }
    }

    protected double _CoeffOnProduct_DutT_1101_1200;
    /// <summary>
    /// Коэффициент влияния фактора на производительность доменной печи в проектном периоде.
    /// Повышение температуры горячего дутья на 100 градусов в пределах 1101-1200 град. С, % производства / град. С
    /// </summary>
    public double CoeffOnProduct_DutT_1101_1200
    {
        get { return _CoeffOnProduct_DutT_1101_1200; }
        set { _CoeffOnProduct_DutT_1101_1200 = value; }
    }

    protected double _CoeffOnProduct_FeInShihta;
    /// <summary>
    /// Коэффициент влияния фактора на производительность доменной печи в проектном периоде.
    /// Увеличение содержания Fe в рудной части шихты на 1 %, % производства / % Fe
    /// </summary>
    public double CoeffOnProduct_FeInShihta
    {
        get { return _CoeffOnProduct_FeInShihta; }
        set { _CoeffOnProduct_FeInShihta = value; }
    }

    protected double _CoeffOnProduct_SiChug;
    /// <summary>
    /// Коэффициент влияния фактора на производительность доменной печи в проектном периоде.
    /// Снижение массовой доли Si в чугуне на 0.1 %, % производства / % [Si]
    /// </summary>
    public double CoeffOnProduct_SiChug
    {
        get { return _CoeffOnProduct_SiChug; }
        set { _CoeffOnProduct_SiChug = value; }
    }

    protected double _CoeffOnProduct_Wet;
    /// <summary>
    /// Коэффициент влияния фактора на производительность доменной печи в проектном периоде.
    /// Увеличение влажности дутья на 1 г/м3 (без увеличения температуры дутья), (% производства) / (г/м3)
    /// </summary>
    public double CoeffOnProduct_Wet
    {
        get { return _CoeffOnProduct_Wet; }
        set { _CoeffOnProduct_Wet = value; }
    }

    protected double _CoeffOnProduct_CSR;
    /// <summary>
    /// Коэффициент влияния фактора на производительность доменной печи в проектном периоде.
    /// Увеличение горячей прочности кокса (CSR), (% производства) / %
    /// </summary>
    public double CoeffOnProduct_CSR
    {
        get { return _CoeffOnProduct_CSR; }
        set { _CoeffOnProduct_CSR = value; }
    }

    protected double _CoeffOnProduct_CRI;
    /// <summary>
    /// Коэффициент влияния фактора на производительность доменной печи в проектном периоде.
    /// Увеличение реакционной способности кокса (CRI), (% производства) / %
    /// </summary>
    public double CoeffOnProduct_CRI
    {
        get { return _CoeffOnProduct_CRI; }
        set { _CoeffOnProduct_CRI = value; }
    }

    /// <summary>
    /// Коэффициент влияния фактора на производительность доменной печи в проектном периоде.
    /// Уменьшение массовой доли золы в коксе, % производства / % золы
    /// </summary>
    public double CoeffOnProduct_ZolaKoks(double ZolaKoks)
    {
        //get
        //{
        double _CoeffOnProduct_ZolaKoks = 0.0;
        if (ZolaKoks <= 12d)
        {
            _CoeffOnProduct_ZolaKoks = CoeffOnProduct_ZolaKoks_11_12;
        }
        if (ZolaKoks > 12d)
        {
            _CoeffOnProduct_ZolaKoks = CoeffOnProduct_ZolaKoks_12_13;
        }
        return _CoeffOnProduct_ZolaKoks;
        //}
    }


    protected double _CoeffOnProduct_ZolaKoks_11_12;
    /// <summary>
    /// Коэффициент влияния фактора на производительность доменной печи в проектном периоде.
    /// Уменьшение массовой доли золы в коксе в пределах 11-12 %, % производства / % золы
    /// </summary>
    public double CoeffOnProduct_ZolaKoks_11_12
    {
        get { return _CoeffOnProduct_ZolaKoks_11_12; }
        set { _CoeffOnProduct_ZolaKoks_11_12 = value; }
    }

    protected double _CoeffOnProduct_ZolaKoks_12_13;
    /// <summary>
    /// Коэффициент влияния фактора на производительность доменной печи в проектном периоде.
    /// Уменьшение массовой доли золы в коксе в пределах 12-13 %, % производства / % золы
    /// </summary>
    public double CoeffOnProduct_ZolaKoks_12_13
    {
        get { return _CoeffOnProduct_ZolaKoks_12_13; }
        set { _CoeffOnProduct_ZolaKoks_12_13 = value; }
    }

    protected double _CoeffOnProduct_PrirGaz;
    /// <summary>
    /// Коэффициент влияния фактора на производительность доменной печи в проектном периоде.
    /// Увеличение расхода природного газа на 1 м3/т чугуна, % производства / (1 м3 /т чугуна)
    /// </summary>
    public double CoeffOnProduct_PrirGaz
    {
        get { return _CoeffOnProduct_PrirGaz; }
        set { _CoeffOnProduct_PrirGaz = value; }
    }

    #endregion

    #region -- Коэффициенты влияния факторов на РАСХОД КОКСА
    protected double _CoeffOnKoks_PKol;
    /// <summary>
    /// Коэффициент влияния фактора на расход кокса в проектном периоде.
    /// Повышение давления газа под колошником на 0.01 МПа, (% расхода кокса) / МПа
    /// </summary>
    public double CoeffOnKoks_PKol
    {
        get { return _CoeffOnKoks_PKol; }
        set { _CoeffOnKoks_PKol = value; }
    }

    protected double _CoeffOnKoks_DutT;
    /// <summary>
    /// Коэффициент влияния фактора на расход кокса в проектном периоде.
    /// Повышение температуры горячего дутья на 100 градусов, % расхода кокса / град. С
    /// </summary>
    public double CoeffOnKoks_DutT(double DutT)
    {
        //get
        //{
        double _CoeffOnKoks_DutT = 0.0;
        if (DutT <= 900d)
        {
            _CoeffOnKoks_DutT = CoeffOnProduct_DutT_800_900;
        }
        if (DutT > 900d && DutT <= 1000d)
        {
            _CoeffOnKoks_DutT = CoeffOnProduct_DutT_901_1000;
        }
        if (DutT > 1000d && DutT <= 1100d)
        {
            _CoeffOnKoks_DutT = CoeffOnProduct_DutT_1001_1100;
        }
        if (DutT > 1100d)
        {
            _CoeffOnKoks_DutT = CoeffOnProduct_DutT_1101_1200;
        }
        return _CoeffOnKoks_DutT;
        //}
    }

    protected double _CoeffOnKoks_DutT_800_900;
    /// <summary>
    /// Коэффициент влияния фактора на расход кокса в проектном периоде.
    /// Повышение температуры горячего дутья на 100 градусов в пределах 800-900 град. С, % расхода кокса / град. С
    /// </summary>
    public double CoeffOnKoks_DutT_800_900
    {
        get { return _CoeffOnKoks_DutT_800_900; }
        set { _CoeffOnKoks_DutT_800_900 = value; }
    }

    protected double _CoeffOnKoks_DutT_901_1000;
    /// <summary>
    /// Коэффициент влияния фактора на расход кокса в проектном периоде.
    /// Повышение температуры горячего дутья на 100 градусов в пределах 901-1000 град. С, % расхода кокса / град. С
    /// </summary>
    public double CoeffOnKoks_DutT_901_1000
    {
        get { return _CoeffOnKoks_DutT_901_1000; }
        set { _CoeffOnKoks_DutT_901_1000 = value; }
    }

    protected double _CoeffOnKoks_DutT_1001_1100;
    /// <summary>
    /// Коэффициент влияния фактора на расход кокса в проектном периоде.
    /// Повышение температуры горячего дутья на 100 градусов в пределах 1001-1100 град. С, % расхода кокса / град. С
    /// </summary>
    public double CoeffOnKoks_DutT_1001_1100
    {
        get { return _CoeffOnKoks_DutT_1001_1100; }
        set { _CoeffOnKoks_DutT_1001_1100 = value; }
    }

    protected double _CoeffOnKoks_DutT_1101_1200;
    /// <summary>
    /// Коэффициент влияния фактора на расход кокса в проектном периоде.
    /// Повышение температуры горячего дутья на 100 градусов в пределах 1101-1200 град. С, % расхода кокса / град. С
    /// </summary>
    public double CoeffOnKoks_DutT_1101_1200
    {
        get { return _CoeffOnKoks_DutT_1101_1200; }
        set { _CoeffOnKoks_DutT_1101_1200 = value; }
    }

    protected double _CoeffOnKoks_FeInShihta;
    /// <summary>
    /// Коэффициент влияния фактора на расход кокса в проектном периоде.
    /// Увеличение содержания Fe в рудной части шихты на 1 %, % расхода кокса / % Fe
    /// </summary>
    public double CoeffOnKoks_FeInShihta
    {
        get { return _CoeffOnKoks_FeInShihta; }
        set { _CoeffOnKoks_FeInShihta = value; }
    }

    protected double _CoeffOnKoks_SiChug;
    /// <summary>
    /// Коэффициент влияния фактора на расход кокса в проектном периоде.
    /// Снижение массовой доли Si в чугуне на 0.1 %, % расхода кокса / % [Si]
    /// </summary>
    public double CoeffOnKoks_SiChug
    {
        get { return _CoeffOnKoks_SiChug; }
        set { _CoeffOnKoks_SiChug = value; }
    }

    protected double _CoeffOnKoks_Wet;
    /// <summary>
    /// Коэффициент влияния фактора на расход кокса в проектном периоде.
    /// Увеличение влажности дутья на 1 г/м3 (без увеличения температуры дутья), (% расхода кокса) / г/м3
    /// </summary>
    public double CoeffOnKoks_Wet
    {
        get { return _CoeffOnKoks_Wet; }
        set { _CoeffOnKoks_Wet = value; }
    }

    protected double _CoeffOnKoks_CSR;
    /// <summary>
    /// Коэффициент влияния фактора на расход кокса в проектном периоде.
    /// Увеличение горячей прчности кокса (CSR), (% расхода кокса) / %
    /// </summary>
    public double CoeffOnKoks_CSR
    {
        get { return _CoeffOnKoks_CSR; }
        set { _CoeffOnKoks_CSR = value; }
    }

    protected double _CoeffOnKoks_CRI;
    /// <summary>
    /// Коэффициент влияния фактора на расход кокса в проектном периоде.
    /// Увеличение реакционной способности кокса (CRI), (% расхода кокса) / %
    /// </summary>
    public double CoeffOnKoks_CRI
    {
        get { return _CoeffOnKoks_CRI; }
        set { _CoeffOnKoks_CRI = value; }
    }

    /// <summary>
    /// Коэффициент влияния фактора на расход кокса в проектном периоде.
    /// Уменьшение массовой доли золы в коксе, % расхода кокса / % золы
    /// </summary>
    public double CoeffOnKoks_ZolaKoks(double ZolaKoks)
    {
        //get
        //{
        double _CoeffOnKoks_ZolaKoks = 0.0;
        if (ZolaKoks <= 12d)
        {
            _CoeffOnKoks_ZolaKoks = CoeffOnKoks_ZolaKoks_11_12;
        }
        if (ZolaKoks > 12d)
        {
            _CoeffOnKoks_ZolaKoks = CoeffOnKoks_ZolaKoks_12_13;
        }
        return _CoeffOnKoks_ZolaKoks;
        //}
    }

    protected double _CoeffOnKoks_ZolaKoks_11_12;
    /// <summary>
    /// Коэффициент влияния фактора на расход кокса в проектном периоде.
    /// Уменьшение массовой доли золы в коксе в пределах 11-12 %, % расхода кокса / % золы
    /// </summary>
    public double CoeffOnKoks_ZolaKoks_11_12
    {
        get { return _CoeffOnKoks_ZolaKoks_11_12; }
        set { _CoeffOnKoks_ZolaKoks_11_12 = value; }
    }

    protected double _CoeffOnKoks_ZolaKoks_12_13;
    /// <summary>
    /// Коэффициент влияния фактора на расход кокса в проектном периоде.
    /// Уменьшение массовой доли золы в коксе в пределах 12-13 %, % расхода кокса / % золы
    /// </summary>
    public double CoeffOnKoks_ZolaKoks_12_13
    {
        get { return _CoeffOnKoks_ZolaKoks_12_13; }
        set { _CoeffOnKoks_ZolaKoks_12_13 = value; }
    }

    protected double _CoeffOnKoks_PrirGaz;
    /// <summary>
    /// Коэффициент влияния фактора на расход кокса в проектном периоде.
    /// Увеличение расхода природного газа на 1 м3/т чугуна, % расхода кокса / (1 м3 /т чугуна)
    /// </summary>
    public double CoeffOnKoks_PrirGaz
    {
        get { return _CoeffOnKoks_PrirGaz; }
        set { _CoeffOnKoks_PrirGaz = value; }
    }

    #endregion
}
