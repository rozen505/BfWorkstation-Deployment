namespace CommonServices.SqlServerDbEntities;

public interface IAvgValues
{
    public byte FurnanceID { get; set; }

    public int ParameterCode { get; set; }

    public DateTime Timer { get; set; }

    public float? Value { get; set; }
}
