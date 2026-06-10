# CustomPdfExtractor

A small .NET console application to extract text from PDF files page by page using the `PdfPig` library.

## Overview

This project demonstrates a lightweight PDF extraction tool that:
- accepts a PDF file path as a command-line argument
- reads the PDF using `UglyToad.PdfPig`
- extracts text in content order per page
- prints page metadata and text to the console
- supports graceful cancellation with `Ctrl+C`

## Project Structure

- `CustomPdfExtractor.App/CustomPdfExtractor.App.csproj` - .NET 10 console application project file
- `CustomPdfExtractor.App/Program.cs` - entry point and command-line handling
- `CustomPdfExtractor.App/PdfExtractorService.cs` - PDF extraction service implementation
- `CustomPdfExtractor.App/Models.cs` - data model for extracted page results

## Requirements

- .NET 10 SDK or later
- `PdfPig` package (referenced in project)

## Build and Run

From the project folder:

```powershell
cd CustomPdfExtractor.App
dotnet run -- "..\Web Development with Blazor-4th edition.pdf"
```

Replace the sample file path with the path to your PDF file.

## Usage

```powershell
dotnet run -- <path-to-pdf-file>
```

Example:

```powershell
dotnet run -- "C:\Documents\example.pdf"
```

If no file path is provided, the application prints usage instructions.

## How It Works

- `Program.Main` validates the input arguments and creates `PdfExtractorService`.
- `PdfExtractorService.ExtractTextAsync` opens the PDF file and iterates pages.
- Text is extracted using `ContentOrderTextExtractor.GetText(page)`.
- Each page is yielded as a `PageTextResult` containing page number, text, width, and height.
- Output is displayed in the console with page separators.

## Cancellation

Press `Ctrl+C` while extraction is running to cancel the operation cleanly.

## Notes

- The project targets `net10.0`.
- `PdfPig` is used to parse PDF content and handle page layout extraction.
