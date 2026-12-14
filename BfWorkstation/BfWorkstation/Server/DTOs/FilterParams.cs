using System.ComponentModel.DataAnnotations;

namespace Server.DTOs
{
    public class FilterParams
    {
        public DateTime From { get; set; }

        public DateTime? To { get; set; }

        public DateOnly[]? ExcludedDates { get; set; }

        [Required]
        [Range(1, 10)]

        public int FurnanceNumber { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int Offset { get; set; }

        [Required]
        [Range(1, int.MaxValue)]

        public int Count { get; set; }

        [Required]
        public Grouping Grouping { get; set; }

        public string? SortingProperty { get; set; }

        [EnumDataType(typeof(SortOrder))]
        public string? SortingOrder { get; set; }
    }
}
