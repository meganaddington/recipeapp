namespace GrandmaRecipes.Application.Models;

public class RecipeDetailsDto
{
    public Guid RecipeId { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public string? ImagePath { get; set; }
    public string? Instructions { get; set; } = "";
    public DateTime CreatedDateUtc { get; set; }

    public List<IngredientModel> Ingredients { get; set; } = new();
}
