using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonServices.SqlServerDbEntities
{
    public class VipuskInfoView
    {
        [Column("Печь")]
        public byte FurnanceNumber { get; set; }

        [Column("Выпуск")]
        public int OutputNumber { get; set; }

        [Column("Лётка")]
        public byte? Letka { get; set; }

        [Column("Начало выпуска")]
        public DateTime StartedAt { get; set; }

        [Column("Окончание выпуска")]
        public DateTime? StoppedAt { get; set; }

        [Column("Чугун, т")]
        public float? ChugunWeight { get; set; }

        [Column("Выход шлака, т")]
        public float? SlagWeight { get; set; }
    }
}
