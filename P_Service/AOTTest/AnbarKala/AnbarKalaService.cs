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
    public class AnbarKalaService
    {
        private readonly RequestContext _request;

        public AnbarKalaService(RequestContext request)
        {
            DapperDALObj = new DapperDAL(request);
            GeneralToolsObj = new GeneralTools(request);
            _request = request;
        }

        DapperDAL DapperDALObj;
        GeneralTools GeneralToolsObj;


        public Task<mdlResponse<ReportTokenModel>> SaveReportObjList(
            List_ParametersModel_AnbarKala list_ParametersModel_AnbarKala)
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
                    "AnbarKalaList";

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
                                        "AnbarKalaController",

                                    ActionName =
                                        "ListAnbarKala",

                                    UserRecordID =
                                        list_ParametersModel_AnbarKala.CurrentUserRecordID
                                })
                            .Result
                            .SelectedList;

                    list_ParametersModel_AnbarKala.PageIndex = 0;

                    list_ParametersModel_AnbarKala.PageSize =
                        999999999;

                    list_ParametersModel_AnbarKala.ElementType =
                        Enums_ElementType.grid.ToString();

                    list_ParametersModel_AnbarKala.ActionMethodNames =
                        methods
                            .Select(ControllerAction =>
                                ControllerAction.ActionMethodName)
                            .ToList();

                    mdlReportObj.ReportDataSet =
                        GetReportObjectList(
                            list_ParametersModel_AnbarKala,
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
            List_ParametersModel_AnbarKala list_ParametersModel_AnbarKala,
            Enums_ReportPageType ReportPageType)
        {
            mdlResponse<List_SelectModel_AnbarKala>
                mdlResponseObj =
                new mdlResponse<List_SelectModel_AnbarKala>();

            DataSet DataSetObj = new DataSet();

            try
            {
                mdlResponseObj =
                    await DapperDALObj.SelectAsync<
                        List_ParametersModel_AnbarKala,
                        List_SelectModel_AnbarKala>(
                            list_ParametersModel_AnbarKala,
                            "[aott].SP_AnbarKala_List");

                if (mdlResponseObj.ResultTypeCode == 0)
                {
                    ReportTools ReportToolsObj =
                        new ReportTools(_request);

                    var dataList =
                        mdlResponseObj.SelectedList;

                    DataSetObj.Tables.Add(
                        ReportToolsObj.ConvertToTable<
                            List_SelectModel_AnbarKala>(
                                mdlResponseObj.SelectedList,
                                "AnbarKala"));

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


        public Task<mdlResponse<List_SelectModel_AnbarKala>> ListAnbarKalaAsync(
            List_ParametersModel_AnbarKala list_ParametersModel_AnbarKala)
        {
            list_ParametersModel_AnbarKala.ElementType =
                Enums_ElementType.grid.ToString();

            mdlResponse<List_SelectModel_AnbarKala>
                mdlResponseObj =
                new mdlResponse<List_SelectModel_AnbarKala>();

            try
            {
                mdlResponseObj =
                    DapperDALObj
                        .SelectAsync<
                            List_ParametersModel_AnbarKala,
                            List_SelectModel_AnbarKala>(
                                list_ParametersModel_AnbarKala,
                                "[aott].SP_AnbarKala_List")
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
                mdlResponse<List_SelectModel_AnbarKala>>(
                    mdlResponseObj);
        }


        public Task<mdlResponse<List_SelectModel_AnbarKala>>
            ListAnbarKalaForComboBoxAsync(
                List_ParametersModel_AnbarKala list_ParametersModel_AnbarKala)
        {
            list_ParametersModel_AnbarKala.ElementType =
                Enums_ElementType.selectBox.ToString();

            mdlResponse<List_SelectModel_AnbarKala>
                mdlResponseObj =
                new mdlResponse<List_SelectModel_AnbarKala>();

            try
            {
                mdlResponseObj =
                    DapperDALObj
                        .SelectAsync<
                            List_ParametersModel_AnbarKala,
                            List_SelectModel_AnbarKala>(
                                list_ParametersModel_AnbarKala,
                                "[aott].SP_AnbarKala_List")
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
                mdlResponse<List_SelectModel_AnbarKala>>(
                    mdlResponseObj);
        }


        public Task<mdlResponse<List_SelectModel_AnbarKala>>
            InsertAnbarKalaAsync(
                Insert_ParametersModel_AnbarKala insert_ParametersModel_AnbarKala)
        {
            mdlResponse<List_SelectModel_AnbarKala>
                mdlResponseObj =
                new mdlResponse<List_SelectModel_AnbarKala>();

            try
            {
                mdlResponseObj =
                    DapperDALObj
                        .InsertAsync<
                            Insert_ParametersModel_AnbarKala,
                            List_SelectModel_AnbarKala>(
                                insert_ParametersModel_AnbarKala,
                                "[aott].SP_AnbarKala_Save")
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
                mdlResponse<List_SelectModel_AnbarKala>>(
                    mdlResponseObj);
        }


        public Task<mdlResponse<List_SelectModel_AnbarKala>>
            UpdateAnbarKalaAsync(
                Insert_ParametersModel_AnbarKala insert_ParametersModel_AnbarKala)
        {
            mdlResponse<List_SelectModel_AnbarKala>
                mdlResponseObj =
                new mdlResponse<List_SelectModel_AnbarKala>();

            try
            {
                mdlResponseObj =
                    DapperDALObj
                        .UpdateAsync<
                            Insert_ParametersModel_AnbarKala,
                            List_SelectModel_AnbarKala>(
                                insert_ParametersModel_AnbarKala,
                                "[aott].SP_AnbarKala_Save")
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
                mdlResponse<List_SelectModel_AnbarKala>>(
                    mdlResponseObj);
        }


        public Task<mdlResponse<List_SelectModel_AnbarKala>>
            DeleteAnbarKalaAsync(
                mdlEntityMultiRecordID delete_ParametersModel_Entity)
        {
            mdlResponse<List_SelectModel_AnbarKala>
                mdlResponseObj =
                new mdlResponse<List_SelectModel_AnbarKala>();

            try
            {
                mdlResponseObj =
                    DapperDALObj
                        .DeleteAsync<
                            mdlEntityMultiRecordID,
                            List_SelectModel_AnbarKala>(
                                delete_ParametersModel_Entity,
                                "[aott].SP_AnbarKala_Delete")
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
                mdlResponse<List_SelectModel_AnbarKala>>(
                    mdlResponseObj);
        }


        // متدهای مخصوص جدول واسط
        
        public async Task<mdlResponse<List_SelectModel_AnbarKala>> InsertByAppendAnbar(
            mdlEntityAppend appendModel)
        {
            mdlResponse<List_SelectModel_AnbarKala>
                mdlResponseObj =
                new mdlResponse<List_SelectModel_AnbarKala>();

            try
            {
                mdlResponseObj =
                    await DapperDALObj
                        .InsertAsync<
                            mdlEntityAppend,
                            List_SelectModel_AnbarKala>(
                                appendModel,
                                "[aott].SP_AnbarKala_Save_ByAppendAnbar");
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;

                mdlResponseObj.ResultMessageList.Add(
                    "خطا در انجام عملیات");

                mdlResponseObj.ResultMessageList.Add(
                    ex.Message.ToString());
            }

            return mdlResponseObj;
        }


        public async Task<mdlResponse<List_SelectModel_AnbarKala>> InsertByAppendKala(
            mdlEntityAppend appendModel)
        {
            mdlResponse<List_SelectModel_AnbarKala>
                mdlResponseObj =
                new mdlResponse<List_SelectModel_AnbarKala>();

            try
            {
                mdlResponseObj =
                    await DapperDALObj
                        .InsertAsync<
                            mdlEntityAppend,
                            List_SelectModel_AnbarKala>(
                                appendModel,
                                "[aott].SP_AnbarKala_Save_ByAppendKala");
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;

                mdlResponseObj.ResultMessageList.Add(
                    "خطا در انجام عملیات");

                mdlResponseObj.ResultMessageList.Add(
                    ex.Message.ToString());
            }

            return mdlResponseObj;
        }


        public async Task<mdlResponse<List_SelectModel_AnbarKala>> DeleteByDisAppend(
            mdlEntityAppend appendModel)
        {
            mdlResponse<List_SelectModel_AnbarKala>
                mdlResponseObj =
                new mdlResponse<List_SelectModel_AnbarKala>();

            try
            {
                mdlResponseObj =
                    await DapperDALObj
                        .DeleteAsync<
                            mdlEntityAppend,
                            List_SelectModel_AnbarKala>(
                                appendModel,
                                "[aott].SP_AnbarKala_Delete_ByDisAppend");
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;

                mdlResponseObj.ResultMessageList.Add(
                    "خطا در انجام عملیات");

                mdlResponseObj.ResultMessageList.Add(
                    ex.Message.ToString());
            }

            return mdlResponseObj;
        }


    }
}