
using System;
using System.Threading.Tasks;
using P_Model;
using P_DAL;
using P_Service;

//using P_Service; //Report.ReportTools;
using System.Data;
using Newtonsoft.Json;
using P_Service.GeneralService;

namespace P_Service //.Public.InfoType
{
    public class InfoTypeService
    {
        private readonly RequestContext? _request;
        public InfoTypeService(RequestContext request)
        {
            DapperDALObj = new DapperDAL(request);
            _request = request;GeneralToolsObj = new GeneralTools(request);
        }
        DapperDAL DapperDALObj;
        GeneralTools GeneralToolsObj;

       public async Task<mdlResponse<List_SelectModel_InfoType>> ListInfoTypeAsync(List_ParametersModel_InfoType list_ParametersModel_InfoType)
        {
            list_ParametersModel_InfoType.ElementType = Enums_ElementType.grid.ToString();
            mdlResponse<List_SelectModel_InfoType> mdlResponseObj = new mdlResponse<List_SelectModel_InfoType>();
            try
            {
                mdlResponseObj =await DapperDALObj.SelectAsync<List_ParametersModel_InfoType, List_SelectModel_InfoType>(list_ParametersModel_InfoType, "SP_InfoType_List");
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return mdlResponseObj;//mdlResponse<List_SelectModel_InfoType>>(mdlResponseObj);
        }

       public async Task<mdlResponse<List_SelectModel_InfoType>> ListInfoTypeForComboBoxAsync(List_ParametersModel_InfoType list_ParametersModel_InfoType)
        {
            list_ParametersModel_InfoType.ElementType = Enums_ElementType.selectBox.ToString();
            mdlResponse<List_SelectModel_InfoType> mdlResponseObj = new mdlResponse<List_SelectModel_InfoType>();
            try
            {
                mdlResponseObj =await DapperDALObj.SelectAsync<List_ParametersModel_InfoType, List_SelectModel_InfoType>(list_ParametersModel_InfoType, "SP_InfoType_List");
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return mdlResponseObj;//mdlResponse<List_SelectModel_InfoType>>(mdlResponseObj);
        }


       public async Task<mdlResponse<List_SelectModel_InfoType>> InsertInfoTypeAsync(Insert_ParametersModel_InfoType insert_ParametersModel_InfoType)
        {
            mdlResponse<List_SelectModel_InfoType> mdlResponseObj = new mdlResponse<List_SelectModel_InfoType>();
            try
            {
                mdlResponseObj =await DapperDALObj.InsertAsync<Insert_ParametersModel_InfoType, List_SelectModel_InfoType>(insert_ParametersModel_InfoType, "SP_InfoType_Save");
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return mdlResponseObj;//mdlResponse<List_SelectModel_InfoType>>(mdlResponseObj);
        }

       public async Task<mdlResponse<List_SelectModel_InfoType>> UpdateInfoTypeAsync(Update_ParametersModel_InfoType update_ParametersModel_InfoType)
        {
            mdlResponse<List_SelectModel_InfoType> mdlResponseObj = new mdlResponse<List_SelectModel_InfoType>();
            try
            {
                mdlResponseObj =await DapperDALObj.UpdateAsync<Update_ParametersModel_InfoType, List_SelectModel_InfoType>(update_ParametersModel_InfoType, "SP_InfoType_Save");
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return mdlResponseObj;//mdlResponse<List_SelectModel_InfoType>>(mdlResponseObj);
        }


       public async Task<mdlResponse<List_SelectModel_InfoType>> DeleteInfoTypeAsync(mdlEntityMultiRecordID delete_ParametersModel_InfoType)
        {
            mdlResponse<List_SelectModel_InfoType> mdlResponseObj = new mdlResponse<List_SelectModel_InfoType>();
            try
            {
                mdlResponseObj =await DapperDALObj.DeleteAsync<mdlEntityMultiRecordID, List_SelectModel_InfoType>(delete_ParametersModel_InfoType, "SP_InfoType_Delete");
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return mdlResponseObj;//mdlResponse<List_SelectModel_InfoType>>(mdlResponseObj);
        }

    }
}

