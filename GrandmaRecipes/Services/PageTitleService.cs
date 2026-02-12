namespace GrandmaRecipes.Web.Services;

public class PageTitleService
{
    public event Action? OnChange;

    private string? _title;

    public string Title
    {
        get => _title;
        set
        {
            _title = value;
            OnChange?.Invoke();
        }
    }
}
