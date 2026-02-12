namespace GrandmaRecipes.Application.Models;

public class RecipeListItem
{
    public Guid RecipeId { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public string? ImagePath { get; set; }
    public DateTime CreatedDateUtc { get; set; }
}
