
using System.ComponentModel.DataAnnotations;

namespace GrandmaRecipes.Application.Models;

public class RecipeCreateModel
{
    [Required, MaxLength(200)]
    public string Title { get; set; } = "";

    [MaxLength(1000)]
    public string? Description { get; set; }

    public string? Instructions { get; set; } = "";

    [MinLength(1, ErrorMessage = "Please add at least one ingredient.")]
    public List<IngredientModel> Ingredients { get; set; } = new();

    // store path after upload
    public string? ImagePath { get; set; }
}
