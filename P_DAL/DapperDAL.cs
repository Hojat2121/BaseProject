using Dapper;
using P_Model.SfnSystemModels;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using P_Model;
namespace P_DAL
{
    //سلام
    public class DapperDAL
    {
        private readonly string _defaultConnectionString;

        private readonly RequestContext _request;
        public DapperDAL(RequestContext request)
        {
            _request = request;
            string path = Directory.GetCurrentDirectory();
            string jsonFilePath = Path.Combine(path, "appsettings.json");

            string json = File.ReadAllText(jsonFilePath);
            mdlAppSettingsJson? appSettingsJson = JsonSerializer.Deserialize<mdlAppSettingsJson>(json);
            _defaultConnectionString = appSettingsJson?.ConnectionStrings.DefaultConnectionString
                                       ?? throw new Exception("DefaultConnectionString not found in appsettings.json");
        }

        private void AddOutputParameters(DynamicParameters parameters)
        {

            parameters.Add("@ResultTypeCode", dbType: DbType.Int32, direction: ParameterDirection.Output);
            parameters.Add("@ResultMessageList", dbType: DbType.String, direction: ParameterDirection.Output, size: 2000);
        }

        private void ExtractOutputParameters<T>(DynamicParameters parameters, mdlResponse<T> response)
        {
            response.ResultTypeCode = parameters.Get<int>("@ResultTypeCode");
            string? messages = parameters.Get<string>("@ResultMessageList");
            response.ResultMessageList = !string.IsNullOrWhiteSpace(messages)
                ? messages.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
                : new List<string>();
        }

        public async Task<mdlResponse<OutputModel>> SelectAsync<InputModel, OutputModel>(InputModel model, string procedure)
        {
            var response = new mdlResponse<OutputModel>();

            try
            {
                var parameters = ConvertModelToParameterList(model);
                AddOutputParameters(parameters);
                parameters.Add("@SelectCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

                await using var connection = new SqlConnection(_defaultConnectionString);
                await connection.OpenAsync();

                var result = await connection.QueryAsync<OutputModel>(procedure, parameters, commandType: CommandType.StoredProcedure);
                response.SelectedList = result.ToList();
                ExtractOutputParameters(parameters, response);
                response.SelectCount = parameters.Get<int?>("@SelectCount");

            }
            catch (Exception ex)
            {
                response = ConvertDALErrorToResultObj(ex, response);
            }

            return response;
        }

        public async Task<mdlResponse<OutputModel>> SelectWithJsonAsync<InputModel, OutputModel>(InputModel model, string procedure)
        {
            var response = new mdlResponse<OutputModel>();

            try
            {
                var parameters = ConvertModelToParameterList(model);
                AddOutputParameters(parameters);
                parameters.Add("@SelectCount", dbType: DbType.Int32, direction: ParameterDirection.Output);
                parameters.Add("@Json", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);

                await using var connection = new SqlConnection(_defaultConnectionString);
                await connection.OpenAsync();

                var result = await connection.QueryAsync<OutputModel>(procedure, parameters, commandType: CommandType.StoredProcedure);
                response.SelectedList = result.ToList();

                ExtractOutputParameters(parameters, response);

                response.Json = parameters.Get<string>("@Json");
                response.SelectCount = parameters.Get<int?>("@SelectCount");
            }
            catch (Exception ex)
            {
                response = ConvertDALErrorToResultObj(ex, response);
            }

            return response;
        }

        public async Task<mdlResponse<OutputModel>> InsertAsync<InputModel, OutputModel>(InputModel model, string procedure)
        {
            var response = new mdlResponse<OutputModel>();

            try
            {
                var parameters = ConvertModelToParameterList(model);
                parameters.Add("@NewRowRecordID", dbType: DbType.Guid, direction: ParameterDirection.Output);
                AddOutputParameters(parameters);

                await using var connection = new SqlConnection(_defaultConnectionString);
                await connection.OpenAsync();

                var result = await connection.QueryAsync<OutputModel>(procedure, parameters, commandType: CommandType.StoredProcedure);
                response.SelectedList = result.ToList();

                response.NewRowRecordID = parameters.Get<Guid?>("@NewRowRecordID");
                ExtractOutputParameters(parameters, response);
            }
            catch (Exception ex)
            {
                response = ConvertDALErrorToResultObj(ex, response);
            }

            return response;
        }

        public async Task<mdlResponse<OutputModel>> UpdateAsync<InputModel, OutputModel>(InputModel model, string procedure)
        {
            var response = new mdlResponse<OutputModel>();

            try
            {
                var parameters = ConvertModelToParameterList(model);
                parameters.Add("@NewRowRecordID", dbType: DbType.Guid, direction: ParameterDirection.Output);
                AddOutputParameters(parameters);

                await using var connection = new SqlConnection(_defaultConnectionString);
                await connection.OpenAsync();

                await connection.ExecuteAsync(procedure, parameters, commandType: CommandType.StoredProcedure);

                response.NewRowRecordID = parameters.Get<Guid?>("@NewRowRecordID");
                ExtractOutputParameters(parameters, response);
            }
            catch (Exception ex)
            {
                response = ConvertDALErrorToResultObj(ex, response);
            }

            return response;
        }

        public async Task<mdlResponse<OutputModel>> DeleteAsync<InputModel, OutputModel>(InputModel model, string procedure)
        {
            var response = new mdlResponse<OutputModel>();

            try
            {
                var parameters = ConvertModelToParameterList(model);
                AddOutputParameters(parameters);

                await using var connection = new SqlConnection(_defaultConnectionString);
                await connection.OpenAsync();

                await connection.ExecuteAsync(procedure, parameters, commandType: CommandType.StoredProcedure);

                ExtractOutputParameters(parameters, response);
            }
            catch (Exception ex)
            {
                response = ConvertDALErrorToResultObj(ex, response);
            }

            return response;
        }

        private DynamicParameters ConvertModelToParameterList<InputModel>(InputModel model)
        {
            var parameters = new DynamicParameters();

            foreach (var property in model.GetType().GetProperties())
            {
                if (property.Name == "IsReport" ||
                    (property.CustomAttributes.Any() && property.CustomAttributes.First().AttributeType.Name == "DisableUseInSPParameter"))
                {
                    continue;
                }

                var value = property.GetValue(model);

                var propertyType = property.PropertyType;

                if (propertyType.FullName?.Contains("ProjectModel.") == true)
                {
                    parameters.Add(property.Name, JsonSerializer.Serialize(value), DbType.String, ParameterDirection.Input, 2000);
                }
                else if (propertyType == typeof(List<string>))
                {
                    parameters.Add(property.Name, ConvertStringListToStrValue(value), DbType.String, ParameterDirection.Input, 2000);
                }
                else if (propertyType == typeof(List<int>))
                {
                    parameters.Add(property.Name, ConvertIntListToStrValue(value), DbType.String, ParameterDirection.Input, 2000);
                }
                else if (propertyType == typeof(List<Guid>))
                {
                    parameters.Add(property.Name, ConvertGuidListToStrValue(value), DbType.String, ParameterDirection.Input, 2000);
                }
                else
                {
                    parameters.Add(property.Name, value);
                }
            }

            return parameters;
        }

        private string? ConvertStringListToStrValue(object? value)
        {
            var list = value as IList<string> ?? new List<string>();
            var sanitized = list.Select(s => s.Replace(",", "")).ToList();
            var joined = string.Join(",", sanitized);
            return string.IsNullOrEmpty(joined) ? null : joined;
        }

        private string? ConvertIntListToStrValue(object? value)
        {
            var list = value as IList<int> ?? new List<int>();
            var joined = string.Join(",", list);
            return string.IsNullOrEmpty(joined) ? null : joined;
        }

        private string? ConvertGuidListToStrValue(object? value)
        {
            var list = value as IList<Guid> ?? new List<Guid>();
            var joined = string.Join(",", list).ToUpper();
            return string.IsNullOrEmpty(joined) ? null : joined;
        }

        internal mdlResponse<T> ConvertDALErrorToResultObj<T>(Exception ex, mdlResponse<T> response)
        {
            var w32ex = ex as Win32Exception ?? ex.InnerException as Win32Exception;

            int errorCode = w32ex?.ErrorCode ?? 0;

            var st = new StackTrace(ex, true);
            var frame = st.GetFrame(0);
            int line = frame?.GetFileLineNumber() ?? 0;

            response.ResultTypeCode = -10;
            response.ResultMessageList ??= new List<string>();
            response.ResultMessageList.Add("خطا در انجام عملیات");
            response.ResultMessageList.Add(errorCode.ToString());
            response.ResultMessageList.Add(line.ToString());
            response.ResultMessageList.Add(ex.Message);

            return response;
        }
    }
}
