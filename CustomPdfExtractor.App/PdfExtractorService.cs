using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;

namespace CustomPdfExtractor.App
{
    public interface IPdfExtractorService
    {
        IAsyncEnumerable<PageTextResult> ExtractTextAsync(string filePath, CancellationToken cancellationToken = default);
    }

    public class PdfExtractorService : IPdfExtractorService
    {
        public async IAsyncEnumerable<PageTextResult> ExtractTextAsync(string filePath, [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
            {
                throw new FileNotFoundException("The specified PDF file was not found.", filePath);
            }

            using var document = PdfDocument.Open(filePath);

            foreach (var page in document.GetPages())
            {
                cancellationToken.ThrowIfCancellationRequested();

                // Offload geometric and layout parsing to the thread pool
                var result = await Task.Run(() => 
                {
                    var extractedText = ContentOrderTextExtractor.GetText(page);

                    return new PageTextResult
                    {
                        PageNumber = page.Number,
                        Text = extractedText,
                        Width = page.Width,
                        Height = page.Height
                    };
                }, cancellationToken);

                yield return result;
            }
        }
    }
}