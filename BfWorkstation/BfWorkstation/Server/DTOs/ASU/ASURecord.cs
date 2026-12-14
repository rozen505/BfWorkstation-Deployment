namespace Server.DTOs.ASU
{
    public class ASURecord
    {
        public string StartedAt { get; set; }

        public double? PeripheralGas1Temp { get; set; }

        public double? PeripheralGas2Temp { get; set; }

        public double? PeripheralGas3Temp { get; set; }

        public double? PeripheralGas4Temp { get; set; }

        public double? PeripheralGas5Temp { get; set; }

        public double? PeripheralGas6Temp { get; set; }

        public double? CoulterGas1Temp { get; set; }

        public double? CoulterGas2Temp { get; set; }

        public double? CoulterGas3Temp { get; set; }

        public double? CoulterGas4Temp { get; set; }

        public double? CoulterGasCO { get; set; }

        public double? CoulterGasCO2 { get; set; }

        public double? CoulterGasH2 { get; set; }

        public double? CoulterGasPres { get; set; }

        public double? CoulterGasOutput { get; set; }

        public double? HotBlastRashod { get; set; }

        public double? HotBlastTemp { get; set; }

        public double? HotBlastO2 { get; set; }

        public double? HotBlastSteamFlow { get; set; }

        public double? HotBlastPres { get; set; }

        public double? NaturalGasFlow { get; set; }

        public double? CommonPresDiff { get; set; }

        public double? FillLevelWest { get; set; }

        public double? FillLevelEast { get; set; }
    }
}