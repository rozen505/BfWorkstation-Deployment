using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonServices.SqlServerDbEntities
{
    [Table("PECH")]
    public class FurnanceView
    {
        [Column("NPech")]
        public byte FurnanceNumber { get; set; }

        [Column("NAMEPECH")]
        public string FurnanceName { get; set; }

        [Column("unit_num")]
        public int UnitNumber { get; set; }

        [Column("unit_numFe")]
        public int UnitNumberFe { get; set; }

        [Column("resource")]
        public string Resource { get; set; }
    }
}
