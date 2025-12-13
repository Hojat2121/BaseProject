
using P_DAL;
using P_Model.SfnSystemModels;
using P_Model;
using P_Service.GeneralService;
namespace P_Service.Report.CompanySetting
{
    public class CompanySettingService
    {
        private readonly RequestContext _request;
        public CompanySettingService(RequestContext request)
        {
            _request = request;
            DapperDALObj = new DapperDAL(request);
            GeneralToolsObj = new GeneralTools(request);
        }
        DapperDAL DapperDALObj;
        GeneralTools GeneralToolsObj;

        public Task<mdlResponse<List_SelectModel_CompanySetting>> ListCompanySettingAsync(List_ParametersModel_CompanySetting list_ParametersModel_CompanySetting)
        {
            list_ParametersModel_CompanySetting.ElementType = Enums_ElementType.grid.ToString();
            mdlResponse<List_SelectModel_CompanySetting> mdlResponseObj = new mdlResponse<List_SelectModel_CompanySetting>();
            try
            {
                mdlResponseObj = DapperDALObj.SelectAsync<List_ParametersModel_CompanySetting, List_SelectModel_CompanySetting>(list_ParametersModel_CompanySetting, "[sec].SP_CompanySetting_List").Result;
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return Task.FromResult<mdlResponse<List_SelectModel_CompanySetting>>(mdlResponseObj);
        }

        public async Task<mdlResponse<List_SelectModel_CompanySetting>> ListCompanySettingForComboBoxAsync(List_ParametersModel_CompanySetting list_ParametersModel_CompanySetting)
        {
            list_ParametersModel_CompanySetting.ElementType = Enums_ElementType.selectBox.ToString();
            mdlResponse<List_SelectModel_CompanySetting> mdlResponseObj = new mdlResponse<List_SelectModel_CompanySetting>();
            try
            {
                mdlResponseObj = await DapperDALObj.SelectAsync<List_ParametersModel_CompanySetting, List_SelectModel_CompanySetting>(list_ParametersModel_CompanySetting, "[sec].SP_CompanySetting_List");
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return mdlResponseObj;
        }


        public async Task<mdlResponse<List_SelectModel_CompanySetting>> InsertCompanySettingAsync(Insert_ParametersModel_CompanySetting insert_ParametersModel_CompanySetting)
        {
            mdlResponse<List_SelectModel_CompanySetting> mdlResponseObj = new mdlResponse<List_SelectModel_CompanySetting>();
            try
            {
                mdlResponseObj =await DapperDALObj.InsertAsync<Insert_ParametersModel_CompanySetting, List_SelectModel_CompanySetting>(insert_ParametersModel_CompanySetting, "[sec].SP_CompanySetting_Save");
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return mdlResponseObj;
        }

        public async Task<mdlResponse<List_SelectModel_CompanySetting>> UpdateCompanySettingAsync(Insert_ParametersModel_CompanySetting insert_ParametersModel_CompanySetting)
        {
            mdlResponse<List_SelectModel_CompanySetting> mdlResponseObj = new mdlResponse<List_SelectModel_CompanySetting>();
            try
            {
                mdlResponseObj =await DapperDALObj.UpdateAsync<Insert_ParametersModel_CompanySetting, List_SelectModel_CompanySetting>(insert_ParametersModel_CompanySetting, "[sec].SP_CompanySetting_Save");
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return mdlResponseObj;
        }


        public async Task<mdlResponse<List_SelectModel_CompanySetting>> DeleteCompanySettingAsync(mdlEntityMultiRecordID delete_ParametersModel_CompanySetting)
        {
            mdlResponse<List_SelectModel_CompanySetting> mdlResponseObj = new mdlResponse<List_SelectModel_CompanySetting>();
            try
            {
                mdlResponseObj =await DapperDALObj.DeleteAsync<mdlEntityMultiRecordID, List_SelectModel_CompanySetting>(delete_ParametersModel_CompanySetting, "[sec].SP_CompanySetting_Delete");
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

