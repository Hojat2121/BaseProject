using P_DAL;
using P_Model;
using P_Service;
using P_Service.GeneralService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P_Api.Controllers.AOT.CodeGenerator
{
    public class CodeGeneratorService
    {

        private readonly RequestContext _request;
        public CodeGeneratorService(RequestContext request)
        {
            DapperDALObj = new DapperDAL(request);
            GeneralToolsObj = new GeneralTools(request);
            _request = request;
        }
        DapperDAL DapperDALObj;
        GeneralTools GeneralToolsObj;


        public async Task<mdlResponse<List_SelectModel_Entity>> GenerateAllCode(mdlEntityOneRecordID entityRecordID)
        {
            mdlResponse<List_SelectModel_Entity> mdlResponseObj = new mdlResponse<List_SelectModel_Entity>();
            try
            {
                mdlResponseObj = await new CodeGeneratorClientSideAngularService(_request).CreateClientSideCodeAsync(entityRecordID);
                mdlResponseObj = await new CodeGeneratorServerSideService(_request).CreateServerSideCodeAsync(entityRecordID);
                mdlResponseObj = await new CodeGeneratorServerSideSQL(_request).CreateServerSideCodeAsync(entityRecordID);

                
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
