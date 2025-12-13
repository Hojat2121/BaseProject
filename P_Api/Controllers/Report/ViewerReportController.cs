using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using P_Model;
using Stimulsoft.Report;
using Stimulsoft.Report.Export;
using Stimulsoft.Report.Mvc;
using Stimulsoft.Report.Web;
using ClosedXML.Excel;

namespace ProjectApi.Controllers.Report
{
    public class ViewerReportController : Controller
    {
        private readonly RequestContext _request;
        private Guid id;

        public ViewerReportController(RequestContext request)
        {
            _request = request;
        }


        public ActionResult PrintPdf(Guid id)
        {
            if (id != null && id.ToString() != "00000000-0000-0000-0000-000000000000")
                this.id = id;
            else
            {
                if (this.id != null)
                    id = this.id;
            }

            StiReport stiReport = new StiReport();


            mdlReport? reportObject = _request.Cache.Get<mdlReport>(id);
            stiReport.LoadFromJson(reportObject.ReportDesignXML);
            stiReport.RegData("DataSetName", "DataSetName", reportObject.ReportDataSet);
            stiReport.Dictionary.Synchronize();

            _request.Cache.Remove(id);


            /////////////////
            ///
            var pdfExportSettings = new StiPdfExportSettings
            {
                EmbeddedFonts = true // جاسازی فونت در خروجی PDF
            };

            stiReport.Render();

            ///////////////////


            StiReportResponse.PrintAsPdf(stiReport, pdfExportSettings);
            return View();
        }


        public IActionResult Index(Guid id)
        {
            return View(id);
        }

        public IActionResult GetReport(Guid id)
        {
            StiReport stiReport = new StiReport();
            try
            {
                mdlReport reportObject = _request.Cache.Get<mdlReport>(id);
                stiReport.LoadFromJson(reportObject.ReportDesignXML);
                stiReport.RegData("DataSetName", "DataSetName", reportObject.ReportDataSet);
                stiReport.Dictionary.Synchronize();
                _request.Cache.Remove(id);
            }
            catch (Exception)
            {
            }

            return StiNetCoreViewer.GetReportResult(this, stiReport);
        }


        public IActionResult GetReportImage(Guid id) // png
        {
            try
            {
                var reportObject = _request.Cache.Get<mdlReport>(id);

                StiReport stiReport = new StiReport();
                stiReport.LoadFromJson(reportObject.ReportDesignXML);



                stiReport.RegData("DataSetName", "DataSetName", reportObject.ReportDataSet);
                stiReport.Dictionary.Synchronize();




                stiReport.Render(false);

                using (var stream = new MemoryStream())
                {
                    // استفاده از فرمت PNG به جای JPEG
                    stiReport.ExportDocument(StiExportFormat.ImagePng, stream);
                    stream.Position = 0; // برگرداندن موقعیت استریم به ابتدا

                    // تبدیل داده‌ها به Base64
                    var imageBase64 = Convert.ToBase64String(stream.ToArray());

                    // بازگشت داده‌ها به صورت Base64 در قالب HTML
                    var imageHtml = $"<img src='data:image/png;base64,{imageBase64}' alt='Report Image' />";

                    return Content(imageHtml, "text/html");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            finally
            {
                _request.Cache.Remove(id);
            }
        }







        public IActionResult ViewerEvent(Guid id)
        {
            return StiNetCoreViewer.ViewerEventResult(this);
        }




        [HttpGet("ExportToExcel")]
        public IActionResult ExportToExcel(Guid id)
        {
            try
            {
                var reportObject = _request.Cache.Get<mdlReport>(id);
                if (reportObject == null)
                    return NotFound("Report not found.");

                StiReport stiReport = new StiReport();
                stiReport.LoadFromJson(reportObject.ReportDesignXML);
                stiReport.RegData("DataSetName", "DataSetName", reportObject.ReportDataSet);
                stiReport.Dictionary.Synchronize();

                stiReport.Render(false);

                // ✅ تنظیمات خروجی اکسل با جهت راست به چپ
                var excelExportSettings = new StiExcel2007ExportSettings
                {
                    ExportPageBreaks = false,
                    UseOnePageHeaderAndFooter = true,
                    ExportObjectFormatting = true,
                };

                using (var stream = new MemoryStream())
                {
                    stiReport.ExportDocument(StiExportFormat.Excel2007, stream, excelExportSettings);
                    stream.Position = 0;

                    var fileName = $"Report_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            finally
            {
                _request.Cache.Remove(id);
            }
        }




    }
}
