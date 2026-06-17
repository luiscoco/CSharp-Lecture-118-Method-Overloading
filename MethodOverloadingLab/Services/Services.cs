using System.Globalization;
using MethodOverloadingLab.Models;

namespace MethodOverloadingLab.Services;

public static class CurrencyFormatter
{
    // Static methods can be overloaded. Defaults should be safe and obvious.
    public static string Format(decimal amount) => Format(amount, "USD");

    public static string Format(decimal amount, string currency) => Format(amount, currency, "en-US");

    public static string Format(decimal amount, string currency, string culture)
    {
        var cultureInfo = CultureInfo.GetCultureInfo(culture);
        return $"{currency} {amount.ToString("N2", cultureInfo)}";
    }
}

public record ExportOptions(
    string Format = "csv",
    bool Compress = false,
    bool Encrypt = false,
    bool Overwrite = false);

public sealed class FileExportService
{
    public string Export(string fileName) => Export(fileName, "csv");

    public string Export(string fileName, string format) => Export(fileName, format, compress: false);

    public string Export(string fileName, string format, bool compress) =>
        Export(fileName, new ExportOptions(format, compress));

    // An options record is better for advanced scenarios and avoids an overload explosion.
    public string Export(string fileName, ExportOptions options) =>
        $"Export {fileName}.{options.Format}; compress={options.Compress}; encrypt={options.Encrypt}; overwrite={options.Overwrite}";
}

public static class PaymentProcessor
{
    // Overloads are better when the shape of the input changes.
    public static PaymentResult ProcessPayment(CreditCardPayment payment) =>
        new("Credit card", payment.Amount, Approved: true);

    public static PaymentResult ProcessPayment(BankTransferPayment payment) =>
        new("Bank transfer", payment.Amount, Approved: true);

    public static PaymentResult ProcessPayment(PayPalPayment payment) =>
        new("PayPal", payment.Amount, Approved: true);
}

public record ReportOptions(
    bool IncludeCharts = true,
    bool IncludeSummary = true,
    bool IncludeRawData = false,
    string ExportFormat = "PDF");

public static class ReportGenerator
{
    public static string GenerateReport(string title) => GenerateReport(title, includeCharts: true);

    public static string GenerateReport(string title, bool includeCharts) =>
        GenerateReport(title, includeCharts, includeSummary: true);

    public static string GenerateReport(string title, bool includeCharts, bool includeSummary) =>
        GenerateReport(title, includeCharts, includeSummary, includeRawData: false);

    public static string GenerateReport(string title, bool includeCharts, bool includeSummary, bool includeRawData) =>
        GenerateReport(title, includeCharts, includeSummary, includeRawData, "PDF");

    // Boolean overloads are especially hard to read at the call site.
    public static string GenerateReport(string title, bool includeCharts, bool includeSummary, bool includeRawData, string exportFormat) =>
        $"Report '{title}'; charts={includeCharts}; summary={includeSummary}; raw={includeRawData}; format={exportFormat}";

    // An options record makes the API easier to evolve.
    public static string GenerateReport(string title, ReportOptions options) =>
        $"Report '{title}'; charts={options.IncludeCharts}; summary={options.IncludeSummary}; raw={options.IncludeRawData}; format={options.ExportFormat}";
}
