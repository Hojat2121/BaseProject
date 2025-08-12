
using P_Model.SfnSystemModels;
using P_DAL;
using P_Model;
using P_Service.GeneralService;
namespace P_Service.Report.SubSystem
{
    public class SubSystemService
    {
        private readonly RequestContext _request;
        public SubSystemService(RequestContext request)
        {
            DapperDALObj = new DapperDAL(request);
            GeneralToolsObj = new GeneralTools(request);
            _request = request;
        }
        DapperDAL DapperDALObj;
        GeneralTools GeneralToolsObj;

        public Task<mdlResponse<List_SelectModel_SubSystem>> ListSubSystemAsync(List_ParametersModel_SubSystem list_ParametersModel_SubSystem)
        {
            list_ParametersModel_SubSystem.ElementType = Enums_ElementType.grid.ToString();
            mdlResponse<List_SelectModel_SubSystem> mdlResponseObj = new mdlResponse<List_SelectModel_SubSystem>();
            try
            {
                mdlResponseObj = DapperDALObj.SelectAsync<List_ParametersModel_SubSystem, List_SelectModel_SubSystem>(list_ParametersModel_SubSystem, "[dbo].SP_SubSystem_List").Result;
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return Task.FromResult<mdlResponse<List_SelectModel_SubSystem>>(mdlResponseObj);
        }

        public Task<mdlResponse<List_SelectModel_SubSystem>> ListSubSystemForComboBoxAsync(List_ParametersModel_SubSystem list_ParametersModel_SubSystem)
        {
            list_ParametersModel_SubSystem.ElementType = Enums_ElementType.selectBox.ToString();
            mdlResponse<List_SelectModel_SubSystem> mdlResponseObj = new mdlResponse<List_SelectModel_SubSystem>();
            try
            {
                mdlResponseObj = DapperDALObj.SelectAsync<List_ParametersModel_SubSystem, List_SelectModel_SubSystem>(list_ParametersModel_SubSystem, "[dbo].SP_SubSystem_List").Result;
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return Task.FromResult<mdlResponse<List_SelectModel_SubSystem>>(mdlResponseObj);
        }


        public Task<mdlResponse<List_SelectModel_SubSystem>> InsertSubSystemAsync(Insert_ParametersModel_SubSystem insert_ParametersModel_SubSystem)
        {
            mdlResponse<List_SelectModel_SubSystem> mdlResponseObj = new mdlResponse<List_SelectModel_SubSystem>();
            try
            {
                mdlResponseObj = DapperDALObj.InsertAsync<Insert_ParametersModel_SubSystem, List_SelectModel_SubSystem>(insert_ParametersModel_SubSystem, "[dbo].SP_SubSystem_Save").Result;
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return Task.FromResult<mdlResponse<List_SelectModel_SubSystem>>(mdlResponseObj);
        }

        public Task<mdlResponse<List_SelectModel_SubSystem>> UpdateSubSystemAsync(Update_ParametersModel_SubSystem update_ParametersModel_SubSystem)
        {
            mdlResponse<List_SelectModel_SubSystem> mdlResponseObj = new mdlResponse<List_SelectModel_SubSystem>();
            try
            {
                mdlResponseObj = DapperDALObj.UpdateAsync<Update_ParametersModel_SubSystem, List_SelectModel_SubSystem>(update_ParametersModel_SubSystem, "[dbo].SP_SubSystem_Save").Result;
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return Task.FromResult<mdlResponse<List_SelectModel_SubSystem>>(mdlResponseObj);
        }


        public Task<mdlResponse<List_SelectModel_SubSystem>> DeleteSubSystemAsync(mdlEntityMultiRecordID delete_ParametersModel_SubSystem)
        {
            mdlResponse<List_SelectModel_SubSystem> mdlResponseObj = new mdlResponse<List_SelectModel_SubSystem>();
            try
            {
                mdlResponseObj = DapperDALObj.DeleteAsync<mdlEntityMultiRecordID, List_SelectModel_SubSystem>(delete_ParametersModel_SubSystem, "[dbo].SP_SubSystem_Delete").Result;
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return Task.FromResult<mdlResponse<List_SelectModel_SubSystem>>(mdlResponseObj);
        }

    }
}

