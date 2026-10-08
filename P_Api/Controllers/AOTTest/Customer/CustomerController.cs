using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using P_Model;
using P_Model.SfnSystemModels;
using P_Service;

namespace ProjectApi.Controllers
{
    [Route("api/AOTTest/[controller]/[action]")]
    [EnableCors("CorsPolicy")]
    [ApiController]

    public class CustomerController : ControllerBase
    {
        private readonly RequestContext _request;

        public CustomerController(RequestContext request)
        {
            _request = request;
            CustomerServiceObj = new CustomerService(_request);
        }

        CustomerService CustomerServiceObj;


        [HttpPost]
        [AuthorizationMetadata("گزارش لیست مشتری", Enums_ActionType.ViewReport)]
        public async Task<mdlResponse<ReportTokenModel>> ViewReportList(
            [FromBody] List_ParametersModel_Customer list_ParametersModel_Customer)
        {
            return await CustomerServiceObj.SaveReportObjList(
                list_ParametersModel_Customer);
        }


        [HttpPost]
        [AuthorizationMetadata("ویرایش گزارش لیست مشتری", Enums_ActionType.DesignReport)]
        public async Task<mdlResponse<ReportTokenModel>> DesignReportList(
            [FromBody] List_ParametersModel_Customer list_ParametersModel_Customer)
        {
            return await CustomerServiceObj.SaveReportObjList(
                list_ParametersModel_Customer);
        }


        [HttpPost]
        [AuthorizationMetadata("نمایش لیست مشتری ها برای فرم ها", Enums_ActionType.GridSelect, true)]
        public async Task<mdlResponse<List_SelectModel_Customer>> ListCustomer(
            [FromBody] List_ParametersModel_Customer list_ParametersModel_Customer)
        {
            return await CustomerServiceObj.ListCustomerAsync(
                list_ParametersModel_Customer);
        }


        [HttpPost]
        [AuthorizationMetadata("نمایش نام مشتری ها برای انتخابگرها", Enums_ActionType.ComboSelect, true)]
        public async Task<mdlResponse<List_SelectModel_Customer>> ListCustomerForComboBox(
            [FromBody] List_ParametersModel_Customer list_ParametersModel_Customer)
        {
            return await CustomerServiceObj.ListCustomerForComboBoxAsync(
                list_ParametersModel_Customer);
        }


        [HttpPost]
        [AuthorizationMetadata("ثبت مشتری جدید", Enums_ActionType.Insert, true)]
        public async Task<mdlResponse<List_SelectModel_Customer>> InsertCustomer(
            [FromBody] Insert_ParametersModel_Customer insert_ParametersModel_Customer)
        {
            return await CustomerServiceObj.InsertCustomerAsync(
                insert_ParametersModel_Customer);
        }


        [HttpPost]
        [AuthorizationMetadata("ویرایش مشتری", Enums_ActionType.Update, true)]
        public async Task<mdlResponse<List_SelectModel_Customer>> UpdateCustomer(
            [FromBody] Insert_ParametersModel_Customer insert_ParametersModel_Customer)
        {
            return await CustomerServiceObj.UpdateCustomerAsync(
                insert_ParametersModel_Customer);
        }


        [HttpPost]
        [AuthorizationMetadata("حذف مشتری", Enums_ActionType.Delete, true)]
        public async Task<mdlResponse<List_SelectModel_Customer>> DeleteCustomer(
            [FromBody] mdlEntityMultiRecordID delete_ParametersModel_Entity)
        {
            return await CustomerServiceObj.DeleteCustomerAsync(
                delete_ParametersModel_Entity);
        }
    }
}