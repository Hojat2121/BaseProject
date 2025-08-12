
using P_Model.SfnSystemModels;
using P_DAL;
using P_Service.GeneralService;
using P_Model;
namespace P_Service.Report.ReportDesign
{
    public class ReportDesignService
    {
        private readonly RequestContext _request;
        public ReportDesignService(RequestContext request)
        {
            DapperDALObj = new DapperDAL(request);
            GeneralToolsObj = new GeneralTools(request);
            _request = request;
        }
        DapperDAL DapperDALObj;
        GeneralTools GeneralToolsObj;

        public Task<mdlResponse<List_SelectModel_ReportDesign>> ListReportDesignAsync(List_ParametersModel_ReportDesign list_ParametersModel_ReportDesign)
        {
            list_ParametersModel_ReportDesign.ElementType = Enums_ElementType.grid.ToString();
            mdlResponse<List_SelectModel_ReportDesign> mdlResponseObj = new mdlResponse<List_SelectModel_ReportDesign>();
            try
            {
                mdlResponseObj = DapperDALObj.SelectAsync<List_ParametersModel_ReportDesign, List_SelectModel_ReportDesign>(list_ParametersModel_ReportDesign, "[sec].SP_ReportDesign_List").Result;
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return Task.FromResult<mdlResponse<List_SelectModel_ReportDesign>>(mdlResponseObj);
        }

        public Task<mdlResponse<List_SelectModel_ReportDesign>> ListReportDesignForComboBoxAsync(List_ParametersModel_ReportDesign list_ParametersModel_ReportDesign)
        {
            list_ParametersModel_ReportDesign.ElementType = Enums_ElementType.selectBox.ToString();
            mdlResponse<List_SelectModel_ReportDesign> mdlResponseObj = new mdlResponse<List_SelectModel_ReportDesign>();
            try
            {
                mdlResponseObj = DapperDALObj.SelectAsync<List_ParametersModel_ReportDesign, List_SelectModel_ReportDesign>(list_ParametersModel_ReportDesign, "[sec].SP_ReportDesign_List").Result;
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return Task.FromResult<mdlResponse<List_SelectModel_ReportDesign>>(mdlResponseObj);
        }


        public Task<mdlResponse<List_SelectModel_ReportDesign>> InsertReportDesignAsync(Insert_ParametersModel_ReportDesign insert_ParametersModel_ReportDesign)
        {
            mdlResponse<List_SelectModel_ReportDesign> mdlResponseObj = new mdlResponse<List_SelectModel_ReportDesign>();
            try
            {
                mdlResponseObj = DapperDALObj.InsertAsync<Insert_ParametersModel_ReportDesign, List_SelectModel_ReportDesign>(insert_ParametersModel_ReportDesign, "[sec].SP_ReportDesign_Save").Result;
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return Task.FromResult<mdlResponse<List_SelectModel_ReportDesign>>(mdlResponseObj);
        }

        public Task<mdlResponse<List_SelectModel_ReportDesign>> UpdateReportDesignAsync(Update_ParametersModel_ReportDesign update_ParametersModel_ReportDesign)
        {
            mdlResponse<List_SelectModel_ReportDesign> mdlResponseObj = new mdlResponse<List_SelectModel_ReportDesign>();
            try
            {
                mdlResponseObj = DapperDALObj.UpdateAsync<Update_ParametersModel_ReportDesign, List_SelectModel_ReportDesign>(update_ParametersModel_ReportDesign, "[sec].SP_ReportDesign_Save").Result;
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return Task.FromResult<mdlResponse<List_SelectModel_ReportDesign>>(mdlResponseObj);
        }


        public Task<mdlResponse<List_SelectModel_ReportDesign>> DeleteReportDesignAsync(mdlEntityMultiRecordID delete_ParametersModel_ReportDesign)
        {
            mdlResponse<List_SelectModel_ReportDesign> mdlResponseObj = new mdlResponse<List_SelectModel_ReportDesign>();
            try
            {
                mdlResponseObj = DapperDALObj.DeleteAsync<mdlEntityMultiRecordID, List_SelectModel_ReportDesign>(delete_ParametersModel_ReportDesign, "[sec].SP_ReportDesign_Delete").Result;
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return Task.FromResult<mdlResponse<List_SelectModel_ReportDesign>>(mdlResponseObj);
        }

    }
}

