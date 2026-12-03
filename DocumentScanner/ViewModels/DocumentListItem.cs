namespace DocumentScanner.ViewModels;

public class DocumentListItem
{
    public Guid Id { get; init; }
    public string Title { get; init; } = "";
    public int PageCount { get; init; }
    public ImageSource? Thumbnail { get; init; }

    public string PageSummary => PageCount == 1 ? "1 page" : $"{PageCount} pages";
}