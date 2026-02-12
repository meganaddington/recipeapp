namespace GrandmaRecipes.Application.Models;

public class RecipeQuery
{
    public string? Q { get; set; }             // search text for title/description
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 12;

    public string Sort { get; set; } = "newest"; // "newest" | "title"
}
