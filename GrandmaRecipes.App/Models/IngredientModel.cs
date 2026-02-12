using System.ComponentModel.DataAnnotations;

namespace GrandmaRecipes.Application.Models;

public class IngredientModel
{
    [Required, MaxLength(200)]
    public string Name { get; set; } = "";

    [MaxLength(100)]
    public string? Quantity { get; set; }

    public int SortOrder { get; set; }
}
