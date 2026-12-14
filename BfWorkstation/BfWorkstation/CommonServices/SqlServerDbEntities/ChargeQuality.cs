using System.ComponentModel.DataAnnotations.Schema;

namespace CommonServices.SqlServerDbEntities
{
    public class ChargeQuality
    {
        public DateTime Date { get; set; }

        [Column("KodMaterial")]
        public int MaterialCode { get; set; }

        public float? Fe { get; set; }

        public float? FeO { get; set; }

        public float? S { get; set; }

        public float? SiO2 { get; set; }

        public float? CaO { get; set; }

        public float? MgO { get; set; }

        public float? Al2O3 { get; set; }

        public float? TiO2 { get; set; }

        public double? Osn { get; set; }

        public float? P { get; set; }

        public float? Zn { get; set; }

        public float? Cr { get; set; }

        public float? CaF2 { get; set; }

        public float? MnO { get; set; }

        public float? Mn { get; set; }

        public float? H2O { get; set; }

        public float? P_15 { get; set; }

        public float? P_10_15 { get; set; }

        public float? P_5_10 { get; set; }

        public float? P_0_5 { get; set; }
    }
}
