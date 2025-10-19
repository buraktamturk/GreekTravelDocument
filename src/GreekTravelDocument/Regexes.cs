using System.Globalization;
using System.Runtime.InteropServices.JavaScript;
using System.Text.RegularExpressions;

namespace GreekTravelDocument;

public static partial class Regexes
{
    [GeneratedRegex(@"(?<date>\d{1,2}\.\d{2}\.\d{4}) ?(?:(?:\(.{1,3}\))|(?:.&#8217;))?[\.|\:].*?\((?<department>.*)\)", RegexOptions.Singleline)]
    private static partial Regex GetTitleRegex();

    [GeneratedRegex(@"https?://[^\s""<>]+\.pdf", RegexOptions.Singleline)]
    private static partial Regex GetPdfRegex();
    
    [GeneratedRegex(@"\b\d{2}/\d{2}/\d{4}\b", RegexOptions.CultureInvariant)]
    private static partial Regex DocumentAppointmentDateRegex();
    
    [GeneratedRegex(@"(?<caseId>\d{5,6})", RegexOptions.Multiline)]
    private static partial Regex DocumentCaseIdRegex();

    public static bool TryGetAppointmentDate(string text, out DateOnly date)
    {
        var match = DocumentAppointmentDateRegex().Match(text);
        if (!match.Success)
        {
            date = default;
            return false;
        }

        return DateOnly.TryParseExact(text, ["dd/MM/yyyy"], out date);
    }

    public static IEnumerable<int> TryExtractCaseIds(string text)
    {
        return DocumentCaseIdRegex().Matches(text).Select(a => int.Parse(a.Value));
    }

    public static (DateOnly Date, string Department) ParseTitle(string title)
    {
        var result = GetTitleRegex().Match(title);
        if (!result.Success)
            throw new InvalidOperationException("Unexpected title: " + title);

        var dateString = result.Groups["date"].Value.Trim();
        if (!DateOnly.TryParseExact(dateString, ["dd.MM.yyyy", "d.MM.yyyy"], CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var date))
            throw new InvalidOperationException("Invalid date: " + dateString);
                    
        var department = result.Groups["department"].Value;
        
        return (date, department);
    }

    public static string GetPdfLink(string content)
    {
        var result = GetPdfRegex().Match(content);
        if (!result.Success)
            throw new InvalidOperationException("Unable to find PDF in: " + content);
        
        return result.Value;
    }
}