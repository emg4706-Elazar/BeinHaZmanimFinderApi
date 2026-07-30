using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Contracts;
using BeinHazmanimFinderAPI.Enums;

namespace BeinHazmanimFinderAPI.Models;

public class ActivityPlace
{
    [Required]
    public int Id { get; set; }

    [Required]
    public Categories Category { get; set; }

    [Required]
    [StringLength(40)]
    public string City { get; set; } = String.Empty;

    [Required]
    [StringLength(50)]
    public string Area { get; set; } = String.Empty;

    [Required]
    public TargetAudiences TargetAudience { get; set; }

    [Required]
    [Range(0, 1000)]
    public decimal PricePerPerson { get; set; }

    [Required]
    [Range(0, 18)]
    public int MinimumAge { get; set; }

    [Required]
    public DateTime AvailableDate { get; set; }

    [Required]
    public bool IsAccessible { get; set; } = false;

    [Required]
    public bool RequiresKashrut { get; set; } = false;

    [StringLength(50)]
    public string? KashrutAuthority { get; set; }
}
