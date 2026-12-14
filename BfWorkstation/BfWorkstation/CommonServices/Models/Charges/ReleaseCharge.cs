namespace CommonServices.Models.Charges;

public class ReleaseCharge
{
    public int FurnaceId { get; set; }

    public DateTime DateBeg { get; set; }

    public DateTime DateEnd { get; set; }

    public SegmentMaterials SegmentMaterials { get; set; }
}