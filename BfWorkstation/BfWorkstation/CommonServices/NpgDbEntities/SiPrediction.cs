using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CommonServices.NpgDbEntities;

public class SiPrediction
{
    [Key]
    public int Id { get; set; }
    
    public DateTime DateBeg { get; set; }
    
    public DateTime DateEnd { get; set; }
    
    [DataType("Reference")]
    public Furnance Furnace { get; set; }
    
    [ForeignKey(nameof(Furnace))]
    public int FurnaceId { get; set; }

    public double Mass { get; set; }

    public double FeMass { get; set; }

    public double CaOMass { get; set; }
    
    public double SiO2Mass { get; set; }
    
    public double Al2O3Mass { get; set; }
    
    public double MgOMass { get; set; }

    public string MaterialType { get; set; }

    public DateTime DateBegOborot { get; set; }
    
    public DateTime DateEndOborot { get; set; }
    
    public int Oborot { get; set; }
    
    public int OborotMinutes { get; set; }
}