namespace GreekTravelDocument.Models;

public record WpPage
{
    public required int id { get; init; }
    
    public required Html title { get; init; }
    
    public required Html content { get; init; }
    
    public required IReadOnlyCollection<int> categories { get; init; }
    
    public required IReadOnlyCollection<int> tags { get; init; }
    
    public required IReadOnlyCollection<string> class_list { get; init; }
}

public record Html(string rendered);
