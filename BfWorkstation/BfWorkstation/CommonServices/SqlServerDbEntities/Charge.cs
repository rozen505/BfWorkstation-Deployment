using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonServices.SqlServerDbEntities
{
    public class Charge
    {
        [Column("Data")]
        public DateTime Date { get; set; }

        [Column("NPech")]
        public byte FurnanceNumber {get;set;}

        [Column("Ves")]
        public float Weight { get; set; }

        [Column("MaterialID")]
        public short MaterialCode { get; set; }
    }
}
