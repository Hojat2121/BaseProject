
using Microsoft.AspNetCore.Mvc;
using P_DAL;
using P_Model;
using P_Service.GeneralService;
using P_Service.Report.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace P_Service.AOT.CodeGenerator.ClientSide_Generator.Angular.form
{
    internal class ServiceGenerator
    {
        private readonly RequestContext _request;

        private DapperDAL DapperDALObj;
        private GeneralTools GeneralToolsObj;

        public ServiceGenerator(RequestContext request)
        {
            DapperDALObj = new DapperDAL(request);
            GeneralToolsObj = new GeneralTools(request);
            _request = request;
        }

        public async Task<mdlResponse<List_SelectModel_Entity>> Generat(
            List_SelectModel_Entity entity,
            List<List_SelectModel_EntityField> entityFields)
        {
            string mainPath = await GeneralToolsObj.GetProjectPath();

            string htmlPath = Path.Combine(
                mainPath,
                "P_Service",
                entity.ModuleFolderNameUpper,
                entity.EntityEnNameUpper
            );

            Directory.CreateDirectory(htmlPath);

            string serviceCode = GenerateService(entity);

            string serviceFilePath = Path.Combine(
                htmlPath,
                $"{entity.EntityEnNameUpper}Service.cs"
            );

            await File.WriteAllTextAsync(
                serviceFilePath,
                serviceCode,
                Encoding.UTF8
            );

            return new mdlResponse<List_SelectModel_Entity>()
            {
                ResultTypeCode = 0,
                SelectedList = new List<List_SelectModel_Entity>()
                {
                    entity
                }
            };
        }

        private string GenerateService(List_SelectModel_Entity entity)
        {
            string entityName = entity.EntityEnNameUpper;

            string serviceClassName =
                $"{entityName}Service";

            string listParameterModelName =
                $"List_ParametersModel_{entityName}";

            string listSelectModelName =
                $"List_SelectModel_{entityName}";

            string insertParameterModelName =
                $"Insert_ParametersModel_{entityName}";

            string listParameterVariableName =
                $"list_ParametersModel_{entityName}";

            string insertParameterVariableName =
                $"insert_ParametersModel_{entityName}";

            string deleteParameterVariableName =
                "delete_ParametersModel_Entity";

            string controllerName =
                $"{entityName}Controller";

            string listStoredProcedure =
                $"[{entity.SchemaName}].SP_{entityName}_List";

            string saveStoredProcedure =
                $"[{entity.SchemaName}].SP_{entityName}_Save";

            string deleteStoredProcedure =
                $"[{entity.SchemaName}].SP_{entityName}_Delete";

    
            // متدهای مخصوص جدول واسط
            string linkTableMethods = string.Empty;

            if (entity.IsLinkTable == true)
            {
                linkTableMethods = $$"""

        public async Task<mdlResponse<{{listSelectModelName}}>> InsertByAppend{{entity.LinkEntity1EnNameUpper}}(
            mdlEntityAppend appendModel)
        {
            mdlResponse<{{listSelectModelName}}>
                mdlResponseObj =
                new mdlResponse<{{listSelectModelName}}>();

            try
            {
                mdlResponseObj =
                    await DapperDALObj
                        .InsertAsync<
                            mdlEntityAppend,
                            {{listSelectModelName}}>(
                                appendModel,
                                "[{{entity.SchemaName}}].SP_{{entityName}}_Save_ByAppend{{entity.LinkEntity1EnNameUpper}}");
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


        public async Task<mdlResponse<{{listSelectModelName}}>> InsertByAppend{{entity.LinkEntity2EnNameUpper}}(
            mdlEntityAppend appendModel)
        {
            mdlResponse<{{listSelectModelName}}>
                mdlResponseObj =
                new mdlResponse<{{listSelectModelName}}>();

            try
            {
                mdlResponseObj =
                    await DapperDALObj
                        .InsertAsync<
                            mdlEntityAppend,
                            {{listSelectModelName}}>(
                                appendModel,
                                "[{{entity.SchemaName}}].SP_{{entityName}}_Save_ByAppend{{entity.LinkEntity2EnNameUpper}}");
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


        public async Task<mdlResponse<{{listSelectModelName}}>> DeleteByDisAppend(
            mdlEntityAppend appendModel)
        {
            mdlResponse<{{listSelectModelName}}>
                mdlResponseObj =
                new mdlResponse<{{listSelectModelName}}>();

            try
            {
                mdlResponseObj =
                    await DapperDALObj
                        .DeleteAsync<
                            mdlEntityAppend,
                            {{listSelectModelName}}>(
                                appendModel,
                                "[{{entity.SchemaName}}].SP_{{entityName}}_Delete_ByDisAppend");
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

""";
            }

            return $$"""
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
    public class {{serviceClassName}}
    {
        private readonly RequestContext _request;

        public {{serviceClassName}}(RequestContext request)
        {
            DapperDALObj = new DapperDAL(request);
            GeneralToolsObj = new GeneralTools(request);
            _request = request;
        }

        DapperDAL DapperDALObj;
        GeneralTools GeneralToolsObj;


        public Task<mdlResponse<ReportTokenModel>> SaveReportObjList(
            {{listParameterModelName}} {{listParameterVariableName}})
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
                    "{{entityName}}List";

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
                                        "{{controllerName}}",

                                    ActionName =
                                        "List{{entityName}}",

                                    UserRecordID =
                                        {{listParameterVariableName}}.CurrentUserRecordID
                                })
                            .Result
                            .SelectedList;

                    {{listParameterVariableName}}.PageIndex = 0;

                    {{listParameterVariableName}}.PageSize =
                        999999999;

                    {{listParameterVariableName}}.ElementType =
                        Enums_ElementType.grid.ToString();

                    {{listParameterVariableName}}.ActionMethodNames =
                        methods
                            .Select(ControllerAction =>
                                ControllerAction.ActionMethodName)
                            .ToList();

                    mdlReportObj.ReportDataSet =
                        GetReportObjectList(
                            {{listParameterVariableName}},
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
            {{listParameterModelName}} {{listParameterVariableName}},
            Enums_ReportPageType ReportPageType)
        {
            mdlResponse<{{listSelectModelName}}>
                mdlResponseObj =
                new mdlResponse<{{listSelectModelName}}>();

            DataSet DataSetObj = new DataSet();

            try
            {
                mdlResponseObj =
                    await DapperDALObj.SelectAsync<
                        {{listParameterModelName}},
                        {{listSelectModelName}}>(
                            {{listParameterVariableName}},
                            "{{listStoredProcedure}}");

                if (mdlResponseObj.ResultTypeCode == 0)
                {
                    ReportTools ReportToolsObj =
                        new ReportTools(_request);

                    var dataList =
                        mdlResponseObj.SelectedList;

                    DataSetObj.Tables.Add(
                        ReportToolsObj.ConvertToTable<
                            {{listSelectModelName}}>(
                                mdlResponseObj.SelectedList,
                                "{{entityName}}"));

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


        public Task<mdlResponse<{{listSelectModelName}}>> List{{entityName}}Async(
            {{listParameterModelName}} {{listParameterVariableName}})
        {
            {{listParameterVariableName}}.ElementType =
                Enums_ElementType.grid.ToString();

            mdlResponse<{{listSelectModelName}}>
                mdlResponseObj =
                new mdlResponse<{{listSelectModelName}}>();

            try
            {
                mdlResponseObj =
                    DapperDALObj
                        .SelectAsync<
                            {{listParameterModelName}},
                            {{listSelectModelName}}>(
                                {{listParameterVariableName}},
                                "{{listStoredProcedure}}")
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
                mdlResponse<{{listSelectModelName}}>>(
                    mdlResponseObj);
        }


        public Task<mdlResponse<{{listSelectModelName}}>>
            List{{entityName}}ForComboBoxAsync(
                {{listParameterModelName}} {{listParameterVariableName}})
        {
            {{listParameterVariableName}}.ElementType =
                Enums_ElementType.selectBox.ToString();

            mdlResponse<{{listSelectModelName}}>
                mdlResponseObj =
                new mdlResponse<{{listSelectModelName}}>();

            try
            {
                mdlResponseObj =
                    DapperDALObj
                        .SelectAsync<
                            {{listParameterModelName}},
                            {{listSelectModelName}}>(
                                {{listParameterVariableName}},
                                "{{listStoredProcedure}}")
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
                mdlResponse<{{listSelectModelName}}>>(
                    mdlResponseObj);
        }


        public Task<mdlResponse<{{listSelectModelName}}>>
            Insert{{entityName}}Async(
                {{insertParameterModelName}} {{insertParameterVariableName}})
        {
            mdlResponse<{{listSelectModelName}}>
                mdlResponseObj =
                new mdlResponse<{{listSelectModelName}}>();

            try
            {
                mdlResponseObj =
                    DapperDALObj
                        .InsertAsync<
                            {{insertParameterModelName}},
                            {{listSelectModelName}}>(
                                {{insertParameterVariableName}},
                                "{{saveStoredProcedure}}")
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
                mdlResponse<{{listSelectModelName}}>>(
                    mdlResponseObj);
        }


        public Task<mdlResponse<{{listSelectModelName}}>>
            Update{{entityName}}Async(
                {{insertParameterModelName}} {{insertParameterVariableName}})
        {
            mdlResponse<{{listSelectModelName}}>
                mdlResponseObj =
                new mdlResponse<{{listSelectModelName}}>();

            try
            {
                mdlResponseObj =
                    DapperDALObj
                        .UpdateAsync<
                            {{insertParameterModelName}},
                            {{listSelectModelName}}>(
                                {{insertParameterVariableName}},
                                "{{saveStoredProcedure}}")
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
                mdlResponse<{{listSelectModelName}}>>(
                    mdlResponseObj);
        }


        public Task<mdlResponse<{{listSelectModelName}}>>
            Delete{{entityName}}Async(
                mdlEntityMultiRecordID {{deleteParameterVariableName}})
        {
            mdlResponse<{{listSelectModelName}}>
                mdlResponseObj =
                new mdlResponse<{{listSelectModelName}}>();

            try
            {
                mdlResponseObj =
                    DapperDALObj
                        .DeleteAsync<
                            mdlEntityMultiRecordID,
                            {{listSelectModelName}}>(
                                {{deleteParameterVariableName}},
                                "{{deleteStoredProcedure}}")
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
                mdlResponse<{{listSelectModelName}}>>(
                    mdlResponseObj);
        }


        // متدهای مخصوص جدول واسط
        {{linkTableMethods}}

    }
}
""";
        }
    }
}
