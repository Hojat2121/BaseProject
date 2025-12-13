using P_DAL;
using P_Model;
namespace P_Service
{
    public class RoleService
    {
        private readonly RequestContext _request;
        public RoleService(RequestContext request)
        {
            _request = request;
            DapperDALObj = new DapperDAL(request);
        }
        DapperDAL DapperDALObj;

        public async Task<mdlResponse<List_SelectModel_Role>> ListRoleAsync(List_ParametersModel_Role list_ParametersModel_Role)
        {
            list_ParametersModel_Role.ElementType = Enums_ElementType.grid.ToString();
            mdlResponse<List_SelectModel_Role> mdlResponseObj = new mdlResponse<List_SelectModel_Role>();
            try
            {
                mdlResponseObj = await DapperDALObj.SelectAsync<List_ParametersModel_Role, List_SelectModel_Role>(list_ParametersModel_Role, "[sec].SP_Role_List");
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return mdlResponseObj;
        }

        public async Task<mdlResponse<List_SelectModel_Role>> ListRoleForComboBoxAsync(List_ParametersModel_Role list_ParametersModel_Role)
        {
            list_ParametersModel_Role.ElementType = Enums_ElementType.selectBox.ToString();
            mdlResponse<List_SelectModel_Role> mdlResponseObj = new mdlResponse<List_SelectModel_Role>();
            try
            {
                mdlResponseObj = await DapperDALObj.SelectAsync<List_ParametersModel_Role, List_SelectModel_Role>(list_ParametersModel_Role, "[sec].SP_Role_List");
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return mdlResponseObj;
        }

        public async Task<mdlResponse<List_SelectModel_Role>> InsertRoleAsync(Insert_ParametersModel_Role insert_ParametersModel_Role)
        {
            mdlResponse<List_SelectModel_Role> mdlResponseObj = new mdlResponse<List_SelectModel_Role>();
            try
            {
                mdlResponseObj = await DapperDALObj.InsertAsync<Insert_ParametersModel_Role, List_SelectModel_Role>(insert_ParametersModel_Role, "[sec].SP_Role_Save");
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return mdlResponseObj;
        }

        public async Task<mdlResponse<List_SelectModel_Role>> UpdateRoleAsync(Insert_ParametersModel_Role insert_ParametersModel_Role)
        {
            mdlResponse<List_SelectModel_Role> mdlResponseObj = new mdlResponse<List_SelectModel_Role>();
            try
            {
                mdlResponseObj = await DapperDALObj.UpdateAsync<Insert_ParametersModel_Role, List_SelectModel_Role>(insert_ParametersModel_Role, "[sec].SP_Role_Save");
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return mdlResponseObj;
        }


        public async Task<mdlResponse<List_SelectModel_Role>> DeleteRoleAsync(mdlEntityMultiRecordID delete_ParametersModel_Role)
        {
            mdlResponse<List_SelectModel_Role> mdlResponseObj = new mdlResponse<List_SelectModel_Role>();
            try
            {
                mdlResponseObj = await DapperDALObj.DeleteAsync<mdlEntityMultiRecordID, List_SelectModel_Role>(delete_ParametersModel_Role, "[sec].SP_Role_Delete");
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

