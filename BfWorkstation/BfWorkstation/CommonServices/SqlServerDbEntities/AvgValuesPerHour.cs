using System.ComponentModel.DataAnnotations.Schema;

namespace CommonServices.SqlServerDbEntities;

[Table("tbValuesAVGHour")]
public class AvgValuesPerHour : IAvgValues
{
    [Column("NPech")]
    public byte FurnanceID { get; set; }

    [Column("KodParameter")]
    public int ParameterCode { get; set; }

    public DateTime Timer { get; set; }

    public float? Value { get; set; }
}
