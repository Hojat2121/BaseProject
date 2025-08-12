using Azure.Core;
using P_DAL;
using P_Model.Security.Login;
using P_Model.SfnSystemModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P_Service.Security.Login
{
    public class LoginService
    {
        private readonly RequestContext _request;
        public LoginService(RequestContext request)
        {
            _request = request;
            DapperDALObj = new DapperDAL(request);
        }
        DapperDAL DapperDALObj;
        public async Task<mdlResponse<DataAfterTryToLogin>> Login(Login_ParametersModel login_ParametersModel)
        {
            mdlResponse<DataAfterTryToLogin> mdlResponseObj = new mdlResponse<DataAfterTryToLogin>();
            mdlResponseObj.ResultMessageList = new List<string>();

            try
            {
                mdlResponseObj.ResultTypeCode = 0;

                mdlResponseObj = await DapperDALObj.SelectAsync<Login_ParametersModel, DataAfterTryToLogin>(login_ParametersModel, "[sec].SP_Login");

                if (mdlResponseObj.SelectedList.Count > 0)
                {
                    mdlResponseObj.SelectedList[0].id = login_ParametersModel.id;
                    mdlResponseObj.SelectedList[0].CaptchaImageText = null;
                }




            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message);
            }

            return mdlResponseObj;
        }

        public async Task<mdlResponse<DataAfterTryToLogin>> getPageLoad_Info(Login_ParametersModel list_ParametersModel_Login)
        {
            mdlResponse<DataAfterTryToLogin> mdlResponseObj = new mdlResponse<DataAfterTryToLogin>();
            try
            {
                mdlResponseObj = await DapperDALObj.SelectAsync<Login_ParametersModel, DataAfterTryToLogin>(list_ParametersModel_Login, "[sec].SP_PageLoad_Info");
                if (mdlResponseObj.SelectedList.Count > 0)
                {
                    mdlResponseObj.SelectedList[0].id = Guid.NewGuid().ToString();
                }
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
