using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonServices.NpgDbEntities
{
    public class AvgDataPerFurnance
    {
        [Column(TypeName = "timestamp")]
        public DateTime StartedAt { get; set; }

        public int FurnanceID { get; set; }

        [ForeignKey(nameof(FurnanceID))]
        public Furnance Furnance { get; set; }

        public PeriodType Period { get; set; }

        #region PeripheralGas

        public double? PeripheralGas1Temp { get; set; }

        public double? PeripheralGas2Temp { get; set; }

        public double? PeripheralGas3Temp { get; set; }

        public double? PeripheralGas4Temp { get; set; }

        public double? PeripheralGas5Temp { get; set; }

        public double? PeripheralGas6Temp { get; set; }

        #endregion

        #region Coulter Gas

        public double? CoulterGas1Temp { get; set; }

        public double? CoulterGas2Temp { get; set; }

        public double? CoulterGas3Temp { get; set; }

        public double? CoulterGas4Temp { get; set; }

        public double? CoulterGasCO { get; set; }

        public double? CoulterGasCO2 { get; set; }

        public double? CoulterGasH2 { get; set; }

        public double? CoulterGasPres { get; set; }

        public double? CoulterGasOutput { get; set; }


        #endregion

        #region Hot Blast

        public double? HotBlastRashod { get; set; }

        public double? HotBlastTemp { get; set; }

        public double? HotBlastO2 { get; set; }

        public double? HotBlastSteamFlow { get; set; }

        public double? HotBlastPres { get; set; }

        #endregion

        public double? NaturalGasFlow { get; set; }

        public double? CommonPresDiff { get; set; }

        #region Fill Level

        public double? FillLevelWest { get; set; }

        public double? FillLevelEast { get; set; }

        #endregion
    }
}
