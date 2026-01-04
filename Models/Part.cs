using System.ComponentModel.DataAnnotations;

namespace BlazorSample.Models;

public class Part
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string Brand { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string Model { get; set; } = string.Empty;

    [Range(1900, 2100)]
    public int Year { get; set; }

    [Range(0, 999999)]
    public decimal Cost { get; set; }

    [Range(0, 999999)]
    public decimal Price { get; set; }

    [Range(0, 999999)]
    public int Quantity { get; set; }

    public bool Available { get; set; } = true;

    [MaxLength(260)]
    public string? ImagePath { get; set; }
}
