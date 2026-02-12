namespace GrandmaRecipes.Application.Contracts;
/// <summary>
/// for storing images in wwwroot/uploads. though in a real world scenario would probably utilize azure blob storage since
/// </summary>
public interface IImageStorage
{
    Task<string> SaveRecipeImageAsync(Stream content, string fileName, string contentType, CancellationToken ct = default);
    Task DeleteImageIfExistsAsync(string? imagePath, CancellationToken ct = default);
}
