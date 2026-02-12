
using GrandmaRecipes.Application.Models;

namespace GrandmaRecipes.Application.Contracts;

public interface IRecipeService
{
    // create/search/detail methods here
    Task<Guid> CreateAsync (RecipeCreateModel model, CancellationToken ct = default);
    Task<PagedResult<RecipeListItem>> SearchAsync(RecipeQuery query, CancellationToken ct = default);
    Task<RecipeDetailsDto?> GetByIdAsync(Guid id, CancellationToken ct = default);
}
