using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;

namespace EnvioNotasOutlook
{
    public static class EmailExtractorService
    {
        private static readonly Regex EmailRegex =
            new Regex(@"[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}",
                      RegexOptions.IgnoreCase);

        public static string ExtrairEmails(string caminhoRps)
        {
            if (string.IsNullOrEmpty(caminhoRps))
                return string.Empty;

            var texto = LerTextoPdf(caminhoRps);

            var emails = EmailRegex.Matches(texto)
                .Cast<System.Text.RegularExpressions.Match>()
                .Select(m => m.Value)
                .Distinct()
                .ToList();

            return string.Join(";", emails);
        }

        private static string LerTextoPdf(string caminho)
        {
            using (var reader = new PdfReader(caminho))
            using (var pdf = new PdfDocument(reader))
            {
                var texto = "";

                for (int i = 1; i <= pdf.GetNumberOfPages(); i++)
                {
                    texto += PdfTextExtractor.GetTextFromPage(pdf.GetPage(i));
                }

                return texto;
            }
        }
    }
}
