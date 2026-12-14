using System.ComponentModel.DataAnnotations;

namespace CommonServices.NpgDbEntities;

public class AsutpPrediction
{
    [Key]
    public int Id { get; set; }
    
    public DateTime DateBeg { get; set; }
    
    public DateTime DateEnd { get; set; }
    
    public int FurnaceId { get; set; }
    
    public double BlastFlowRate { get; set; }

    public double BlastOxygenContent { get; set; }
    
    public double BlastTemperature { get; set; }
    
    public double NaturalGasFlow { get; set; }
    
    public double BlastHumidity { get; set; }
    
    public double OreLoad { get; set; }
    
    public double GasSharePercent { get; set; }
    
    public double HearthGasOutput { get; set; }
    
    public double HeatIndex { get; set; } 
    
    public DateTime DateBegOborot { get; set; }
    
    public DateTime DateEndOborot { get; set; }
    
    public int Oborot { get; set; }
    
    public int OborotMinutes { get; set; }
}