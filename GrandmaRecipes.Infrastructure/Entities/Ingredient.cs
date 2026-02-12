

namespace GrandmaRecipes.Infrastructure.Entities;

public class Ingredient
{
    public Guid IngredientId { get; set; }
    public Guid RecipeId { get; set; }
    public Recipe Recipe { get; set; }

    public string Name { get; set; } = null!; //ingredients always at least need a name.
    public string? Quantity { get; set; } //amount of the ingredient, should be a string because sometimes it's things like 'a pinch'
    public int SortOrder {  get; set; } // preserve order the ingredients were entered
}
