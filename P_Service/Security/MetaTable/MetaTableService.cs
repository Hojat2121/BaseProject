using P_Model.SfnSystemModels;
using P_DAL;
using P_Service.GeneralService;
using P_Model;
namespace P_Service.Report.MetaTable
{
    public class MetaTableService
    {
        private readonly RequestContext _request;
        public MetaTableService(RequestContext request)
        {
            DapperDALObj = new DapperDAL(request);
            GeneralToolsObj = new GeneralTools(request);
            _request = request;
        }
        DapperDAL DapperDALObj;
        GeneralTools GeneralToolsObj;

        public Task<mdlResponse<List_SelectModel_MetaTable>> ListMetaTableAsync(List_ParametersModel_MetaTable list_ParametersModel_MetaTable)
        {
            list_ParametersModel_MetaTable.ElementType = Enums_ElementType.grid.ToString();
            mdlResponse<List_SelectModel_MetaTable> mdlResponseObj = new mdlResponse<List_SelectModel_MetaTable>();
            try
            {
                mdlResponseObj = DapperDALObj.SelectAsync<List_ParametersModel_MetaTable, List_SelectModel_MetaTable>(list_ParametersModel_MetaTable, "[sec].SP_MetaTable_List").Result;
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return Task.FromResult<mdlResponse<List_SelectModel_MetaTable>>(mdlResponseObj);
        }

        public Task<mdlResponse<List_SelectModel_MetaTable>> ListMetaTableForComboBoxAsync(List_ParametersModel_MetaTable list_ParametersModel_MetaTable)
        {
            list_ParametersModel_MetaTable.ElementType = Enums_ElementType.selectBox.ToString();
            mdlResponse<List_SelectModel_MetaTable> mdlResponseObj = new mdlResponse<List_SelectModel_MetaTable>();
            try
            {
                mdlResponseObj = DapperDALObj.SelectAsync<List_ParametersModel_MetaTable, List_SelectModel_MetaTable>(list_ParametersModel_MetaTable, "[sec].SP_MetaTable_List").Result;
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return Task.FromResult<mdlResponse<List_SelectModel_MetaTable>>(mdlResponseObj);
        }


        public Task<mdlResponse<List_SelectModel_MetaTable>> InsertMetaTableAsync(Insert_ParametersModel_MetaTable insert_ParametersModel_MetaTable)
        {
            mdlResponse<List_SelectModel_MetaTable> mdlResponseObj = new mdlResponse<List_SelectModel_MetaTable>();
            try
            {
                mdlResponseObj = DapperDALObj.InsertAsync<Insert_ParametersModel_MetaTable, List_SelectModel_MetaTable>(insert_ParametersModel_MetaTable, "[sec].SP_MetaTable_Save").Result;
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return Task.FromResult<mdlResponse<List_SelectModel_MetaTable>>(mdlResponseObj);
        }

        public Task<mdlResponse<List_SelectModel_MetaTable>> UpdateMetaTableAsync(Insert_ParametersModel_MetaTable insert_ParametersModel_MetaTable)
        {
            mdlResponse<List_SelectModel_MetaTable> mdlResponseObj = new mdlResponse<List_SelectModel_MetaTable>();
            try
            {
                mdlResponseObj = DapperDALObj.UpdateAsync<Insert_ParametersModel_MetaTable, List_SelectModel_MetaTable>(insert_ParametersModel_MetaTable, "[sec].SP_MetaTable_Save").Result;
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return Task.FromResult<mdlResponse<List_SelectModel_MetaTable>>(mdlResponseObj);
        }


        public Task<mdlResponse<List_SelectModel_MetaTable>> DeleteMetaTableAsync(mdlEntityMultiRecordID delete_ParametersModel_MetaTable)
        {
            mdlResponse<List_SelectModel_MetaTable> mdlResponseObj = new mdlResponse<List_SelectModel_MetaTable>();
            try
            {
                mdlResponseObj = DapperDALObj.DeleteAsync<mdlEntityMultiRecordID, List_SelectModel_MetaTable>(delete_ParametersModel_MetaTable, "[sec].SP_MetaTable_Delete").Result;
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return Task.FromResult<mdlResponse<List_SelectModel_MetaTable>>(mdlResponseObj);
        }

    }
}

