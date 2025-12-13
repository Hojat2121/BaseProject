
using Microsoft.Extensions.Caching.Memory;
using P_DAL;
using P_Model;
using P_Model.SfnSystemModels;
using P_Service.GeneralService;
using P_Service.Report.ActionMethod;
using P_Service.Report.ReportDesign;
using P_Service.Report.ReportTools_service;
using System.Data;
namespace P_Service.Report.Info
{
    public class InfoService
    {
        private readonly RequestContext _request;
        public InfoService(RequestContext request)
        {
            DapperDALObj = new DapperDAL(request);
            GeneralToolsObj = new GeneralTools(request);
            _request = request;
        }
        DapperDAL DapperDALObj;
        GeneralTools GeneralToolsObj;


        public Task<mdlResponse<ReportTokenModel>> SaveReportObjList(List_ParametersModel_Info list_ParametersModel_Info)
        {
            Guid ReportToken = new Guid();
            ReportToken = Guid.NewGuid();
            mdlResponse<ReportTokenModel> obj = new mdlResponse<ReportTokenModel>();

            obj.ResultTypeCode = 0;
            obj.ResultMessageList.Add("عملیات با موفقیت انجام گردید .");
            try
            {
                mdlReport mdlReportObj = new mdlReport();
                List_ParametersModel_ReportDesign list_ParametersModel_ReportDesign = new List_ParametersModel_ReportDesign();
                list_ParametersModel_ReportDesign.MethodName = "InfoList";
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
                        ControllerName = "InfoController"
                    ,
                        ActionName = "ListInfo"
                    ,
                        UserRecordID = list_ParametersModel_Info.CurrentUserRecordID
                    }).Result.SelectedList;

                    list_ParametersModel_Info.PageIndex = 0;
                    list_ParametersModel_Info.PageSize = 999999999;
                    list_ParametersModel_Info.ElementType = Enums_ElementType.grid.ToString();
                    list_ParametersModel_Info.ActionMethodNames = methods.Select(ControllerAction => ControllerAction.ActionMethodName).ToList();
                    mdlReportObj.ReportDataSet = GetReportObjectList(list_ParametersModel_Info, Enums_ReportPageType.View).Result;
                    mdlReportObj.ReportDesignXML = ListReportDesign[0].ReportXML;
                    var cacheEntryOptions = new MemoryCacheEntryOptions().SetSlidingExpiration(TimeSpan.FromSeconds(5000));
                    _request.Cache.Set(ReportToken, mdlReportObj, cacheEntryOptions);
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

        public async Task<DataSet> GetReportObjectList(List_ParametersModel_Info list_ParametersModel_Info, Enums_ReportPageType ReportPageType)
        {
            mdlResponse<List_SelectModel_Info> mdlResponseObj = new mdlResponse<List_SelectModel_Info>();
            DataSet DataSetObj = new DataSet();
            try
            {
                mdlResponseObj =await DapperDALObj.SelectAsync<List_ParametersModel_Info, List_SelectModel_Info>(list_ParametersModel_Info, "[dbo].SP_Info_List");

                if (mdlResponseObj.ResultTypeCode == 0)
                {
                    ReportTools ReportToolsObj = new ReportTools(_request);
                    var dataList = mdlResponseObj.SelectedList;

                    DataSetObj.Tables.Add(ReportToolsObj.ConvertToTable<List_SelectModel_Info>(mdlResponseObj.SelectedList, "Info"));
                    DataSetObj.Tables.Add(ReportToolsObj.GetCompanySettingTable());
                }

            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return DataSetObj;
        }





        public Task<mdlResponse<List_SelectModel_Info>> ListInfoAsync(List_ParametersModel_Info list_ParametersModel_Info)
        {
            list_ParametersModel_Info.ElementType = Enums_ElementType.grid.ToString();
            mdlResponse<List_SelectModel_Info> mdlResponseObj = new mdlResponse<List_SelectModel_Info>();
            try
            {
                mdlResponseObj = DapperDALObj.SelectAsync<List_ParametersModel_Info, List_SelectModel_Info>(list_ParametersModel_Info, "[dbo].SP_Info_List").Result;
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return Task.FromResult<mdlResponse<List_SelectModel_Info>>(mdlResponseObj);
        }

        public Task<mdlResponse<List_SelectModel_Info>> ListInfoForComboBoxAsync(List_ParametersModel_Info list_ParametersModel_Info)
        {
            list_ParametersModel_Info.ElementType = Enums_ElementType.selectBox.ToString();
            mdlResponse<List_SelectModel_Info> mdlResponseObj = new mdlResponse<List_SelectModel_Info>();
            try
            {
                mdlResponseObj = DapperDALObj.SelectAsync<List_ParametersModel_Info, List_SelectModel_Info>(list_ParametersModel_Info, "[dbo].SP_Info_List").Result;
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return Task.FromResult<mdlResponse<List_SelectModel_Info>>(mdlResponseObj);
        }


        public Task<mdlResponse<List_SelectModel_Info>> InsertInfoAsync(Insert_ParametersModel_Info insert_ParametersModel_Info)
        {
            mdlResponse<List_SelectModel_Info> mdlResponseObj = new mdlResponse<List_SelectModel_Info>();
            try
            {
                mdlResponseObj = DapperDALObj.InsertAsync<Insert_ParametersModel_Info, List_SelectModel_Info>(insert_ParametersModel_Info, "[dbo].SP_Info_Save").Result;
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return Task.FromResult<mdlResponse<List_SelectModel_Info>>(mdlResponseObj);
        }

        public Task<mdlResponse<List_SelectModel_Info>> UpdateInfoAsync(Insert_ParametersModel_Info insert_ParametersModel_Info)
        {
            mdlResponse<List_SelectModel_Info> mdlResponseObj = new mdlResponse<List_SelectModel_Info>();
            try
            {
                mdlResponseObj = DapperDALObj.UpdateAsync<Insert_ParametersModel_Info, List_SelectModel_Info>(insert_ParametersModel_Info, "[dbo].SP_Info_Save").Result;
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return Task.FromResult<mdlResponse<List_SelectModel_Info>>(mdlResponseObj);
        }


        public Task<mdlResponse<List_SelectModel_Info>> DeleteInfoAsync(mdlEntityMultiRecordID delete_ParametersModel_Entity)
        {
            mdlResponse<List_SelectModel_Info> mdlResponseObj = new mdlResponse<List_SelectModel_Info>();
            try
            {
                mdlResponseObj = DapperDALObj.DeleteAsync<mdlEntityMultiRecordID, List_SelectModel_Info>(delete_ParametersModel_Entity, "[dbo].SP_Info_Delete").Result;
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return Task.FromResult<mdlResponse<List_SelectModel_Info>>(mdlResponseObj);
        }

    }
}

