
using System.Data;
using Microsoft.Extensions.Caching.Memory;
using P_Model.SfnSystemModels;
using P_DAL;
using P_Model.Report.ReportTools;
using P_Service.GeneralService;
using P_Model;
using P_Service.Report.ActionMethod;
using P_Service.Report.ReportDesign;
using P_Service.Report.ReportTools;

namespace P_Service.Security.CallActionLog
{
    public class CallActionLogService
    {
        private readonly RequestContext _request;
        public CallActionLogService(RequestContext request)
        {
            DapperDALObj = new DapperDAL(request);
            GeneralToolsObj = new GeneralTools(request);
            _request = request;
        }
        DapperDAL DapperDALObj;
        GeneralTools GeneralToolsObj;


        public Task<mdlResponse<ReportTokenModel>> SaveReportObjListCallActionLogAsync(List_ParametersModel_CallActionLog list_ParametersModel_CallActionLog, IMemoryCache _cache)
        {
            Guid ReportToken = new Guid();
            ReportToken = Guid.NewGuid();
            mdlResponse<ReportTokenModel> obj = new mdlResponse<ReportTokenModel>();

            obj.ResultTypeCode = 0;
            obj.ResultMessageList.Add("عملیات با موفقیت انجام گردید.");
            try
            {
                mdlReport mdlReportObj = new mdlReport();
                List_ParametersModel_ReportDesign list_ParametersModel_ReportDesign = new List_ParametersModel_ReportDesign();
                list_ParametersModel_ReportDesign.MethodName = "CallActionLogController_DesignReportListCallActionLogAsync_Full";
                list_ParametersModel_ReportDesign.IsAdmin = true;
                var ListReportDesign = new ReportDesignService(_request).ListReportDesignAsync(list_ParametersModel_ReportDesign).Result.SelectedList;
                if (ListReportDesign.Count == 0)
                {
                    obj.ResultTypeCode = 1;
                    obj.ResultMessageList[0] = "خطا در انجام عملیات .";
                    obj.ResultMessageList.Add("صفحه گزارشی برای این مورد طراحی نشده است  .");
                }
                else
                {
                    var methods = new ActionMethodService(_request).ListUserAccessActionMethodAsync(new List_ParametersModel_UserAccessActionMethods()
                    {
                        ControllerName = "CallActionLogController"
                    ,
                        ActionName = "ListCallActionLogAsync"
                    ,
                        UserRecordID = list_ParametersModel_CallActionLog.CurrentUserRecordID
                    }).Result.SelectedList;

                    list_ParametersModel_CallActionLog.PageIndex = 0;
                    list_ParametersModel_CallActionLog.PageSize = 999999999;
                    list_ParametersModel_CallActionLog.ElementType = Enums_ElementType.grid.ToString();
                    list_ParametersModel_CallActionLog.ActionMethodNames = methods.Select(ControllerAction => ControllerAction.ActionMethodName).ToList();
                    mdlReportObj.ReportDataSet = GetReportObjectCallActionLogAsync(list_ParametersModel_CallActionLog, Enums_ReportPageType.View).Result;
                    mdlReportObj.ReportDesignXML = ListReportDesign[0].ReportXML;
                    var cacheEntryOptions = new MemoryCacheEntryOptions().SetSlidingExpiration(TimeSpan.FromSeconds(5000));
                    _cache.Set(ReportToken, mdlReportObj, cacheEntryOptions);
                    obj.SelectedList.Add(new ReportTokenModel()
                    {
                        ReportToken = ReportToken
                        ,
                        ReportDesignRecordID = ListReportDesign[0].RecordID
                    });
                }

            }
            catch (System.Exception ex)
            {
                obj.ResultTypeCode = -20;
                obj.ResultMessageList[0] = "خطا در انجام عملیات .";
                obj.ResultMessageList[1] = ex.Message.ToString();
            }
            return Task.FromResult<mdlResponse<ReportTokenModel>>(obj);
        }

        public Task<DataSet> GetReportObjectCallActionLogAsync(List_ParametersModel_CallActionLog list_ParametersModel_CallActionLog, Enums_ReportPageType ReportPageType)
        {
            mdlResponse<List_SelectModel_CallActionLog> mdlResponseObj = new mdlResponse<List_SelectModel_CallActionLog>();
            DataSet DataSetObj = new DataSet();
            try
            {
                mdlResponseObj = DapperDALObj.SelectAsync<List_ParametersModel_CallActionLog, List_SelectModel_CallActionLog>(list_ParametersModel_CallActionLog, "[dbo].SP_CallActionLog_List").Result;

                if (mdlResponseObj.ResultTypeCode == 0)
                {
                    ReportTools ReportToolsObj = new ReportTools(_request);
                    var dataList = mdlResponseObj.SelectedList;

                    DataSetObj.Tables.Add(ReportToolsObj.ConvertToTable<List_SelectModel_CallActionLog>(mdlResponseObj.SelectedList, "CallActionLog"));
                    DataSetObj.Tables.Add(ReportToolsObj.GetCompanySettingTable());
                }

            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return Task.FromResult<DataSet>(DataSetObj);
        }




        public Task<mdlResponse<List_SelectModel_CallActionLog>> ListCallActionLogAsync(List_ParametersModel_CallActionLog list_ParametersModel_CallActionLog)
        {
            list_ParametersModel_CallActionLog.ElementType = Enums_ElementType.grid.ToString();
            mdlResponse<List_SelectModel_CallActionLog> mdlResponseObj = new mdlResponse<List_SelectModel_CallActionLog>();
            try
            {
                mdlResponseObj = DapperDALObj.SelectAsync<List_ParametersModel_CallActionLog, List_SelectModel_CallActionLog>(list_ParametersModel_CallActionLog, "[sec].SP_CallActionLog_List").Result;
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return Task.FromResult<mdlResponse<List_SelectModel_CallActionLog>>(mdlResponseObj);
        }

        public Task<mdlResponse<List_SelectModel_CallActionLog>> ListCallActionLogForComboBoxAsync(List_ParametersModel_CallActionLog list_ParametersModel_CallActionLog)
        {
            list_ParametersModel_CallActionLog.ElementType = Enums_ElementType.selectBox.ToString();
            mdlResponse<List_SelectModel_CallActionLog> mdlResponseObj = new mdlResponse<List_SelectModel_CallActionLog>();
            try
            {
                mdlResponseObj = DapperDALObj.SelectAsync<List_ParametersModel_CallActionLog, List_SelectModel_CallActionLog>(list_ParametersModel_CallActionLog, "[sec].SP_CallActionLog_List").Result;
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return Task.FromResult<mdlResponse<List_SelectModel_CallActionLog>>(mdlResponseObj);
        }


        public Task<mdlResponse<List_SelectModel_CallActionLog>> InsertCallActionLogAsync(Insert_ParametersModel_CallActionLog insert_ParametersModel_CallActionLog)
        {
            mdlResponse<List_SelectModel_CallActionLog> mdlResponseObj = new mdlResponse<List_SelectModel_CallActionLog>();
            try
            {
                mdlResponseObj = DapperDALObj.InsertAsync<Insert_ParametersModel_CallActionLog, List_SelectModel_CallActionLog>(insert_ParametersModel_CallActionLog, "[sec].SP_CallActionLog_Save").Result;
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return Task.FromResult<mdlResponse<List_SelectModel_CallActionLog>>(mdlResponseObj);
        }

        public Task<mdlResponse<List_SelectModel_CallActionLog>> UpdateCallActionLogAsync(Update_ParametersModel_CallActionLog update_ParametersModel_CallActionLog)
        {
            mdlResponse<List_SelectModel_CallActionLog> mdlResponseObj = new mdlResponse<List_SelectModel_CallActionLog>();
            try
            {
                mdlResponseObj = DapperDALObj.UpdateAsync<Update_ParametersModel_CallActionLog, List_SelectModel_CallActionLog>(update_ParametersModel_CallActionLog, "[sec].SP_CallActionLog_Save").Result;
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return Task.FromResult<mdlResponse<List_SelectModel_CallActionLog>>(mdlResponseObj);
        }


        public Task<mdlResponse<List_SelectModel_CallActionLog>> DeleteCallActionLogAsync(mdlEntityMultiRecordID delete_ParametersModel_CallActionLog)
        {
            mdlResponse<List_SelectModel_CallActionLog> mdlResponseObj = new mdlResponse<List_SelectModel_CallActionLog>();
            try
            {
                mdlResponseObj = DapperDALObj.DeleteAsync<mdlEntityMultiRecordID, List_SelectModel_CallActionLog>(delete_ParametersModel_CallActionLog, "[sec].SP_CallActionLog_Delete").Result;
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return Task.FromResult<mdlResponse<List_SelectModel_CallActionLog>>(mdlResponseObj);
        }

    }
}

