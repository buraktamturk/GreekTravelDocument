namespace GreekTravelDocument.Models;

public record PdfInfo
{
    public required string TextContent { get; init; }
    
    public DateOnly? AppointmentDate { get; init; }
    
    public required IReadOnlySet<int> CaseIDs { get; init; }
}

public record PageAndPdfInfo(Page page, PdfInfo pdfInfo);