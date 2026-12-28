using System.IO;
using iText.Markdown2pdf;
using iText.Markdown2pdf.Output;

namespace iText.Samples.Sandbox.Md2pdf
{
    /// <summary>
    /// Converts Markdown headings, a table, code, a list and an image to PDF.
    /// </summary>
    public class SimpleMarkdownToPdf
    {
        public static readonly string DEST = "results/sandbox/md2pdf/simple_markdown.pdf";
        private static readonly string RESOURCE_FOLDER = "../../../resources/md2pdf/";

        public static void Main(string[] args)
        {
            new FileInfo(DEST).Directory.Create();
            new SimpleMarkdownToPdf().ManipulatePdf(DEST);
        }

        public void ManipulatePdf(string dest)
        {
            MarkdownConverterProperties converterProperties = new MarkdownConverterProperties()
                    .SetBaseUri(RESOURCE_FOLDER);
            ExtendedWriterProperties writerProperties = new ExtendedWriterProperties();
            using (FileStream markdown = File.OpenRead(RESOURCE_FOLDER + "simple_markdown.md"))
            using (FileStream pdf = File.Create(dest))
            {
                MarkdownConverter.ConvertToPdf(markdown, pdf, converterProperties, writerProperties);
            }
        }
    }
}
