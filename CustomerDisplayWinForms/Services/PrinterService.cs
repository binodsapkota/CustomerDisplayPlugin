using CustomerDisplayWinForms.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerDisplayWinForms.Services
{
    public static class PrinterService
    {
        private static string printerName = "Your_Thermal_Printer_Name";

        public static void PrintPdfReceipt(SaleData sale)
        {
            // Generate temporary PDF
            string tempPdf = Path.Combine(Path.GetTempPath(), $"Receipt_{sale.Id}.pdf");
            GeneratePdf(sale, tempPdf);

            // Print two copies
            for (int i = 0; i < 2; i++)
            {
                PrintFile(tempPdf);
            }

            File.Delete(tempPdf);
        }

        private static void GeneratePdf(SaleData sale, string filePath)
        {
            // Simplest method: create text PDF (can replace with PdfSharp, iText, etc.)
            var lines = new List<string>();
            lines.Add($"Sale #{sale.Id}");
            lines.Add($"Total: {sale.Total:C}");
            foreach (var item in sale.Items)
            {
                lines.Add($"{item.Quantity} x {item.Name} @ {item.Price:C}");
            }
            File.WriteAllLines(filePath, lines);
        }

        private static void PrintFile(string filePath)
        {
            var psi = new ProcessStartInfo
            {
                FileName = filePath,
                Verb = "PrintTo",
                Arguments = $"\"{printerName}\"",
                CreateNoWindow = true,
                WindowStyle = ProcessWindowStyle.Hidden
            };
            Process.Start(psi);
        }
    }
}
