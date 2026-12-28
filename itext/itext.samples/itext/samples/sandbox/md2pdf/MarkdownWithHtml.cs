using System.IO;
using iText.Markdown2pdf;
using iText.Markdown2pdf.Output;

namespace iText.Samples.Sandbox.Md2pdf
{
    /// <summary>
    /// Converts Markdown containing inline HTML and an HTML block to PDF.
    /// </summary>
    public class MarkdownWithHtml
    {
        public static readonly string DEST = "results/sandbox/md2pdf/markdown_with_html.pdf";
        private static readonly string RESOURCE_FOLDER = "../../../resources/md2pdf/";

        public static void Main(string[] args)
        {
            new FileInfo(DEST).Directory.Create();
            new MarkdownWithHtml().ManipulatePdf(DEST);
        }

        public void ManipulatePdf(string dest)
        {
            MarkdownConverterProperties converterProperties = new MarkdownConverterProperties()
                    .SetBaseUri(RESOURCE_FOLDER);
            ExtendedWriterProperties writerProperties = new ExtendedWriterProperties();
            using (FileStream markdown = File.OpenRead(RESOURCE_FOLDER + "markdown_with_html.md"))
            using (FileStream pdf = File.Create(dest))
            {
                MarkdownConverter.ConvertToPdf(markdown, pdf, converterProperties, writerProperties);
            }
        }
    }
}
