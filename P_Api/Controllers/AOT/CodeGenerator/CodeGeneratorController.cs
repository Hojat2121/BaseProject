using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using P_Api.Controllers.AOT.CodeGenerator;
using P_Model;
using P_Service;
using P_Service.Report.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectApi.Controllers
{
    [Route("api/AOT/[controller]/[action]")]
    [EnableCors("CorsPolicy")]
    [ApiController]
    public class CodeGeneratorController : ControllerBase
    {
        private readonly RequestContext _request;
        public CodeGeneratorController(RequestContext request)
        {
            _request = request;
            CodeGeneratorServiceObj = new CodeGeneratorService(_request);
        }
        CodeGeneratorService CodeGeneratorServiceObj;


        [HttpPost]
        [AuthorizationMetadata("ایجاد تمام کد ها", Enums_ActionType.Delete, true)]
        public async Task<mdlResponse<List_SelectModel_Entity>> GenerateAllCode([FromBody] mdlEntityOneRecordID entityRecordID)
        {
            return await CodeGeneratorServiceObj.GenerateAllCode(entityRecordID);
        }

    }
}
