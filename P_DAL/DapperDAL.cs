using Dapper;
using Microsoft.Data.SqlClient;
using P_Model;
using P_Model.SfnSystemModels;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Text.Json;
using System.Threading.Tasks;

namespace P_DAL
{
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

            mdlAppSettingsJson? appSettingsJson =
                JsonSerializer.Deserialize<mdlAppSettingsJson>(json);

            _defaultConnectionString =
                appSettingsJson?.ConnectionStrings.DefaultConnectionString
                ?? throw new Exception(
                    "DefaultConnectionString not found in appsettings.json");
        }

        // =========================================================
        // Output Parameters
        // =========================================================

        private void AddOutputParameters(DynamicParameters parameters)
        {
            parameters.Add(
                "@ResultTypeCode",
                dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            parameters.Add(
                "@ResultMessageList",
                dbType: DbType.String,
                direction: ParameterDirection.Output,
                size: 2000);
        }

        private void ExtractOutputParameters<T>(
            DynamicParameters parameters,
            mdlResponse<T> response)
        {
            response.ResultTypeCode =
                parameters.Get<int>("@ResultTypeCode");

            string? messages =
                parameters.Get<string>("@ResultMessageList");

            response.ResultMessageList =
                !string.IsNullOrWhiteSpace(messages)
                    ? messages
                        .Split(
                            ',',
                            StringSplitOptions.RemoveEmptyEntries)
                        .ToList()
                    : new List<string>();
        }

        // =========================================================
        // Select
        // =========================================================

        public async Task<mdlResponse<OutputModel>> SelectAsync<InputModel, OutputModel>(
            InputModel model,
            string procedure)
        {
            var response = new mdlResponse<OutputModel>();

            try
            {
                var parameters =
                    ConvertModelToParameterList(model);

                AddOutputParameters(parameters);

                await using var connection =
                    new SqlConnection(_defaultConnectionString);

                await connection.OpenAsync();

                var result =
                    await connection.QueryAsync<OutputModel>(
                        procedure,
                        parameters,
                        commandType: CommandType.StoredProcedure);

                response.SelectedList =
                    result.ToList();

                // TotalCount از خود Result گرفته می‌شود.
                SetSelectCountFromResult(
                    response.SelectedList,
                    response);

                ExtractOutputParameters(
                    parameters,
                    response);
            }
            catch (Exception ex)
            {
                response =
                    ConvertDALErrorToResultObj(
                        ex,
                        response);
            }

            return response;
        }

        // =========================================================
        // Select With Json
        // =========================================================

        public async Task<mdlResponse<OutputModel>> SelectWithJsonAsync<InputModel, OutputModel>(
            InputModel model,
            string procedure)
        {
            var response = new mdlResponse<OutputModel>();

            try
            {
                var parameters =
                    ConvertModelToParameterList(model);

                AddOutputParameters(parameters);

                parameters.Add(
                    "@Json",
                    dbType: DbType.String,
                    direction: ParameterDirection.Output,
                    size: 4000);

                await using var connection =
                    new SqlConnection(_defaultConnectionString);

                await connection.OpenAsync();

                var result =
                    await connection.QueryAsync<OutputModel>(
                        procedure,
                        parameters,
                        commandType: CommandType.StoredProcedure);

                response.SelectedList =
                    result.ToList();

                // TotalCount از خود Result گرفته می‌شود.
                SetSelectCountFromResult(
                    response.SelectedList,
                    response);

                ExtractOutputParameters(
                    parameters,
                    response);

                response.Json =
                    parameters.Get<string>("@Json");
            }
            catch (Exception ex)
            {
                response =
                    ConvertDALErrorToResultObj(
                        ex,
                        response);
            }

            return response;
        }

        // =========================================================
        // Set Select Count From Result
        // =========================================================

        private void SetSelectCountFromResult<OutputModel>(
            List<OutputModel> selectedList,
            mdlResponse<OutputModel> response)
        {
            response.SelectCount = null;

            if (selectedList == null ||
                selectedList.Count == 0)
            {
                return;
            }

            var totalCountProperty =
                typeof(OutputModel).GetProperty(
                    "TotalCount");

            if (totalCountProperty == null)
            {
                return;
            }

            var totalCountValue =
                totalCountProperty.GetValue(
                    selectedList[0]);

            if (totalCountValue == null)
            {
                return;
            }

            if (totalCountValue is int intValue)
            {
                response.SelectCount = intValue;
                return;
            }

            if (int.TryParse(
                    totalCountValue.ToString(),
                    out int parsedValue))
            {
                response.SelectCount = parsedValue;
            }
        }

        // =========================================================
        // Insert
        // =========================================================

        public async Task<mdlResponse<OutputModel>> InsertAsync<InputModel, OutputModel>(
            InputModel model,
            string procedure)
        {
            var response =
                new mdlResponse<OutputModel>();

            try
            {
                var parameters =
                    ConvertModelToParameterList(model);

                parameters.Add(
                    "@NewRowRecordID",
                    dbType: DbType.Guid,
                    direction: ParameterDirection.Output);

                AddOutputParameters(parameters);

                await using var connection =
                    new SqlConnection(_defaultConnectionString);

                await connection.OpenAsync();

                var result =
                    await connection.QueryAsync<OutputModel>(
                        procedure,
                        parameters,
                        commandType: CommandType.StoredProcedure);

                response.SelectedList =
                    result.ToList();

                response.NewRowRecordID =
                    parameters.Get<Guid?>(
                        "@NewRowRecordID");

                ExtractOutputParameters(
                    parameters,
                    response);
            }
            catch (Exception ex)
            {
                response =
                    ConvertDALErrorToResultObj(
                        ex,
                        response);
            }

            return response;
        }

        // =========================================================
        // Update
        // =========================================================

        public async Task<mdlResponse<OutputModel>> UpdateAsync<InputModel, OutputModel>(
            InputModel model,
            string procedure)
        {
            var response =
                new mdlResponse<OutputModel>();

            try
            {
                var parameters =
                    ConvertModelToParameterList(model);

                parameters.Add(
                    "@NewRowRecordID",
                    dbType: DbType.Guid,
                    direction: ParameterDirection.Output);

                AddOutputParameters(parameters);

                await using var connection =
                    new SqlConnection(_defaultConnectionString);

                await connection.OpenAsync();

                await connection.ExecuteAsync(
                    procedure,
                    parameters,
                    commandType: CommandType.StoredProcedure);

                response.NewRowRecordID =
                    parameters.Get<Guid?>(
                        "@NewRowRecordID");

                ExtractOutputParameters(
                    parameters,
                    response);
            }
            catch (Exception ex)
            {
                response =
                    ConvertDALErrorToResultObj(
                        ex,
                        response);
            }

            return response;
        }

        // =========================================================
        // Delete
        // =========================================================

        public async Task<mdlResponse<OutputModel>> DeleteAsync<InputModel, OutputModel>(
            InputModel model,
            string procedure)
        {
            var response =
                new mdlResponse<OutputModel>();

            try
            {
                var parameters =
                    ConvertModelToParameterList(model);

                AddOutputParameters(parameters);

                await using var connection =
                    new SqlConnection(_defaultConnectionString);

                await connection.OpenAsync();

                await connection.ExecuteAsync(
                    procedure,
                    parameters,
                    commandType: CommandType.StoredProcedure);

                ExtractOutputParameters(
                    parameters,
                    response);
            }
            catch (Exception ex)
            {
                response =
                    ConvertDALErrorToResultObj(
                        ex,
                        response);
            }

            return response;
        }

        // =========================================================
        // Convert Model To Parameters
        // =========================================================

        private DynamicParameters ConvertModelToParameterList<InputModel>(
            InputModel model)
        {
            var parameters =
                new DynamicParameters();

            foreach (var property in
                     model!.GetType().GetProperties())
            {
                if (property.Name == "IsReport" ||
                    (
                        property.CustomAttributes.Any() &&
                        property.CustomAttributes
                            .First()
                            .AttributeType
                            .Name == "DisableUseInSPParameter"
                    ))
                {
                    continue;
                }

                var value =
                    property.GetValue(model);

                var propertyType =
                    property.PropertyType;

                // =================================================
                // ProjectModel Object
                // =================================================

                if (propertyType.FullName?
                        .Contains("ProjectModel.") == true)
                {
                    parameters.Add(
                        property.Name,
                        JsonSerializer.Serialize(value),
                        DbType.String,
                        ParameterDirection.Input,
                        2000);
                }

                // =================================================
                // List<string>
                // =================================================

                else if (propertyType ==
                         typeof(List<string>))
                {
                    parameters.Add(
                        property.Name,
                        ConvertStringListToStrValue(value),
                        DbType.String,
                        ParameterDirection.Input,
                        2000);
                }

                // =================================================
                // List<int>
                // =================================================

                else if (propertyType ==
                         typeof(List<int>))
                {
                    parameters.Add(
                        property.Name,
                        ConvertIntListToStrValue(value),
                        DbType.String,
                        ParameterDirection.Input,
                        2000);
                }

                // =================================================
                // List<Guid>
                // =================================================

                else if (propertyType ==
                         typeof(List<Guid>))
                {
                    parameters.Add(
                        property.Name,
                        ConvertGuidListToStrValue(value),
                        DbType.String,
                        ParameterDirection.Input,
                        2000);
                }

                // =================================================
                // Normal Property
                // =================================================

                else
                {
                    parameters.Add(
                        property.Name,
                        value);
                }
            }

            return parameters;
        }

        // =========================================================
        // Convert String List
        // =========================================================

        private string? ConvertStringListToStrValue(
            object? value)
        {
            var list =
                value as IList<string>
                ?? new List<string>();

            var sanitized =
                list
                    .Select(s =>
                        s.Replace(",", ""))
                    .ToList();

            var joined =
                string.Join(",", sanitized);

            return string.IsNullOrEmpty(joined)
                ? null
                : joined;
        }

        // =========================================================
        // Convert Int List
        // =========================================================

        private string? ConvertIntListToStrValue(
            object? value)
        {
            var list =
                value as IList<int>
                ?? new List<int>();

            var joined =
                string.Join(",", list);

            return string.IsNullOrEmpty(joined)
                ? null
                : joined;
        }

        // =========================================================
        // Convert Guid List
        // =========================================================

        private string? ConvertGuidListToStrValue(
            object? value)
        {
            var list =
                value as IList<Guid>
                ?? new List<Guid>();

            var joined =
                string.Join(",", list)
                    .ToUpper();

            return string.IsNullOrEmpty(joined)
                ? null
                : joined;
        }

        // =========================================================
        // Execute SQL
        // =========================================================

        public async Task<mdlResponse<object>> ExecuteSqlAsync(
            string sql,
            int commandTimeout = 120)
        {







            string userSqlConnectionString = await getUserConnectionString(); 
            var response =
                new mdlResponse<object>();

            try
            {
                if (string.IsNullOrWhiteSpace(sql))
                {
                    response.ResultTypeCode = -1;

                    response.ResultMessageList =
                        new List<string>
                        {
                            "SQL command خالی است."
                        };

                    return response;
                }

                await using var connection =
                    new SqlConnection(
                        userSqlConnectionString);

                await connection.OpenAsync();

                await connection.ExecuteAsync(
                    sql,
                    commandType: CommandType.Text,
                    commandTimeout: commandTimeout);

                response.ResultTypeCode = 0;

                response.ResultMessageList =
                    new List<string>
                    {
                        "SQL command با موفقیت اجرا شد."
                    };
            }
            catch (Exception ex)
            {
                response =
                    ConvertDALErrorToResultObj(
                        ex,
                        response);
            }

            return response;
        }

        private async Task<string> getUserConnectionString()
        {


                           return   (await     SelectAsync<
                            List_ParametersModel_Setting,
                            List_SelectModel_Setting>(
                                new List_ParametersModel_Setting() {IsAdmin=true },
                                "[sec].SP_Setting_List"))
                        .SelectedList[0].ConnectionString;



        }




        // =========================================================
        // Update Stored Procedure Definition
        // =========================================================

        public async Task<bool> UpdateStoredProcedureAsync(
            string schemaName,
            string procedureName,
            Func<string, string?> updateDefinition,
            int commandTimeout = 120)
        {
            string userSqlConnectionString = await getUserConnectionString();


            if (string.IsNullOrWhiteSpace(schemaName))
                throw new ArgumentException(nameof(schemaName));

            if (string.IsNullOrWhiteSpace(procedureName))
                throw new ArgumentException(nameof(procedureName));

            if (updateDefinition == null)
                throw new ArgumentNullException(nameof(updateDefinition));

            await using var connection =
                new SqlConnection(userSqlConnectionString);

            await connection.OpenAsync();

            await using var transaction =
                await connection.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                // دریافت متن Stored Procedure
                const string query = """
            SELECT OBJECT_DEFINITION(
                OBJECT_ID(
                    QUOTENAME(@SchemaName)
                    + N'.'
                    + QUOTENAME(@ProcedureName),
                    N'P'
                )
            );
            """;

                string? procedureContent =
                    await connection.QuerySingleOrDefaultAsync<string?>(
                        new CommandDefinition(
                            query,
                            new
                            {
                                SchemaName = schemaName,
                                ProcedureName = procedureName
                            },
                            transaction: transaction,
                            commandTimeout: commandTimeout
                        ));

                if (string.IsNullOrWhiteSpace(procedureContent))
                {
                    throw new Exception(
                        $"Stored Procedure [{schemaName}].[{procedureName}] پیدا نشد یا قابل خواندن نیست.");
                }

                // اعمال تغییرات روی متن SP
                string? updatedContent =
                    updateDefinition(procedureContent);

                // اگر تغییری وجود نداشت
                if (string.IsNullOrWhiteSpace(updatedContent))
                {
                    await transaction.RollbackAsync();
                    return false;
                }

                // اجرای نسخه جدید Stored Procedure
                await connection.ExecuteAsync(
                    new CommandDefinition(
                        updatedContent,
                        transaction: transaction,
                        commandTimeout: commandTimeout
                    ));

                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                try
                {
                    await transaction.RollbackAsync();
                }
                catch
                {
                    // جلوگیری از پوشاندن خطای اصلی
                }

                throw;
            }
        }

        // =========================================================
        // Convert DAL Error
        // =========================================================

        internal mdlResponse<T> ConvertDALErrorToResultObj<T>(
            Exception ex,
            mdlResponse<T> response)
        {
            var w32ex =
                ex as Win32Exception
                ?? ex.InnerException as Win32Exception;

            int errorCode =
                w32ex?.ErrorCode ?? 0;

            var st =
                new StackTrace(ex, true);

            var frame =
                st.GetFrame(0);

            int line =
                frame?.GetFileLineNumber() ?? 0;

            response.ResultTypeCode = -10;

            response.ResultMessageList ??=
                new List<string>();

            response.ResultMessageList.Add(
                "خطا در انجام عملیات");

            response.ResultMessageList.Add(
                errorCode.ToString());

            response.ResultMessageList.Add(
                line.ToString());

            response.ResultMessageList.Add(
                ex.Message);

            return response;
        }
    }
}