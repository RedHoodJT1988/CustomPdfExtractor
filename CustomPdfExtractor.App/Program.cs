using System;
using  System.Threading;
using System.Threading.Tasks;

namespace CustomPdfExtractor.App
{
    class Program
    {
        static async Task Main(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("Usage: dotnet run -- <path-to-pdf-file>");
                return;
            }

            string pdfPath = args[0];
            IPdfExtractorService extractor = new PdfExtractorService();
            using var cts = new CancellationTokenSource();

            // Handle graceful cancellation on Ctrl+C
            Console.CancelKeyPress += (sender, e) =>
            {
                e.Cancel = true;
                cts.Cancel();
                Console.WriteLine("\nExtraction cancelled by user.");
            };

            Console.WriteLine($"Processing Document: {pdfPath}\n");

            try
            {
                await foreach (var pageResult in extractor.ExtractTextAsync(pdfPath, cts.Token))
                {
                    Console.WriteLine($"--- Page {pageResult.PageNumber} ({pageResult.Width:F1}x{pageResult.Height:F1} pts)");
                    Console.WriteLine(pageResult.Text);
                    Console.WriteLine(new string('-', 30));
                }

                Console.WriteLine("Extraction completed successfully.");
            }
            catch (OperationCanceledException)
            {
                // Handled via CanelKeyPress block
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during processing: {ex.Message}");
            }
        }
    }
}