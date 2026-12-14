using CommonServices.NpgDbEntities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonServices.SqlServerDbEntities
{
    [Table("NSIMATERIAL")]
    public class Material
    {
        [Column("KODMATERIAL")]
        public short Code { get; set; }

        [Column("NAMEMATERIAL")]
        public string Name { get; set; }

        [Column("TYPEMATERIAL")]
        public MaterialType MaterialType { get; set; }
    }
}
