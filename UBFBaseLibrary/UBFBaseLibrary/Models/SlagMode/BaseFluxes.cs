using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;


namespace UBFBaseLibrary.Models.SlagMode
{
    public class BaseFluxes
    {
        [Key]
        public int Id { get; set; }
        
        public byte Type { get; set; }

        public string Name { get; set; }

        public double Rashod { get; set; }

        public double TiO2 { get; set; }

        public double CaO { get; set; }

        public double SiO2 { get; set; }

        public double Al2O3 { get; set; }

        public double MgO { get; set; } 

        public double MnO { get; set; }

        public double S { get; set; }
    }
}
