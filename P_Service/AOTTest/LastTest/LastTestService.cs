using Microsoft.Extensions.Caching.Memory;
using P_DAL;
using P_Model;
using P_Service.GeneralService;
using P_Service.Report.ActionMethod;
using P_Service.Report.ReportDesign;
using P_Service.Report.ReportTools_service;
using System.Data;

namespace P_Service
{
    public class LastTestService
    {
        private readonly RequestContext _request;

        public LastTestService(RequestContext request)
        {
            DapperDALObj = new DapperDAL(request);
            GeneralToolsObj = new GeneralTools(request);
            _request = request;
        }

        DapperDAL DapperDALObj;
        GeneralTools GeneralToolsObj;


        public Task<mdlResponse<ReportTokenModel>> SaveReportObjList(
            List_ParametersModel_LastTest list_ParametersModel_LastTest)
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
                    "LastTestList";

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
                                        "LastTestController",

                                    ActionName =
                                        "ListLastTest",

                                    UserRecordID =
                                        list_ParametersModel_LastTest.CurrentUserRecordID
                                })
                            .Result
                            .SelectedList;

                    list_ParametersModel_LastTest.PageIndex = 0;

                    list_ParametersModel_LastTest.PageSize =
                        999999999;

                    list_ParametersModel_LastTest.ElementType =
                        Enums_ElementType.grid.ToString();

                    list_ParametersModel_LastTest.ActionMethodNames =
                        methods
                            .Select(ControllerAction =>
                                ControllerAction.ActionMethodName)
                            .ToList();

                    mdlReportObj.ReportDataSet =
                        GetReportObjectList(
                            list_ParametersModel_LastTest,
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
            List_ParametersModel_LastTest list_ParametersModel_LastTest,
            Enums_ReportPageType ReportPageType)
        {
            mdlResponse<List_SelectModel_LastTest>
                mdlResponseObj =
                new mdlResponse<List_SelectModel_LastTest>();

            DataSet DataSetObj = new DataSet();

            try
            {
                mdlResponseObj =
                    await DapperDALObj.SelectAsync<
                        List_ParametersModel_LastTest,
                        List_SelectModel_LastTest>(
                            list_ParametersModel_LastTest,
                            "[aott].SP_LastTest_List");

                if (mdlResponseObj.ResultTypeCode == 0)
                {
                    ReportTools ReportToolsObj =
                        new ReportTools(_request);

                    var dataList =
                        mdlResponseObj.SelectedList;

                    DataSetObj.Tables.Add(
                        ReportToolsObj.ConvertToTable<
                            List_SelectModel_LastTest>(
                                mdlResponseObj.SelectedList,
                                "LastTest"));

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


        public Task<mdlResponse<List_SelectModel_LastTest>> ListLastTestAsync(
            List_ParametersModel_LastTest list_ParametersModel_LastTest)
        {
            list_ParametersModel_LastTest.ElementType =
                Enums_ElementType.grid.ToString();

            mdlResponse<List_SelectModel_LastTest>
                mdlResponseObj =
                new mdlResponse<List_SelectModel_LastTest>();

            try
            {
                mdlResponseObj =
                    DapperDALObj
                        .SelectAsync<
                            List_ParametersModel_LastTest,
                            List_SelectModel_LastTest>(
                                list_ParametersModel_LastTest,
                                "[aott].SP_LastTest_List")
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
                mdlResponse<List_SelectModel_LastTest>>(
                    mdlResponseObj);
        }


        public Task<mdlResponse<List_SelectModel_LastTest>>
            ListLastTestForComboBoxAsync(
                List_ParametersModel_LastTest list_ParametersModel_LastTest)
        {
            list_ParametersModel_LastTest.ElementType =
                Enums_ElementType.selectBox.ToString();

            mdlResponse<List_SelectModel_LastTest>
                mdlResponseObj =
                new mdlResponse<List_SelectModel_LastTest>();

            try
            {
                mdlResponseObj =
                    DapperDALObj
                        .SelectAsync<
                            List_ParametersModel_LastTest,
                            List_SelectModel_LastTest>(
                                list_ParametersModel_LastTest,
                                "[aott].SP_LastTest_List")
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
                mdlResponse<List_SelectModel_LastTest>>(
                    mdlResponseObj);
        }


        public Task<mdlResponse<List_SelectModel_LastTest>>
            InsertLastTestAsync(
                Insert_ParametersModel_LastTest insert_ParametersModel_LastTest)
        {
            mdlResponse<List_SelectModel_LastTest>
                mdlResponseObj =
                new mdlResponse<List_SelectModel_LastTest>();

            try
            {
                mdlResponseObj =
                    DapperDALObj
                        .InsertAsync<
                            Insert_ParametersModel_LastTest,
                            List_SelectModel_LastTest>(
                                insert_ParametersModel_LastTest,
                                "[aott].SP_LastTest_Save")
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
                mdlResponse<List_SelectModel_LastTest>>(
                    mdlResponseObj);
        }


        public Task<mdlResponse<List_SelectModel_LastTest>>
            UpdateLastTestAsync(
                Insert_ParametersModel_LastTest insert_ParametersModel_LastTest)
        {
            mdlResponse<List_SelectModel_LastTest>
                mdlResponseObj =
                new mdlResponse<List_SelectModel_LastTest>();

            try
            {
                mdlResponseObj =
                    DapperDALObj
                        .UpdateAsync<
                            Insert_ParametersModel_LastTest,
                            List_SelectModel_LastTest>(
                                insert_ParametersModel_LastTest,
                                "[aott].SP_LastTest_Save")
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
                mdlResponse<List_SelectModel_LastTest>>(
                    mdlResponseObj);
        }


        public Task<mdlResponse<List_SelectModel_LastTest>>
            DeleteLastTestAsync(
                mdlEntityMultiRecordID delete_ParametersModel_Entity)
        {
            mdlResponse<List_SelectModel_LastTest>
                mdlResponseObj =
                new mdlResponse<List_SelectModel_LastTest>();

            try
            {
                mdlResponseObj =
                    DapperDALObj
                        .DeleteAsync<
                            mdlEntityMultiRecordID,
                            List_SelectModel_LastTest>(
                                delete_ParametersModel_Entity,
                                "[aott].SP_LastTest_Delete")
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
                mdlResponse<List_SelectModel_LastTest>>(
                    mdlResponseObj);
        }
    }
}