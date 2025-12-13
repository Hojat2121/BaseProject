
using System;
using System.Threading.Tasks;
using System.Data;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using P_DAL;
using FastMember;
using P_Service.GeneralService;
using P_Model;
using P_Service.Report.CompanySetting;
using P_Service.Report.MetaTable;

namespace P_Service.Report.ReportTools_service
{
    public class ReportTools
    {
        private readonly RequestContext _request;
        public ReportTools(RequestContext request)
        {

            _request = request;
            DapperDALObj = new DapperDAL(request);
            GeneralToolsObj = new GeneralTools(request);
        }
        DapperDAL DapperDALObj;
        GeneralTools GeneralToolsObj;

        //public Task<mdlResponse<List_SelectModel_LastReportDataSet>> ListLastReportDataSetAsync(List_ParametersModel_LastReportDataSet list_ParametersModel_LastReportDataSet)
        //{
        //    list_ParametersModel_LastReportDataSet.ElementType = Enums_ElementType.grid.ToString();
        //    mdlResponse<List_SelectModel_LastReportDataSet> mdlResponseObj = new mdlResponse<List_SelectModel_LastReportDataSet>();
        //    try
        //    {
        //        mdlResponseObj = DapperDALObj.Select<List_ParametersModel_LastReportDataSet, List_SelectModel_LastReportDataSet>(list_ParametersModel_LastReportDataSet, "[sec].SP_LastReportDataSet_List");
        //    }
        //    catch (Exception ex)
        //    {
        //        mdlResponseObj.ResultTypeCode = -20;
        //        mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
        //        mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
        //    }
        //    return Task.FromResult<mdlResponse<List_SelectModel_LastReportDataSet>>(mdlResponseObj);
        //}

        //public Task<mdlResponse<List_SelectModel_LastReportDataSet>> ListLastReportDataSetForComboBoxAsync(List_ParametersModel_LastReportDataSet list_ParametersModel_LastReportDataSet)
        //{
        //    list_ParametersModel_LastReportDataSet.ElementType = Enums_ElementType.selectBox.ToString();
        //    mdlResponse<List_SelectModel_LastReportDataSet> mdlResponseObj = new mdlResponse<List_SelectModel_LastReportDataSet>();
        //    try
        //    {
        //        mdlResponseObj = DapperDALObj.Select<List_ParametersModel_LastReportDataSet, List_SelectModel_LastReportDataSet>(list_ParametersModel_LastReportDataSet, "[sec].SP_LastReportDataSet_List");
        //    }
        //    catch (Exception ex)
        //    {
        //        mdlResponseObj.ResultTypeCode = -20;
        //        mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
        //        mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
        //    }
        //    return Task.FromResult<mdlResponse<List_SelectModel_LastReportDataSet>>(mdlResponseObj);
        //}


        //public Task<mdlResponse<List_SelectModel_LastReportDataSet>> InsertLastReportDataSetAsync(Insert_ParametersModel_LastReportDataSet insert_ParametersModel_LastReportDataSet)
        //{
        //    mdlResponse<List_SelectModel_LastReportDataSet> mdlResponseObj = new mdlResponse<List_SelectModel_LastReportDataSet>();
        //    try
        //    {
        //        mdlResponseObj = DapperDALObj.Insert<Insert_ParametersModel_LastReportDataSet, List_SelectModel_LastReportDataSet>(insert_ParametersModel_LastReportDataSet, "[sec].SP_LastReportDataSet_Save");
        //    }
        //    catch (Exception ex)
        //    {
        //        mdlResponseObj.ResultTypeCode = -20;
        //        mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
        //        mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
        //    }
        //    return Task.FromResult<mdlResponse<List_SelectModel_LastReportDataSet>>(mdlResponseObj);
        //}

        //public Task<mdlResponse<List_SelectModel_LastReportDataSet>> UpdateLastReportDataSetAsync(Insert_ParametersModel_LastReportDataSet insert_ParametersModel_LastReportDataSet)
        //{
        //    mdlResponse<List_SelectModel_LastReportDataSet> mdlResponseObj = new mdlResponse<List_SelectModel_LastReportDataSet>();
        //    try
        //    {
        //        mdlResponseObj = DapperDALObj.Update<Insert_ParametersModel_LastReportDataSet, List_SelectModel_LastReportDataSet>(insert_ParametersModel_LastReportDataSet, "[sec].SP_LastReportDataSet_Save");
        //    }
        //    catch (Exception ex)
        //    {
        //        mdlResponseObj.ResultTypeCode = -20;
        //        mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
        //        mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
        //    }
        //    return Task.FromResult<mdlResponse<List_SelectModel_LastReportDataSet>>(mdlResponseObj);
        //}


        //public Task<mdlResponse<List_SelectModel_LastReportDataSet>> DeleteLastReportDataSetAsync(mdlEntityMultiRecordID delete_ParametersModel_LastReportDataSet)
        //{
        //    mdlResponse<List_SelectModel_LastReportDataSet> mdlResponseObj = new mdlResponse<List_SelectModel_LastReportDataSet>();
        //    try
        //    {
        //        mdlResponseObj = DapperDALObj.Delete<mdlEntityMultiRecordID, List_SelectModel_LastReportDataSet>(delete_ParametersModel_LastReportDataSet, "[sec].SP_LastReportDataSet_Delete");
        //    }
        //    catch (Exception ex)
        //    {
        //        mdlResponseObj.ResultTypeCode = -20;
        //        mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
        //        mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
        //    }
        //    return Task.FromResult<mdlResponse<List_SelectModel_LastReportDataSet>>(mdlResponseObj);
        //}



        public DataTable ConvertToTable<T>(T obj, string tableName) {
            List<T> model = new List<T>();
            model.Add(obj);
            return ConvertToTable<T>(model, tableName);
        }
        public DataTable ConvertToTable<T>(List<T> selectedList, string tableName)
        {
            //DataTable ProjectSettingObj = new DataTable();
            //using (var reader = ObjectReader.Create(selectedList))
            //{
            //    ProjectSettingObj.Load(reader);
            //}
            //ProjectSettingObj.TableName = tableName;
            //return ProjectSettingObj;
            PropertyDescriptorCollection properties =
       TypeDescriptor.GetProperties(typeof(T));
            DataTable table = new DataTable();
            foreach (PropertyDescriptor prop in properties)
                table.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
            foreach (T item in selectedList)
            {
                DataRow row = table.NewRow();
                foreach (PropertyDescriptor prop in properties)
                    row[prop.Name] = prop.GetValue(item) ?? DBNull.Value;
                table.Rows.Add(row);
            }
            table.TableName = tableName;
            if (selectedList.Count == 0)
                table.Rows.Add(table.NewRow());
            return table;
        }

        //internal dynamic ConvertServiceErrorToResultObj(Exception ex, dynamic mdlResponseObj)
        //{
        //    int code = 0;
        //    var w32ex = ex as Win32Exception;
        //    if (w32ex == null)
        //    {
        //        w32ex = ex.InnerException as Win32Exception;
        //    }
        //    if (w32ex != null)
        //    {
        //        code = w32ex.ErrorCode;

        //        // do stuff
        //    }

        //    var st = new StackTrace(ex, true);
        //    // Get the top stack frame
        //    var frame = st.GetFrame(0);
        //    // Get the line number from the stack frame
        //    var line = frame.GetFileLineNumber();

        //    mdlResponseObj.ResultTypeCode = -20;
        //    mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
        //    mdlResponseObj.ResultMessageList.Add(code);
        //    mdlResponseObj.ResultMessageList.Add(line);
        //    mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
        //    return mdlResponseObj;
        //}

        public DataTable GetCompanySettingTable(DateTime? fromDate = null, DateTime? toDate = null, Guid? currentUserRecordID = null)
        {
            DataTable CompanySettingObj = new DataTable();
            List_ParametersModel_CompanySetting List_ParametersModel_CompanySettingObj = new List_ParametersModel_CompanySetting();
            List_ParametersModel_CompanySettingObj.PageIndex = 0;
            List_ParametersModel_CompanySettingObj.PageSize = 1;
            List_ParametersModel_CompanySettingObj.FromDate = fromDate;
            List_ParametersModel_CompanySettingObj.ToDate = toDate;
            List_ParametersModel_CompanySettingObj.CurrentUserRecordID = currentUserRecordID;
            var dataList = new CompanySettingService(_request).ListCompanySettingAsync(List_ParametersModel_CompanySettingObj).Result.SelectedList;
            using (var reader = ObjectReader.Create(dataList))
            {
                CompanySettingObj.Load(reader);
            }
            CompanySettingObj.TableName = "CompanySetting";
            return CompanySettingObj;
        }

        public dynamic ConvertErrorToTechnicalAndPersian(dynamic response)
        {
            List<string> ResultTechnicalMessageList = new List<string>();
            List<string> ResultMessageList = new List<string>();
            if (response.ResultTypeCode < 0)
            {
                ResultMessageList = response.ResultMessageList;

                int i = 0;
                while (i < ResultMessageList.Count)
                {
                    if (i > 0)
                    {
                        ResultTechnicalMessageList.Add(ResultMessageList[i]);
                        ResultMessageList.RemoveAt(i);
                    }
                    else
                        i++;
                }


                response.ResultMessageList = ResultMessageList;
                response.ResultTechnicalMessageList = ResultTechnicalMessageList;
            }



            switch (response.ResultTypeCode)
            {
                case -1:
                    if (response.ResultTechnicalMessageList.Count > 3)
                    {
                        string ErrorMessage = response.ResultTechnicalMessageList[3];
                        switch (response.ResultTechnicalMessageList[0])
                        {
                            case "  547":
                                string TableEnName = ErrorMessage.Split("table ")[1].Split(".")[1].Split('"')[0];
                                string TableName = "";
                                var SelectedList = new MetaTableService(_request).ListMetaTableAsync(new List_ParametersModel_MetaTable() { MetaTableEnName = TableEnName }).Result.SelectedList;
                                if (SelectedList.Count > 0)
                                {
                                    TableName = SelectedList[0].MetaTableName;
                                    response.ResultMessageList.Add("رکورد انتخابی شما در جدول " + TableName + " استفاده شده است . ");
                                }
                                break;
                            default:
                                break;
                        }
                    }

                    break;
                //547
                default:
                    break;
            }

            return response;
        }
    }
}

