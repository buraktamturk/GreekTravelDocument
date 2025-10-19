using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text;
using GreekTravelDocument.Models;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Kernel.Pdf.Canvas.Parser.Listener;

namespace GreekTravelDocument;

public sealed class GreekTravelDocumentClient : IDisposable
{
    private readonly HttpClient _client;
    
    public GreekTravelDocumentClient()
    {
        _client = new HttpClient()
        {
            BaseAddress = new Uri("https://migration.gov.gr/")
        };
    }

    public async IAsyncEnumerable<PageAndPdfInfo> GetPageAndPdfInfoAsync(DateOnly? startDate = null, int maxConcurrency = 16)
    {
        using var semaphore = new SemaphoreSlim(maxConcurrency, maxConcurrency);
        var tasks = new List<Task<PageAndPdfInfo>>();
    
        await foreach (var pageAndPdf in GetPagesContainingDocuments(startDate))
        {
            await semaphore.WaitAsync();
        
            var task = Task.Run(async () =>
            {
                try
                {
                    var pdf = await GetPdfInfoAsync(pageAndPdf.PdfLink);
                    return new PageAndPdfInfo(pageAndPdf, pdf);
                }
                finally
                {
                    semaphore.Release();
                }
            });
        
            tasks.Add(task);
        }
    
        foreach (var task in tasks)
        {
            yield return await task;
        }
    }

    public async Task<PdfInfo> GetPdfInfoAsync(string url)
    {
        await using var response = await _client.GetStreamAsync(url);

        using var reader = new PdfDocument(new PdfReader(response));
        var text = new StringBuilder();
        for (var i = 1; i <= reader.GetNumberOfPages(); i++)
        {
            var its = new LocationTextExtractionStrategy();
            var thePage = PdfTextExtractor.GetTextFromPage(reader.GetPage(i), its);
            text.AppendLine(thePage);
        }

        var content = text.ToString();
        return new PdfInfo()
        {
            CaseIDs = Regexes.TryExtractCaseIds(content).ToHashSet(),
            AppointmentDate = Regexes.TryGetAppointmentDate(content, out var date) ? date : null,
            TextContent = content,
        };
    }

    public IAsyncEnumerable<Page> GetPagesContainingDocuments(DateOnly? startDate = null)
    {
        return GetPagesContainingDocumentsInner();

        async IAsyncEnumerable<Page> GetPagesContainingDocumentsInner([EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            var page = 1;

            while (!cancellationToken.IsCancellationRequested)
            {
                using var response = await _client.GetAsync($"/wp-json/wp/v2/posts/?categories=373&per_page=100&page={page}{(startDate is {} d ? $"&after={d:yyyy-MM-dd}T00:00:00Z" : "")}",
                    HttpCompletionOption.ResponseHeadersRead, cancellationToken);
                response.EnsureSuccessStatusCode();

                if (!response.Headers.TryGetValues("X-WP-TotalPages", out var totalPages))
                    throw new InvalidOperationException("No total pages returned");

                if (!int.TryParse(totalPages.First(), out var totalPagesCount))
                    throw new InvalidOperationException("Total pages count is not a number");

                await foreach (var item in response.Content.ReadFromJsonAsAsyncEnumerable<WpPage>(SourceGenerationContext.Default.WpPage).WithCancellation(cancellationToken))
                {
                    // if (!item.title.rendered.Contains("."))
                    //     continue;
                    
                    if (item!.tags.Contains(371))
                        continue;
                    
                    var (date, department) = Regexes.ParseTitle(item.title.rendered);
                    var pdfLink = Regexes.GetPdfLink(item.content.rendered);
                    
                    yield return new Page()
                    {
                        Date = date,
                        Department = department,
                        Title = item.title.rendered,
                        PdfLink = pdfLink,
                        Type = item.tags.Contains(371) ?
                            PageType.PASSPORT : item.tags.Contains(387) ? PageType.ID :
                                throw new InvalidOperationException("Page contains unknown tag: " + string.Join(", ", item.tags)),
                    };
                }

                if (page++ >= totalPagesCount)
                    yield break;
            }
        }
    }

    public void Dispose()
    {
        _client.Dispose();
    }
}