using System.IO;
using iText.Kernel.Colors;
using iText.Layout;
using iText.Markdown2pdf;
using iText.Markdown2pdf.Output;
using iText.Markdown2pdf.Style;

namespace iText.Samples.Sandbox.Md2pdf
{
    /// <summary>
    /// Customizes Markdown styles while preserving the other default styles.
    /// </summary>
    public class MarkdownWithCustomStyles
    {
        public static readonly string DEST = "results/sandbox/md2pdf/markdown_with_custom_styles.pdf";
        private static readonly string RESOURCE_FOLDER = "../../../resources/md2pdf/";

        public static void Main(string[] args)
        {
            new FileInfo(DEST).Directory.Create();
            new MarkdownWithCustomStyles().ManipulatePdf(DEST);
        }

        public void ManipulatePdf(string dest)
        {
            MarkdownConverterProperties converterProperties = new MarkdownConverterProperties()
                    .SetBaseUri(RESOURCE_FOLDER);
            ExtendedWriterProperties writerProperties = new ExtendedWriterProperties();
            MarkdownStyleSheet styleSheet = MarkdownStyleSheetFactory.CreateDefaultStyleSheet();
            styleSheet.AddStyle(MarkdownElementType.DOCUMENT, new Style().SetFontSize(11));
            styleSheet.AddStyle(MarkdownElementType.HEADING_1,
                    new Style().SetFontColor(new DeviceRgb(0, 90, 130)).SetFontSize(26));
            styleSheet.AddStyle(MarkdownElementType.TABLE_HEADER_CELL,
                    new Style().SetBackgroundColor(new DeviceRgb(0, 90, 130)).SetFontColor(ColorConstants.WHITE));
            styleSheet.AddStyle(MarkdownElementType.CODE_BLOCK,
                    new Style().SetBackgroundColor(new DeviceRgb(235, 243, 247)).SetPadding(10));
            converterProperties.SetStyleSheet(styleSheet);
            using (FileStream markdown = File.OpenRead(RESOURCE_FOLDER + "simple_markdown.md"))
            using (FileStream pdf = File.Create(dest))
            {
                MarkdownConverter.ConvertToPdf(markdown, pdf, converterProperties, writerProperties);
            }
        }
    }
}
