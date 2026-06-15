using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using BankDeposits.Models;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;

namespace BankDeposits.Services;

public class LoadPDFService
{
    public async Task SaveReportAsync(string filePath, string title, List<string[]> rows, string[] headers)
    {
        await Task.Run(() =>
        {
            using var writer = new PdfWriter(filePath);
            using var pdf = new PdfDocument(writer);
            using var doc = new Document(pdf);

            doc.Add(new Paragraph(title)
                .SetFontSize(16)
                .SetBold()
                .SetTextAlignment(TextAlignment.CENTER));

            doc.Add(new Paragraph($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}")
                .SetFontSize(10)
                .SetTextAlignment(TextAlignment.RIGHT));

            doc.Add(new Paragraph(""));

            var table = new Table(headers.Length);
            table.SetWidth(UnitValue.CreatePercentValue(100));

            foreach (var h in headers)
            {
                table.AddHeaderCell(new Cell().Add(new Paragraph(h).SetBold()).SetBackgroundColor(iText.Kernel.Colors.ColorConstants.LIGHT_GRAY));
            }

            foreach (var row in rows)
            {
                foreach (var cell in row)
                {
                    table.AddCell(new Cell().Add(new Paragraph(cell)));
                }
            }

            doc.Add(table);
        });
    }
}
