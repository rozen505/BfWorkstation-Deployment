using System.ComponentModel.DataAnnotations;

namespace CommonServices.NpgDbEntities;

public class Material
{
    [Key]
    public int Code { get; set; }

    public string Name { get; set; }

    public MaterialType MaterialType { get; set; }
}
