using P_DAL;
using P_Model;
using P_Service.AOT.CodeGenerator.ClientSide_Generator.Angular.form;
using P_Service.AOT.CodeGenerator.ServerSide_Generator;
using P_Service.GeneralService;
using P_Service.Report.Entity;
using P_Service.Report.EntityField;

namespace P_Service
{
    public class CodeGeneratorServerSideService
    {

        private readonly RequestContext _request;
        public CodeGeneratorServerSideService(RequestContext request)
        {
            DapperDALObj = new DapperDAL(request);
            GeneralToolsObj = new GeneralTools(request);
            _request = request;
        }
        DapperDAL DapperDALObj;
        GeneralTools GeneralToolsObj;


        public async Task<mdlResponse<List_SelectModel_Entity>> CreateServerSideCodeAsync(mdlEntityOneRecordID entityRecordID)
        {
            mdlResponse<List_SelectModel_Entity> mdlResponseObj = new mdlResponse<List_SelectModel_Entity>();
            try
            {

                List_SelectModel_Entity entity = (await new EntityService(_request).ListEntityAsync(new List_ParametersModel_Entity() { RecordID = entityRecordID.RecordID })).SelectedList[0];

                var entityFieldParameters = new List_ParametersModel_EntityField { EntityRecordID = entity.RecordID, PageSize = 9999 };
                List<List_SelectModel_EntityField> entityFields = (await new EntityFieldService(_request).ListEntityFieldAsync(entityFieldParameters)).SelectedList;


                #region ServerSideGeneratCode
                mdlResponseObj = await new ControllerGenerator(_request).Generat(entity, entityFields);
                mdlResponseObj = await new ServiceGenerator(_request).Generat(entity, entityFields);

                mdlResponseObj = await new InesertModelGenerator(_request).Generat(entity, entityFields);
                mdlResponseObj = await new ParameterListModelGenerator(_request).Generat(entity, entityFields);
                mdlResponseObj = await new ListModelGenerator(_request).Generat(entity, entityFields);

                #endregion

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
