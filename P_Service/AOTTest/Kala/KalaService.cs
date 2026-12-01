using Microsoft.Extensions.Caching.Memory;
using P_DAL;
using P_Model;
using P_Service.GeneralService;
using P_Service.Report.ActionMethod;
using P_Service.Report.ReportDesign;
using P_Service.Report.ReportTools_service;
using System.Data;
using P_Model.SfnSystemModels;

namespace P_Service
{
    public class KalaService
    {
        private readonly RequestContext _request;

        public KalaService(RequestContext request)
        {
            DapperDALObj = new DapperDAL(request);
            GeneralToolsObj = new GeneralTools(request);
            _request = request;
        }

        DapperDAL DapperDALObj;
        GeneralTools GeneralToolsObj;


        public Task<mdlResponse<ReportTokenModel>> SaveReportObjList(
            List_ParametersModel_Kala list_ParametersModel_Kala)
        {
            Guid ReportToken = new Guid();
            ReportToken = Guid.NewGuid();

            mdlResponse<ReportTokenModel> obj =
                new mdlResponse<ReportTokenModel>();

            obj.ResultTypeCode = 0;
            obj.ResultMessageList.Add(
                "عملیات با موفقیت انجام گردید .");

            try
            {
                mdlReport mdlReportObj = new mdlReport();

                List_ParametersModel_ReportDesign
                    list_ParametersModel_ReportDesign =
                    new List_ParametersModel_ReportDesign();

                list_ParametersModel_ReportDesign.MethodName =
                    "KalaList";

                list_ParametersModel_ReportDesign.IsAdmin = true;

                var ListReportDesign =
                    new ReportDesignService(_request)
                        .ListReportDesignAsync(
                            list_ParametersModel_ReportDesign)
                        .Result
                        .SelectedList;

                if (ListReportDesign.Count == 0)
                {
                    obj.ResultTypeCode = 1;
                    obj.ResultMessageList[0] =
                        "خطا در انجام عملیات .";

                    obj.ResultMessageList.Add(
                        "صفحه گزارشی برای این مورد طراحی نشده است  .");
                }
                else
                {
                    var methods =
                        new ActionMethodService(_request)
                            .ListUserAccessActionMethodAsync(
                                new List_ParametersModel_UserAccessActionMethods()
                                {
                                    ControllerName =
                                        "KalaController",

                                    ActionName =
                                        "ListKala",

                                    UserRecordID =
                                        list_ParametersModel_Kala.CurrentUserRecordID
                                })
                            .Result
                            .SelectedList;

                    list_ParametersModel_Kala.PageIndex = 0;

                    list_ParametersModel_Kala.PageSize =
                        999999999;

                    list_ParametersModel_Kala.ElementType =
                        Enums_ElementType.grid.ToString();

                    list_ParametersModel_Kala.ActionMethodNames =
                        methods
                            .Select(ControllerAction =>
                                ControllerAction.ActionMethodName)
                            .ToList();

                    mdlReportObj.ReportDataSet =
                        GetReportObjectList(
                            list_ParametersModel_Kala,
                            Enums_ReportPageType.View)
                        .Result;

                    mdlReportObj.ReportDesignXML =
                        ListReportDesign[0].ReportXML;

                    var cacheEntryOptions =
                        new MemoryCacheEntryOptions()
                            .SetSlidingExpiration(
                                TimeSpan.FromSeconds(5000));

                    _request.Cache.Set(
                        ReportToken,
                        mdlReportObj,
                        cacheEntryOptions);

                    obj.SelectedList.Add(
                        new ReportTokenModel()
                        {
                            ReportToken = ReportToken,
                            ReportDesignRecordID =
                                ListReportDesign[0].RecordID
                        });
                }
            }
            catch (System.Exception ex)
            {
                obj.ResultTypeCode = -20;

                obj.ResultMessageList[0] =
                    "خطا در انجام عملیات .";

                obj.ResultMessageList[1] =
                    ex.Message.ToString();
            }

            return Task.FromResult<
                mdlResponse<ReportTokenModel>>(obj);
        }


        public async Task<DataSet> GetReportObjectList(
            List_ParametersModel_Kala list_ParametersModel_Kala,
            Enums_ReportPageType ReportPageType)
        {
            mdlResponse<List_SelectModel_Kala>
                mdlResponseObj =
                new mdlResponse<List_SelectModel_Kala>();

            DataSet DataSetObj = new DataSet();

            try
            {
                mdlResponseObj =
                    await DapperDALObj.SelectAsync<
                        List_ParametersModel_Kala,
                        List_SelectModel_Kala>(
                            list_ParametersModel_Kala,
                            "[aott].SP_Kala_List");

                if (mdlResponseObj.ResultTypeCode == 0)
                {
                    ReportTools ReportToolsObj =
                        new ReportTools(_request);

                    var dataList =
                        mdlResponseObj.SelectedList;

                    DataSetObj.Tables.Add(
                        ReportToolsObj.ConvertToTable<
                            List_SelectModel_Kala>(
                                mdlResponseObj.SelectedList,
                                "Kala"));

                    DataSetObj.Tables.Add(
                        ReportToolsObj.GetCompanySettingTable());
                }
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;

                mdlResponseObj.ResultMessageList.Add(
                    "خطا در انجام عملیات");

                mdlResponseObj.ResultMessageList.Add(
                    ex.Message.ToString());
            }

            return DataSetObj;
        }


        public Task<mdlResponse<List_SelectModel_Kala>> ListKalaAsync(
            List_ParametersModel_Kala list_ParametersModel_Kala)
        {
            list_ParametersModel_Kala.ElementType =
                Enums_ElementType.grid.ToString();

            mdlResponse<List_SelectModel_Kala>
                mdlResponseObj =
                new mdlResponse<List_SelectModel_Kala>();

            try
            {
                mdlResponseObj =
                    DapperDALObj
                        .SelectAsync<
                            List_ParametersModel_Kala,
                            List_SelectModel_Kala>(
                                list_ParametersModel_Kala,
                                "[aott].SP_Kala_List")
                        .Result;
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;

                mdlResponseObj.ResultMessageList.Add(
                    "خطا در انجام عملیات");

                mdlResponseObj.ResultMessageList.Add(
                    ex.Message.ToString());
            }

            return Task.FromResult<
                mdlResponse<List_SelectModel_Kala>>(
                    mdlResponseObj);
        }


        public Task<mdlResponse<List_SelectModel_Kala>>
            ListKalaForComboBoxAsync(
                List_ParametersModel_Kala list_ParametersModel_Kala)
        {
            list_ParametersModel_Kala.ElementType =
                Enums_ElementType.selectBox.ToString();

            mdlResponse<List_SelectModel_Kala>
                mdlResponseObj =
                new mdlResponse<List_SelectModel_Kala>();

            try
            {
                mdlResponseObj =
                    DapperDALObj
                        .SelectAsync<
                            List_ParametersModel_Kala,
                            List_SelectModel_Kala>(
                                list_ParametersModel_Kala,
                                "[aott].SP_Kala_List")
                        .Result;
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;

                mdlResponseObj.ResultMessageList.Add(
                    "خطا در انجام عملیات");

                mdlResponseObj.ResultMessageList.Add(
                    ex.Message.ToString());
            }

            return Task.FromResult<
                mdlResponse<List_SelectModel_Kala>>(
                    mdlResponseObj);
        }


        public Task<mdlResponse<List_SelectModel_Kala>>
            InsertKalaAsync(
                Insert_ParametersModel_Kala insert_ParametersModel_Kala)
        {
            mdlResponse<List_SelectModel_Kala>
                mdlResponseObj =
                new mdlResponse<List_SelectModel_Kala>();

            try
            {
                mdlResponseObj =
                    DapperDALObj
                        .InsertAsync<
                            Insert_ParametersModel_Kala,
                            List_SelectModel_Kala>(
                                insert_ParametersModel_Kala,
                                "[aott].SP_Kala_Save")
                        .Result;
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;

                mdlResponseObj.ResultMessageList.Add(
                    "خطا در انجام عملیات");

                mdlResponseObj.ResultMessageList.Add(
                    ex.Message.ToString());
            }

            return Task.FromResult<
                mdlResponse<List_SelectModel_Kala>>(
                    mdlResponseObj);
        }


        public Task<mdlResponse<List_SelectModel_Kala>>
            UpdateKalaAsync(
                Insert_ParametersModel_Kala insert_ParametersModel_Kala)
        {
            mdlResponse<List_SelectModel_Kala>
                mdlResponseObj =
                new mdlResponse<List_SelectModel_Kala>();

            try
            {
                mdlResponseObj =
                    DapperDALObj
                        .UpdateAsync<
                            Insert_ParametersModel_Kala,
                            List_SelectModel_Kala>(
                                insert_ParametersModel_Kala,
                                "[aott].SP_Kala_Save")
                        .Result;
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;

                mdlResponseObj.ResultMessageList.Add(
                    "خطا در انجام عملیات");

                mdlResponseObj.ResultMessageList.Add(
                    ex.Message.ToString());
            }

            return Task.FromResult<
                mdlResponse<List_SelectModel_Kala>>(
                    mdlResponseObj);
        }


        public Task<mdlResponse<List_SelectModel_Kala>>
            DeleteKalaAsync(
                mdlEntityMultiRecordID delete_ParametersModel_Entity)
        {
            mdlResponse<List_SelectModel_Kala>
                mdlResponseObj =
                new mdlResponse<List_SelectModel_Kala>();

            try
            {
                mdlResponseObj =
                    DapperDALObj
                        .DeleteAsync<
                            mdlEntityMultiRecordID,
                            List_SelectModel_Kala>(
                                delete_ParametersModel_Entity,
                                "[aott].SP_Kala_Delete")
                        .Result;
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;

                mdlResponseObj.ResultMessageList.Add(
                    "خطا در انجام عملیات");

                mdlResponseObj.ResultMessageList.Add(
                    ex.Message.ToString());
            }

            return Task.FromResult<
                mdlResponse<List_SelectModel_Kala>>(
                    mdlResponseObj);
        }


        // متدهای مخصوص جدول واسط
        

    }
}