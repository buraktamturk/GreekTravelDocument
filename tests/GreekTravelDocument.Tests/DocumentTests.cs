
namespace GreekTravelDocument.Tests;

public class DocumentTests : IDisposable
{
    private readonly GreekTravelDocumentClient _client
        = new();

    private readonly DateOnly startDate
        = DateOnly.FromDateTime(DateTime.Today.AddMonths(-1));

    [Fact]
    public async Task TestCasePerson1()
    {
        const int CASE_NUMBER = 156_138;
        
        var document = await _client.GetPageAndPdfInfoAsync(startDate: startDate)
            .Where(a => a.pdfInfo.CaseIDs.Contains(CASE_NUMBER))
            .ToListAsync(TestContext.Current.CancellationToken);

        if (document.Count > 0)
        {
            var appointment = document.First();
            Assert.Fail($"New appointment (Person 1):\n{appointment.page.Title}\n{appointment.pdfInfo.TextContent}");
        }
        
        Assert.Empty(document);
    }
    
    [Fact]
    public async Task TestCasePerson2()
    {
        const int CASE_NUMBER = 218_321;
        
        var document = await _client.GetPageAndPdfInfoAsync(startDate: startDate)
            .Where(a => a.pdfInfo.CaseIDs.Contains(CASE_NUMBER))
            .ToListAsync(TestContext.Current.CancellationToken);

        if (document.Count > 0)
        {
            var appointment = document.First();
            Assert.Fail($"New appointment (Person 2):\n{appointment.page.Title}\n{appointment.pdfInfo.TextContent}");
        }
        
        Assert.Empty(document);
    }
    
    [Fact]
    public async Task TestCasePerson3()
    {
        const int CASE_NUMBER = 571_746;
        
        var document = await _client.GetPageAndPdfInfoAsync(startDate: startDate)
            .Where(a => a.pdfInfo.CaseIDs.Contains(CASE_NUMBER))
            .ToListAsync(TestContext.Current.CancellationToken);

        if (document.Count > 0)
        {
            var appointment = document.First();
            Assert.Fail($"New appointment (Person 3):\n{appointment.page.Title}\n{appointment.pdfInfo.TextContent}");
        }
        
        Assert.Empty(document);
    }

    public void Dispose()
    {
        _client.Dispose();
    }
}