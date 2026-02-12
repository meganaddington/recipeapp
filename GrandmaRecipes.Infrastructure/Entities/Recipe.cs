
namespace GrandmaRecipes.Infrastructure.Entities;

public class Recipe
{
    public Guid RecipeId { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }

    // store the image path
    public string ImagePath {  get; set; }
    public string? Instructions { get; set; }
    //Created date in UTC
    public DateTime CreatedDateUtc { get; set; }

    //An alternative might be to store some JSON or ingredients as a string value instead. Because I wanted to allow ingredient searching chose this approach.
    public List<Ingredient> Ingredients { get; set; } = new();
}
