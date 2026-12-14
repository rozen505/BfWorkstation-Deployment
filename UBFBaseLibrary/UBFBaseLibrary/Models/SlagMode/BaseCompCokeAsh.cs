using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;


namespace UBFBaseLibrary.Models.SlagMode
{
    public class BaseCompCokeAsh
    {
        [Key]
        public int Id { get; set; }

        public double Fe { get; set; }
        public double CaO { get; set; }
        public double SiO2 { get; set; }
        public double Al2O3 { get; set; }
        public double MgO { get; set; }
    }
}
