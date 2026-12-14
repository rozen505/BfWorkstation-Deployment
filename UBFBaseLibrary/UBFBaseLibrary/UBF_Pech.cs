using System;
using System.ComponentModel.DataAnnotations;

namespace UBFBaseLibrary;

public class UBF_Pech
{
    public int NPech { get; set; }

    [Display(Name = "Полезный обьем печи, м<sup>3</sup>")]
    public double VPol { get; set; }

    [Display(Name = "Диаметр горна, м")]
    public double D_Gorn { get; set; }

    [Display(Name = "Диаметр распара, м")]
    public double D_Raspar { get; set; }

    [Display(Name = "Диаметр колошника, м")]
    public double D_Kol { get; set; }

    [Display(Name = "Диаметр фурм, мм")]
    public double D_Furm { get; set; }

    [Display(Name = "Полезная высота печи, м")]
    public double H_Polez { get; set; }

    [Display(Name = "Расстояние от летки до импульсного отверстия, м")]
    public double H_ImpulseHole { get; set; }

    [Display(Name = "Высота горна, м")]
    public double H_Gorn { get; set; }

    [Display(Name = "Высота заплечиков, м")]
    public double H_Zapl { get; set; }

    [Display(Name = "Высота распара, м")]
    public double H_Raspar { get; set; }

    [Display(Name = "Высота шахты, м")]
    public double H_Shahta { get; set; }

    [Display(Name = "Высота колошника, м")]
    public double H_Kol { get; set; }

    [Display(Name = "Высов фурм, мм")]
    public double HFurm { get; set; }

    [Display(Name = "Высота оси фурм")]
    public double H_OFurm { get; set; }

    [Display(Name = "Количество фурм, шт.")]
    public double KolFurm { get; set; }

    [Display(Name = "Тепловые потери доменной печи при интенсивности плавки J=1 (в диапазоне 837-1257), кДж/кг чугуна")]
    public double J0 { get; set; }
}
