using System.ComponentModel.DataAnnotations;

namespace Server.Models;

public class FurnaceDateFilter
{
    public DateTime From { get; set; }

    public DateTime? To { get; set; }

    public DateOnly[]? ExcludedDates { get; set; }

    [Required]
    [Range(1, 10)]

    public int FurnanceNumber { get; set; }
}
