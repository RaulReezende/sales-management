using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Reporting.NETCore;
using SalesManagement.Models;
using System.Web;
namespace SalesManagement.Controllers;

public class ReportController : Controller
{
    private readonly SalesDataAccess _dataAccess;
    private readonly IWebHostEnvironment _webHostEnvironment;

    public ReportController(SalesDataAccess dataAccess, IWebHostEnvironment webHostEnvironment)
    {
        _dataAccess = dataAccess;
        _webHostEnvironment = webHostEnvironment;
    }

    public IActionResult Index()
    {
        ViewBag.Customers = new SelectList(_dataAccess.GetCustomers(), "CustomerID", "Name");
        return View();
    }

    [HttpPost]
    public IActionResult GenerateReport(int? customerId, DateTime? startDate, DateTime? endDate)
    {
        var data = _dataAccess.GetOrderReport(customerId, startDate, endDate);

        return PartialView("_ReportPartial", data);
    }

    public IActionResult ViewReport(int? customerId, DateTime? startDate, DateTime? endDate)
    {
        try
        {
            var data = _dataAccess.GetOrderReport(customerId, startDate, endDate);

            string reportPath = Path.Combine(_webHostEnvironment.WebRootPath, "Reports", "SalesReport.rdlc");

            if (!System.IO.File.Exists(reportPath))
            {
                return NotFound("Arquivo de relatório não encontrado.");
            }

            LocalReport report = new()
            {
                ReportPath = reportPath
            };

            var parameters = new[]
            {
                new ReportParameter("ReportTitle", "Sales Report"),
                new ReportParameter("PrintDate", DateTime.Now.ToString("MM/dd/yyyy HH:mm"))
            };
            report.SetParameters(parameters);

            var pdfBytes = report.Render("PDF");

            return File(pdfBytes, "application/pdf");
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Erro ao gerar relatório: {ex.Message}");
        }
    }

    public IActionResult ExportPDF(int? customerId, DateTime? startDate, DateTime? endDate)
    {
        var data = _dataAccess.GetOrderReport(customerId, startDate, endDate);

        string reportPath = Path.Combine(_webHostEnvironment.WebRootPath, "Reports", "SalesReport.rdlc");
        LocalReport report = new()
        {
            ReportPath = reportPath
        };
        report.DataSources.Add(new ReportDataSource("OrderReport", data));

        var pdfBytes = report.Render("PDF");

        return File(pdfBytes, "application/pdf", "SalesReport.pdf");
    }
}
