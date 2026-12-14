using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;


namespace UBFBaseLibrary.Models.SlagMode
{
    public class ProjectDownAglo
    {
        [Key]
        public int Id { get; set; }
        public int VariantId { get; set; }
        public string Name { get; set; }
        public double Fe { get; set; }
        public double FeO { get; set; }
        public double Fe2O3 { get; set; }
        public double SiO2 { get; set; }
        public double Al2O3 { get; set; }
        public double CaO { get; set; }
        public double MgO { get; set; }
        public double P { get; set; }
        public double S { get; set; }
        public double MnO { get; set; }
        public double ZnO { get; set; }
        public double Pmpp { get; set; }
        public double H2O { get; set; }
        public double TiO2 { get; set; }
        public double Cr { get; set; }
    }
}
