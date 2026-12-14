using System;
using System.ComponentModel.DataAnnotations;

namespace UBFBaseLibrary;

public class UBF_PrirGaz
{    
    [Display(Name = "Состав природного газа: CH4, %")]
    public double CH4_in_prir_gaz { get; set; }

    [Display(Name = "Состав природного газа: C2H6, %")]         
    public double C2H6_in_prir_gaz { get; set; }

    [Display(Name = "Состав природного газа: CO2, %")]         
    public double CO2_in_prir_gaz { get; set; }

    [Display(Name = "Содержание С в природном газе (состоит из одного СН4), м3/м3")]         
    public double C_prir_gaz { get; set; }

    [Display(Name = "Содержание Н2 в природном газе (состоит из одного СН4), м3/м3")]       
    public double H2_prir_gaz { get; set; }
}
