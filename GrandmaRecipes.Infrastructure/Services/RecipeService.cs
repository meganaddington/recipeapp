
using GrandmaRecipes.Application.Contracts;
using GrandmaRecipes.Application.Models;
using GrandmaRecipes.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace GrandmaRecipes.Infrastructure.Services;

/// <summary>
/// Repository for the recipes
/// </summary>
public class RecipeService : IRecipeService
{
    private readonly AppDbContext _db;

    /// <summary>
    /// In a real world scenario I would probably add logging and app insights stuff here too.
    /// </summary>
    /// <param name="db"></param>
    public RecipeService(AppDbContext db)
    { 
        _db = db;
    }

    public async Task<Guid> CreateAsync(RecipeCreateModel model, CancellationToken ct= default)
    {
        var recipe = new Recipe
        {
            RecipeId = Guid.NewGuid(),
            Title = model.Title,
            Description = model.Description,
            Instructions = model.Instructions,
            ImagePath = model.ImagePath ?? "/uploads/emptyplate.jpg" //default image I found from free vector service.
        };

        recipe.Ingredients = model.Ingredients
            .Select((i, idx) => new Ingredient
            {
                IngredientId = Guid.NewGuid(),
                RecipeId = recipe.RecipeId,
                Name = i.Name,
                Quantity = i.Quantity,
                SortOrder = idx
            })
            .ToList();

        _db.Recipes.Add(recipe);

        await _db.SaveChangesAsync(ct);

        return recipe.RecipeId;
    }

    public async Task<RecipeDetailsDto?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var recipe = await _db.Recipes
            .AsNoTracking()
            .Include(r => r.Ingredients)
            .FirstOrDefaultAsync(r => r.RecipeId == id);

        if (recipe == null)
            return null;

        return new RecipeDetailsDto
        {
            RecipeId = recipe.RecipeId,
            Title = recipe.Title,
            Description = recipe.Description,
            ImagePath = recipe.ImagePath,
            Instructions = recipe.Instructions,
            CreatedDateUtc = DateTime.UtcNow,

            Ingredients = recipe.Ingredients
            .OrderBy(i => i.SortOrder)
            .Select(i => new IngredientModel
            {
                Name = i.Name,
                Quantity = i.Quantity,
                SortOrder = i.SortOrder
            })
            .ToList()
        };
    }

    public async Task<PagedResult<RecipeListItem>> SearchAsync(RecipeQuery query, CancellationToken ct)
    {
        // Normalize paging inputs. Can't go below 0
        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.PageSize < 1 ? 12 : query.PageSize;
        if (pageSize > 50) pageSize = 50; // safety cap

        IQueryable<Recipe> recipes = _db.Recipes.AsNoTracking(); //asnotracking is a performance enhancer, says 'just load it, I'm only reading it'

        // Filter by search term (Title OR Description)
        if (!string.IsNullOrWhiteSpace(query.Q))
        {
            var q = query.Q.Trim();

            recipes = recipes.Where(r =>
                r.Title.Contains(q) ||
                (r.Description != null && r.Description.Contains(q)));
        }

        // Sorting
        recipes = query.Sort?.ToLowerInvariant() switch
        {
            "title" => recipes.OrderBy(r => r.Title),
            _ => recipes.OrderByDescending(r => r.CreatedDateUtc) // default newest
        };

        var totalCount = await recipes.CountAsync(ct);

        // Page results
        var items = await recipes
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(r => new RecipeListItem
            {
                RecipeId = r.RecipeId,
                Title = r.Title,
                Description = r.Description,
                ImagePath = r.ImagePath,
                CreatedDateUtc = r.CreatedDateUtc,
            })
            .ToListAsync(ct);

        return new PagedResult<RecipeListItem>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }
}
