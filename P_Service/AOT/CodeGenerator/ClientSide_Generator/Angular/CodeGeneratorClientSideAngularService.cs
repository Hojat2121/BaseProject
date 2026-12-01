using P_DAL;
using P_Model;
using P_Service.AOT.CodeGenerator.ClientSide_Generator.Angular;
using P_Service.AOT.CodeGenerator.ClientSide_Generator.Angular.append1;
using P_Service.AOT.CodeGenerator.ClientSide_Generator.Angular.append2;
using P_Service.AOT.CodeGenerator.ClientSide_Generator.Angular.ComponentRegistry;
using P_Service.AOT.CodeGenerator.ClientSide_Generator.Angular.form;
using P_Service.AOT.CodeGenerator.ClientSide_Generator.Angular.models;
using P_Service.AOT.CodeGenerator.ClientSide_Generator.Angular.services;
using P_Service.AOT.CodeGenerator.ServerSide_Generator;
using P_Service.GeneralService;
using P_Service.Report.Entity;
using P_Service.Report.EntityField;
using static Stimulsoft.Report.Func;

namespace P_Service
{
    public class CodeGeneratorClientSideAngularService
    {

        private readonly RequestContext _request;
        public CodeGeneratorClientSideAngularService(RequestContext request)
        {
            DapperDALObj = new DapperDAL(request);
            GeneralToolsObj = new GeneralTools(request);
            _request = request;
        }
        DapperDAL DapperDALObj;
        GeneralTools GeneralToolsObj;


        public async Task<mdlResponse<List_SelectModel_Entity>> CreateClientSideCodeAsync(mdlEntityOneRecordID entityRecordID)
        {
            mdlResponse<List_SelectModel_Entity> mdlResponseObj = new mdlResponse<List_SelectModel_Entity>();
            try
            {

                List_SelectModel_Entity entity = (await new EntityService(_request).ListEntityAsync(new List_ParametersModel_Entity() { RecordID = entityRecordID.RecordID })).SelectedList[0];

                var entityFieldParameters = new List_ParametersModel_EntityField { EntityRecordID = entity.RecordID, PageSize = 9999 };
                List<List_SelectModel_EntityField> entityFields = (await new EntityFieldService(_request).ListEntityFieldAsync(entityFieldParameters)).SelectedList;


                #region ClientSideGeneratCode
                mdlResponseObj = await new AngularModelGenerator(_request).GeneratCode(entity, entityFields);
                mdlResponseObj = await new AngularServiceGenerator(_request).GeneratCode(entity, entityFields);


                mdlResponseObj = await new AngularFormHtmlGenerator(_request).Generat(entity, entityFields);
                mdlResponseObj = await new AngularFormTSGenerator(_request).Generat(entity, entityFields);
                mdlResponseObj = await new AngularFormCSSGenerator(_request).Generat(entity, entityFields);

                mdlResponseObj = await new AngularListHtmlGenerator(_request).Generat(entity, entityFields);
                mdlResponseObj = await new AngularListTSGenerator(_request).Generat(entity, entityFields);
                mdlResponseObj = await new AngularListCSSGenerator(_request).Generat(entity, entityFields);

                mdlResponseObj = await new AngularSelectHtmlGenerator(_request).Generat(entity, entityFields);
                mdlResponseObj = await new AngularSelectTSGenerator(_request).Generat(entity, entityFields);
                mdlResponseObj = await new AngularSelectCSSGenerator(_request).Generat(entity, entityFields);

                if(entity.IsLinkTable)
                {
                    mdlResponseObj = await new AngularAppend1HtmlGenerator(_request).Generat(entity, entityFields);
                    mdlResponseObj = await new AngularAppend1TSGenerator(_request).Generat(entity, entityFields);
                    mdlResponseObj = await new AngularAppend1CSSGenerator(_request).Generat(entity, entityFields);

                    mdlResponseObj = await new AngularAppend2HtmlGenerator(_request).Generat(entity, entityFields);
                    mdlResponseObj = await new AngularAppend2TSGenerator(_request).Generat(entity, entityFields);
                    mdlResponseObj = await new AngularAppend2CSSGenerator(_request).Generat(entity, entityFields);

                }

                mdlResponseObj = await new ComponentRegistry(_request).UpdateComponentRegistry(entity, entityFields);
                #endregion



                await new MenuService(_request).InsertMenuAsync(new Insert_ParametersModel_Menu() { ParentMenuRecordID = Guid.Parse("feceff0e-801e-4669-b287-6bdbdab8de66"), SubSystemRecordID = Guid.Parse("83077247-f979-49de-8252-c7be9e84bb97"), MenuName = "لیست " + entity.EntityName, ModalTitle = "لیست " + entity.EntityName, ComponentName= $"{entity.EntityEnNameLower}-list",CurrentUserRecordID= entityRecordID.CurrentUserRecordID });

            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return mdlResponseObj;
        }


    }
}
