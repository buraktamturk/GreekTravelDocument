namespace GreekTravelDocument.Tests;

public class GreekTravelDocumentClientTests : IDisposable
{
    private GreekTravelDocumentClient _client
        = new();

    [Fact]
    public async Task TestGetSinceLastMonth()
    {
        var date = DateOnly.FromDateTime(DateTime.Today.AddMonths(-1));

        var data = await _client
            .GetPageAndPdfInfoAsync(date)
            .ToListAsync(TestContext.Current.CancellationToken);
        
        Assert.NotEmpty(data);
    }

    [Fact]
    public async Task TestGetPdfInfoAsync()
    {
        var pdfInfo = await _client.GetPdfInfoAsync(
            "https://migration.gov.gr/wp-content/uploads/2025/05/02-JUNE-Ανακοίνωση-για-έτοιμες-άδειες-διαμονής.pdf");
        
        Assert.NotNull(pdfInfo);
    }
    
    [Fact(Skip = "Takes too much time")]
    public async Task Test1()
    {
        var pages = await _client
            .GetPagesContainingDocuments()
            .ToListAsync(TestContext.Current.CancellationToken);
        
        Assert.NotNull(pages);
    }

    public void Dispose()
    {
        _client.Dispose();
    }
}