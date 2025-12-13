using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using P_Model;
using P_Service.GeneralService;
using P_Service.Report.ReportDesign;
using Stimulsoft.Report;
using Stimulsoft.Report.Mvc;

namespace ProjectApi.Controllers.Report
{
    public class DesignerReportController : Controller
    {
        private readonly RequestContext _request;

        public DesignerReportController(RequestContext request)
        {
            _request = request;
        }

        // نمایش صفحه Designer
        public IActionResult Index(Guid id, Guid deId)
        {
            return View(id);
        }
    
        public IActionResult GetReport(Guid id, Guid deId)
        {
            StiReport stiReport = new StiReport();
            try
            {
                mdlReport? reportObject = _request.Cache.Get<mdlReport>(id);
                stiReport.LoadFromJson(reportObject.ReportDesignXML);
                stiReport.RegData("DataSetName", "DataSetName", reportObject.ReportDataSet);
                stiReport.Dictionary.Synchronize();
                _request.Cache.Remove(id);
            }
            catch (Exception)
            {
            }

            // Design report in Designer dialog window
            return StiNetCoreDesigner.GetReportResult(this, stiReport);
        }

        public IActionResult PreviewReport(Guid id, Guid deId)
        {
            StiReport stiReport = new StiReport();
            try
            {
                mdlReport? reportObject = _request.Cache.Get<mdlReport>(id);
                stiReport.LoadFromJson(reportObject.ReportDesignXML);
                stiReport.RegData("DataSetName", "DataSetName", reportObject.ReportDataSet);
                stiReport.Dictionary.Synchronize();
                _request.Cache.Remove(id);
            }
            catch (Exception)
            {
            }
            // Design report in Designer dialog window
            return StiNetCoreDesigner.GetReportResult(this, stiReport);
        }

        public IActionResult DesignerEvent(Guid id, Guid deId)
        {
            return StiNetCoreDesigner.DesignerEventResult(this);
        }

        public IActionResult SaveReport(Guid id, Guid deId)
        {

            StiReport report = StiNetCoreDesigner.GetReportObject(this);
            string ReportXML = report.SaveToJsonString();
            ReportDesignService ReportDesignServiceObj = new ReportDesignService(_request);
            ReportDesignServiceObj.UpdateReportDesignAsync(new Insert_ParametersModel_ReportDesign()
            {
                RecordID = deId
                ,
                ReportXML = ReportXML
            });


            return StiNetCoreDesigner.SaveReportResult(this);
        }

        public IActionResult SaveReportAs(Guid id, Guid deId)
        {
            return StiNetCoreDesigner.SaveReportResult(this);
        }
    }
}
