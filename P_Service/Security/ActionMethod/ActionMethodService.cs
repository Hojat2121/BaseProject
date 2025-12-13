
using P_DAL;
using P_Model;
using P_Model.SfnSystemModels;
using P_Service.GeneralService;
namespace P_Service.Report.ActionMethod
{
    public class ActionMethodService
    {
        private readonly RequestContext _request;
        public ActionMethodService(RequestContext request)
        {
            DapperDALObj = new DapperDAL(request);
            GeneralToolsObj = new GeneralTools(request);
            _request = request;
        }
        DapperDAL DapperDALObj;
        GeneralTools GeneralToolsObj;

        public async Task<mdlResponse<List_SelectModel_ActionMethod>> ListActionMethodAsync(List_ParametersModel_ActionMethod list_ParametersModel_ActionMethod)
        {
            list_ParametersModel_ActionMethod.ElementType = Enums_ElementType.grid.ToString();
            mdlResponse<List_SelectModel_ActionMethod> mdlResponseObj = new mdlResponse<List_SelectModel_ActionMethod>();
            try
            {
                mdlResponseObj =await DapperDALObj.SelectAsync<List_ParametersModel_ActionMethod, List_SelectModel_ActionMethod>(list_ParametersModel_ActionMethod, "[dbo].SP_ActionMethod_List");
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return mdlResponseObj;
        }

        public async Task<mdlResponse<List_SelectModel_ActionMethod>> ListUserAccessActionMethodAsync(List_ParametersModel_UserAccessActionMethods list_ParametersModel_UserAccessActionMethods)
        {
            mdlResponse<List_SelectModel_ActionMethod> mdlResponseObj = new mdlResponse<List_SelectModel_ActionMethod>();
            try
            {
                mdlResponseObj =await DapperDALObj.SelectAsync<List_ParametersModel_UserAccessActionMethods, List_SelectModel_ActionMethod>(list_ParametersModel_UserAccessActionMethods, "[sec].SP_GetUserAccessActionMethods");
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return mdlResponseObj;
        }

        public async Task<mdlResponse<List_SelectModel_ActionMethod>> ListActionMethodForComboBoxAsync(List_ParametersModel_ActionMethod list_ParametersModel_ActionMethod)
        {
            list_ParametersModel_ActionMethod.ElementType = Enums_ElementType.selectBox.ToString();
            mdlResponse<List_SelectModel_ActionMethod> mdlResponseObj = new mdlResponse<List_SelectModel_ActionMethod>();
            try
            {
                mdlResponseObj =await DapperDALObj.SelectAsync<List_ParametersModel_ActionMethod, List_SelectModel_ActionMethod>(list_ParametersModel_ActionMethod, "[dbo].SP_ActionMethod_List");
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return mdlResponseObj;
        }


        public async Task<mdlResponse<List_SelectModel_ActionMethod>> InsertActionMethodAsync(Insert_ParametersModel_ActionMethod insert_ParametersModel_ActionMethod)
        {
            mdlResponse<List_SelectModel_ActionMethod> mdlResponseObj = new mdlResponse<List_SelectModel_ActionMethod>();
            try
            {
                mdlResponseObj =await DapperDALObj.InsertAsync<Insert_ParametersModel_ActionMethod, List_SelectModel_ActionMethod>(insert_ParametersModel_ActionMethod, "[dbo].SP_ActionMethod_Save");
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return mdlResponseObj;
        }

        public async Task<mdlResponse<List_SelectModel_ActionMethod>> UpdateActionMethodAsync(Insert_ParametersModel_ActionMethod insert_ParametersModel_ActionMethod)
        {
            mdlResponse<List_SelectModel_ActionMethod> mdlResponseObj = new mdlResponse<List_SelectModel_ActionMethod>();
            try
            {
                mdlResponseObj =await DapperDALObj.UpdateAsync<Insert_ParametersModel_ActionMethod, List_SelectModel_ActionMethod>(insert_ParametersModel_ActionMethod, "[dbo].SP_ActionMethod_Save");
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return mdlResponseObj;
        }


        public async Task<mdlResponse<List_SelectModel_ActionMethod>> DeleteActionMethodAsync(mdlEntityMultiRecordID delete_ParametersModel_ActionMethod)
        {
            mdlResponse<List_SelectModel_ActionMethod> mdlResponseObj = new mdlResponse<List_SelectModel_ActionMethod>();
            try
            {
                mdlResponseObj =await DapperDALObj.DeleteAsync<mdlEntityMultiRecordID, List_SelectModel_ActionMethod>(delete_ParametersModel_ActionMethod, "[dbo].SP_ActionMethod_Delete");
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

