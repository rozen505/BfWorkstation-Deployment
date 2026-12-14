using System.ComponentModel.DataAnnotations.Schema;

namespace CommonServices.SqlServerDbEntities
{
    public class CastIronOutputView
    {
        [Column("Печь")]
        public byte FurnanceNumber { get; set; }

        [Column("Выпуск")]
        public int OutputNumber { get; set; }

        [Column("Начало выпуска")]
        public DateTime StartedAt { get; set; }

        [Column("Окончание выпуска")]
        public DateTime? StoppedAt { get; set; }

        public double? Si { get; set; }

        public double? Mn { get; set; }

        public double? S { get; set; }

        public double? P { get; set; }

        public double? C { get; set; }

        public double? Cr { get; set; }

        public double? Ti { get; set; }

        public double? V { get; set; }

        public double? Ni { get; set; }

        public double? Cu { get; set; }
    }
}
