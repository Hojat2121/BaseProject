
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using P_Model;
using P_Model.SfnSystemModels;
using P_Service.Public.Menu;
using ProjectMode;

namespace P_Api.Controllers
{
    [Route("api/Security/[controller]/[action]")]
    [EnableCors("CorsPolicy")]
    [ApiController]

    public class MenuController : ControllerBase
    {

        private readonly RequestContext _request;
        public MenuController(RequestContext request)
        {
            _request = request;
            MenuServiceObj = new MenuService(request);
        }
        MenuService MenuServiceObj;


        [HttpPost]
        [AuthorizationMetadata("نمایش لیست منو ها برای فرم ها", Enums_ActionType.GridSelect, true)]
        public async Task<mdlResponse<List_SelectModel_Menu>> ListMenu([FromBody] List_ParametersModel_Menu list_ParametersModel_Menu)
        {
            return await MenuServiceObj.ListMenuAsync(list_ParametersModel_Menu);
        }

        [HttpPost]
        [AuthorizationMetadata("نمایش نام منو ها برای انتخابگرها", Enums_ActionType.ComboSelect, true)]
        public async Task<mdlResponse<List_SelectModel_Menu>> ListMenuForComboBox([FromBody] List_ParametersModel_Menu list_ParametersModel_Menu)
        {
            return await MenuServiceObj.ListMenuForComboBoxAsync(list_ParametersModel_Menu);
        }

        [HttpPost]
        [AuthorizationMetadata("نمایش نام منو ها برای صفحه اصلی", Enums_ActionType.ComboSelect, true)]
        public async Task<mdlResponse<List_SelectModel_PageMenu>> ListMenuForPageMenu([FromBody] List_ParametersModel_Menu list_ParametersModel_Menu)
        {
            return await MenuServiceObj.ListMenuForPageMenuAsync(list_ParametersModel_Menu);
        }

        [HttpPost]
        [AuthorizationMetadata("ثبت منو جدید", Enums_ActionType.Insert, true)]
        public async Task<mdlResponse<List_SelectModel_Menu>> InsertMenu([FromBody] Insert_ParametersModel_Menu insert_ParametersModel_Menu)
        {
            return await MenuServiceObj.InsertMenuAsync(insert_ParametersModel_Menu);
        }
        [HttpPost]
        [AuthorizationMetadata("ویرایش منو", Enums_ActionType.Update, true)]
        public async Task<mdlResponse<List_SelectModel_Menu>> UpdateMenu([FromBody] Update_ParametersModel_Menu update_ParametersModel_Menu)
        {
            return await MenuServiceObj.UpdateMenuAsync(update_ParametersModel_Menu);
        }
        [HttpPost]
        [AuthorizationMetadata("حذف منو", Enums_ActionType.Delete, true)]
        public async Task<mdlResponse<List_SelectModel_Menu>> DeleteMenu([FromBody] mdlEntityMultiRecordID delete_ParametersModel_Menu)
        {
            return await MenuServiceObj.DeleteMenuAsync(delete_ParametersModel_Menu);
        }

    }
}
