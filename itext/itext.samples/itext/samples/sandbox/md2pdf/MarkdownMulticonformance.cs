using System.IO;
using iText.Kernel.Pdf;
using iText.Markdown2pdf;
using iText.Markdown2pdf.Output;

namespace iText.Samples.Sandbox.Md2pdf
{
    /// <summary>
    /// Creates a PDF conforming to PDF/A-4 and PDF/UA-2 from Markdown.
    /// </summary>
    public class MarkdownMulticonformance
    {
        public static readonly string DEST = "results/sandbox/md2pdf/markdown_multiconformance.pdf";
        private static readonly string RESOURCE_FOLDER = "../../../resources/md2pdf/";

        public static void Main(string[] args)
        {
            new FileInfo(DEST).Directory.Create();
            new MarkdownMulticonformance().ManipulatePdf(DEST);
        }

        public void ManipulatePdf(string dest)
        {
            MarkdownConverterProperties converterProperties = new MarkdownConverterProperties()
                    .SetBaseUri(RESOURCE_FOLDER);
            ExtendedWriterProperties writerProperties = new ExtendedWriterProperties();
            using (FileStream icc = File.OpenRead("../../../resources/data/sRGB_CS_profile.icm"))
            using (FileStream markdown = File.OpenRead(RESOURCE_FOLDER + "markdown_multiconformance.md"))
            using (FileStream pdf = File.Create(dest))
            {
                PdfOutputIntent outputIntent = new PdfOutputIntent("Custom", "", "http://www.color.org",
                        "sRGB IEC61966-2.1", icc);
                // Both standards use PDF 2.0. md2pdf configures the checks and metadata for both.
                writerProperties.SetConformanceList(
                        new PdfAConformanceDefinition(PdfAConformance.PDF_A_4, () => outputIntent),
                        new PdfUaConformanceDefinition(PdfUAConformance.PDF_UA_2));
                writerProperties.Document().SetTitle("Accessible Markdown report").SetLanguage("en-US");

                MarkdownConverter.ConvertToPdf(markdown, pdf, converterProperties, writerProperties);
            }
        }
    }
}
