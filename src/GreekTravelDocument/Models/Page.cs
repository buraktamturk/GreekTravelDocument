namespace GreekTravelDocument.Models;

public enum PageType
{
    PASSPORT = 1,
    ID = 2
}

public record Page
{
    public required string Title { get; init; }
    
    public required PageType Type { get; init; }
    
    public DateOnly? Date { get; init; }
    
    public required string Department { get; init; }
    
    public required string PdfLink { get; init; }
}
