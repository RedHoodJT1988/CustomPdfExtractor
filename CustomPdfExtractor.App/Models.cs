namespace CustomPdfExtractor.App
{
    public class PageTextResult
    {
        public int PageNumber { get; set; }
        public string Text { get; set; } = string.Empty;
        public double Width { get; set; }
        public double Height { get; set; }
    }
}