using MethodOverloadingLab.Demos;
using MethodOverloadingLab.Models;
using MethodOverloadingLab.Services;

namespace MethodOverloadingLab.Tests;

[TestClass]
public sealed class MethodOverloadingTests
{
    [TestMethod]
    public void CalculateTotal_WithSubtotalOnly_ReturnsSubtotal()
    {
        var total = OverloadByParameterCountDemo.CalculateTotal(100m);

        Assert.AreEqual(100m, total);
    }

    [TestMethod]
    public void CalculateTotal_WithTaxRate_AddsTax()
    {
        var total = OverloadByParameterCountDemo.CalculateTotal(100m, 0.21m);

        Assert.AreEqual(121m, total);
    }

    [TestMethod]
    public void CalculateTotal_WithTaxAndDiscount_AppliesDiscountBeforeTax()
    {
        var total = OverloadByParameterCountDemo.CalculateTotal(100m, 0.21m, 0.10m);

        Assert.AreEqual(108.90m, total);
    }

    [TestMethod]
    public void FormatValue_WithInt_UsesIntOverload()
    {
        var formatted = OverloadByParameterTypeDemo.FormatValue(42);

        Assert.AreEqual("Integer: 42", formatted);
    }

    [TestMethod]
    public void FormatValue_WithDecimal_UsesDecimalOverload()
    {
        var formatted = OverloadByParameterTypeDemo.FormatValue(19.95m);

        StringAssert.StartsWith(formatted, "Decimal:");
    }

    [TestMethod]
    public void FormatValue_WithDateTime_UsesDateOverload()
    {
        var formatted = OverloadByParameterTypeDemo.FormatValue(new DateTime(2026, 6, 17));

        Assert.AreEqual("Date: 2026-06-17", formatted);
    }

    [TestMethod]
    public void CurrencyFormatter_Overloads_FormatExpectedValues()
    {
        var defaultCurrency = CurrencyFormatter.Format(10m);
        var customCurrency = CurrencyFormatter.Format(10m, "EUR");
        var customCulture = CurrencyFormatter.Format(10m, "EUR", "es-ES");

        Assert.AreEqual("USD 10.00", defaultCurrency);
        Assert.AreEqual("EUR 10.00", customCurrency);
        Assert.AreEqual("EUR 10,00", customCulture);
    }

    [TestMethod]
    public void FileExportService_SimpleOverload_UsesDefaultOptions()
    {
        var service = new FileExportService();

        var result = service.Export("students");

        Assert.AreEqual("Export students.csv; compress=False; encrypt=False; overwrite=False", result);
    }

    [TestMethod]
    public void FileExportService_OptionsOverload_UsesAdvancedOptions()
    {
        var service = new FileExportService();
        var options = new ExportOptions("xlsx", Compress: true, Encrypt: true, Overwrite: true);

        var result = service.Export("students", options);

        Assert.AreEqual("Export students.xlsx; compress=True; encrypt=True; overwrite=True", result);
    }

    [TestMethod]
    public void NullableOverloading_DemonstratesNullableBehavior()
    {
        var intResult = NullableOverloadingDemo.SaveScore(90);
        var nullResult = NullableOverloadingDemo.SaveScore(null);
        var nullableResult = NullableOverloadingDemo.SaveScore((int?)90);

        Assert.AreEqual("int overload selected: 90", intResult);
        Assert.AreEqual("nullable int overload selected: no score", nullResult);
        Assert.AreEqual("nullable int overload selected: 90", nullableResult);
    }

    [TestMethod]
    public void ParamsOverloading_SelectsSpecificAndParamsOverloads()
    {
        var two = ParamsOverloadingDemo.Sum(1, 2);
        var three = ParamsOverloadingDemo.Sum(1, 2, 3);
        var many = ParamsOverloadingDemo.Sum(1, 2, 3, 4, 5);

        Assert.AreEqual("two-int overload selected; result=3", two);
        Assert.AreEqual("three-int overload selected; result=6", three);
        Assert.AreEqual("params overload selected; result=15", many);
    }

    [TestMethod]
    public void ReportOptionsRefactoring_UsesOptionsRecord()
    {
        var options = new ReportOptions(IncludeRawData: true, ExportFormat: "XLSX");

        var result = ReportGenerator.GenerateReport("Sales", options);

        Assert.AreEqual("Report 'Sales'; charts=True; summary=True; raw=True; format=XLSX", result);
    }

    [TestMethod]
    public void PaymentOverloads_ReturnCorrectPaymentMethods()
    {
        var creditCardResult = PaymentProcessor.ProcessPayment(new CreditCardPayment("4111111111111111", 50m));
        var bankTransferResult = PaymentProcessor.ProcessPayment(new BankTransferPayment("ES9121000418450200051332", 75m));
        var paypalResult = PaymentProcessor.ProcessPayment(new PayPalPayment("buyer@example.com", 25m));

        Assert.AreEqual("Credit card", creditCardResult.Method);
        Assert.AreEqual("Bank transfer", bankTransferResult.Method);
        Assert.AreEqual("PayPal", paypalResult.Method);
    }
}
