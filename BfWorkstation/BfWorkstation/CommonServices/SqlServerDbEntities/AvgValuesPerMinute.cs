using System.ComponentModel.DataAnnotations.Schema;

namespace CommonServices.SqlServerDbEntities;

[Table("tbValuesAVGMin")]
public class AvgValuesPerMinute : IAvgValues
{
    [Column("NPech")]
    public byte FurnanceID { get; set; }

    [Column("KodParameter")]
    public int ParameterCode { get; set; }

    public DateTime Timer { get; set; }

    public float? Value { get; set; }
}
