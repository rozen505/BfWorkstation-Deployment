using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonServices.SqlServerDbEntities
{
    public class SlagOutputView
    {
        [Column("Печь")]
        public byte FurnanceNumber { get; set; }

        [Column("Выпуск")]
        public int OutputNumber { get; set; }

        public int Count { get; set; }

        [Column("Начало выпуска")]
        public DateTime StartedAt { get; set; }

        [Column("Окончание выпуска")]
        public DateTime? StoppedAt { get; set; }

        public double? S { get; set; }

        public double? SiO2 { get; set; }

        public double? TiO2 { get; set; }

        public double? Al2O3 { get; set; }

        public double? CaO { get; set; }

        public double? FeO { get; set; }

        public double? K2O { get; set; }

        public double? MgO { get; set; }

        public double? MnO { get; set; }

        public double? NaO { get; set; }

        [Column("Осн1")]
        public double? Base1 { get; set; }

        [Column("Осн2")]
        public double? Base2 { get; set; }

        [Column("Осн3")]
        public double? Base3 { get; set; }

        [Column("(TiO2)/[Ti]")]
        public double? TiO2_Ti { get; set; }

        [Column("(NaO)+(K2O)")]
        public double? NaO_And_K2O { get; set; }
    }
}
