using Microsoft.EntityFrameworkCore;
using GrandmaRecipes.Infrastructure.Entities;

namespace GrandmaRecipes.Infrastructure;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    #region Recipe Contexts
    public DbSet<Recipe> Recipes { get; set; }
    public DbSet<Ingredient> Ingredients { get; set;}
    #endregion

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Recipe>(e =>
        {
            e.HasKey(r => r.RecipeId);
            e.Property(x => x.Title).IsRequired(); //Recipe is required to have a title
            e.Property(x => x.Description).HasMaxLength(1000); // max length is 1000 characters to keep it small.

            //indexes improve performance, title seems like a good canidate for an index
            e.HasIndex(r => r.Title);

            //Set the created date automatically so don't have to remember to do it in code. Part of EntityFramework SQL Server. If not using that need to do it in code.
            e.Property(r => r.CreatedDateUtc).HasDefaultValueSql("GETUTCDATE()");

            //if you delete the recipe, the ingredients are also removed.
            e.HasMany(x => x.Ingredients)
             .WithOne(x => x.Recipe)
             .HasForeignKey(x => x.RecipeId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Ingredient>(e =>
        {
            e.HasKey(x => x.IngredientId);
            e.Property(x => x.Name).HasMaxLength(200).IsRequired();
            e.Property(x => x.Quantity).HasMaxLength(100);

            //composite index to improve performance when loading ingredients for the recipe and using a sort order
            e.HasIndex(x => new { x.RecipeId, x.SortOrder });
        });
    }
}
