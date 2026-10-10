using P_DAL;
using P_Model;
using P_Service.AOT.CodeGenerator.ServerSide_Generator.model;
using P_Service.GeneralService;
using P_Service.Report.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P_Service
{
    public class StoredProcedureSaveGenerator
    {
        private readonly RequestContext _request;

        private readonly DapperDAL DapperDALObj;
        private readonly GeneralTools GeneralToolsObj;

        public StoredProcedureSaveGenerator(
            RequestContext request)
        {
            _request = request;

            DapperDALObj = new DapperDAL(_request);
            GeneralToolsObj = new GeneralTools(_request);
        }


        public async Task<mdlResponse<List_SelectModel_Entity>> Generat(
       List_SelectModel_Entity entity,
       List<List_SelectModel_EntityField> entityFields)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            entityFields ??=
                new List<List_SelectModel_EntityField>();


            // =====================================================
            // Generate SQL
            // =====================================================

            string sql =
                 GenerateSaveSQL_SP(
                    entity,
                    entityFields);


            // =====================================================
            // Create Schema
            // =====================================================

            string schemaName =
                string.IsNullOrWhiteSpace(entity.SchemaName)
                    ? "dbo"
                    : entity.SchemaName;

            if (!string.Equals(
                schemaName,
                "dbo",
                StringComparison.OrdinalIgnoreCase))
            {
                string safeSchemaName =
                    schemaName.Replace("]", "]]");

                string createSchemaSql = $"""
                    IF NOT EXISTS
                    (
                        SELECT 1
                        FROM sys.schemas
                        WHERE name = N'{safeSchemaName.Replace("'", "''")}'
                    )
                    BEGIN
                        EXEC(N'CREATE SCHEMA [{safeSchemaName}]');
                    END;
                    """;

                var schemaResponse =
                    await DapperDALObj.ExecuteSqlAsync(
                        createSchemaSql);

                if (schemaResponse.ResultTypeCode != 0)
                {
                    return new mdlResponse<List_SelectModel_Entity>()
                    {
                        ResultTypeCode =
                            schemaResponse.ResultTypeCode,

                        ResultMessageList =
                            schemaResponse.ResultMessageList
                    };
                }
            }


            // =====================================================
            // Execute CREATE OR ALTER PROCEDURE
            // =====================================================

            var sqlResponse =
                await DapperDALObj.ExecuteSqlAsync(sql);


            if (sqlResponse.ResultTypeCode != 0)
            {
                return new mdlResponse<List_SelectModel_Entity>()
                {
                    ResultTypeCode =
                        sqlResponse.ResultTypeCode,

                    ResultMessageList =
                        sqlResponse.ResultMessageList
                };
            }


            // =====================================================
            // Response
            // =====================================================

            return new mdlResponse<List_SelectModel_Entity>()
            {
                ResultTypeCode = 0,

                ResultMessageList =
                    new List<string>()
                    {
                        $"Stored Procedure [{schemaName}].[SP_{entity.EntityEnNameUpper}_List] با موفقیت ایجاد/به‌روزرسانی شد."
                    },

                SelectedList =
                    new List<List_SelectModel_Entity>()
                    {
                        entity
                    }
            };
        }



        #region Save Generator

        public string GenerateSaveSQL_SP(
            List_SelectModel_Entity entity,
            List<List_SelectModel_EntityField> entityFields)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            if (entityFields == null)
                throw new ArgumentNullException(nameof(entityFields));

            string databaseName = "AOT2025";

            string schemaName = GetSchemaName(entity);

            string entityName = entity.EntityEnName;

            string procedureName =
                $"SP_{entityName}_Save";

            string parameters =
                GenerateSaveParameters(entityFields);

            string insertFields =
                GenerateSaveInsertFields(
                    entity,
                    entityFields);

            string insertValues =
                GenerateSaveInsertValues(
                    entity,
                    entityFields);

            string updateFields =
                GenerateSaveUpdateFields(
                    entity,
                    entityFields);

 

            string accessCheck =
                GenerateSaveAccessCheck(
                    entity,
                    entityFields);

            return $"""

CREATE OR ALTER PROCEDURE [{schemaName}].[{procedureName}]
{parameters}
AS
BEGIN TRY

    BEGIN TRANSACTION

    SET @ResultTypeCode = 0

    SET @ResultMessageList =
        N'عملیات با موفقیت انجام گردید.'

    IF @RecordID IS NULL
    BEGIN

        SET @NewRowRecordID = NEWID()


        INSERT INTO [{schemaName}].[{entityName}]
        (
{insertFields}
        )
        VALUES
        (
{insertValues}
        )

    END
    ELSE
    BEGIN

{accessCheck}

        IF (@ErrorAccessRecordIDsCount > 0)
        BEGIN

            SET @ResultTypeCode = 1

            SET @ResultMessageList =
                N'عملیات با خطا مواجه شده است
                , شما جهت ویرایش این رکورد دسترسی ندارید.'

        END
        ELSE
        BEGIN

            UPDATE [{schemaName}].[{entityName}]
            SET
{updateFields}
            WHERE [{schemaName}].[{entityName}].[RecordID] = @RecordID

            SET @NewRowRecordID = @RecordID

        END

    END

    COMMIT

END TRY
BEGIN CATCH

    SET @ResultTypeCode = -1

    SET @ResultMessageList =
        N'خطا در انجام عملیات , '
        + CAST(ERROR_NUMBER() AS NVARCHAR)
        + N','
        + CAST(ERROR_LINE() AS NVARCHAR)
        + N','
        + ERROR_MESSAGE()

    IF @@TRANCOUNT > 0
        ROLLBACK TRAN

END CATCH

""";
        }

        #endregion

        #region Parameters

        private string GenerateSaveParameters(
            List<List_SelectModel_EntityField> fields)
        {
            var parameters = new List<string>();

            parameters.Add("    @ActionMethodNames NVARCHAR(MAX)");
            parameters.Add("    ,@RecordID UNIQUEIDENTIFIER = NULL");
            parameters.Add("    ,@CurrentUserRecordID UNIQUEIDENTIFIER = NULL");
            parameters.Add("    ,@IsAdmin BIT");
            parameters.Add("    ,@IsActive BIT");
            parameters.Add("    ,@NumberCode INT");
            parameters.Add("    ,@ShowIndex INT");
            parameters.Add("    ,@Description NVARCHAR(MAX)");

            foreach (var field in fields)
            {
                //if (IsRelationship(field))
                //    continue;

                //if (IsSaveSystemField(
                //    field.EntityFieldEnName))
                //    continue;

                //if (string.IsNullOrWhiteSpace(
                //    field.EntityFieldEnName))
                //    continue;

                //string sqlType =
                //   new modelsMethod().GetSqlType(field);

                //parameters.Add(
                //    $"    ,@{field.EntityFieldEnName} {sqlType}");
                if (!new modelsMethod().IsOkForInsertParameter(field))
                    continue;

                string sqlType =
                   new modelsMethod().GetSqlType(field);

                parameters.Add(
                    $"    ,@{field.EntityFieldEnName} {sqlType}");
            }

            parameters.Add(
                "    ,@NewRowRecordID UNIQUEIDENTIFIER OUTPUT");

            parameters.Add(
                "    ,@ResultTypeCode INT OUTPUT");

            parameters.Add(
                "    ,@ResultMessageList NVARCHAR(MAX) OUTPUT");



            return string.Join(
                Environment.NewLine,
                parameters);
        }

        #endregion

        #region Insert

        private string GenerateSaveInsertFields(
            List_SelectModel_Entity entity,
            List<List_SelectModel_EntityField> fields)
        {
            var result = new List<string>();

            result.Add(
                "            [RecordID]");

            foreach (var field in fields)
            {
                if (IsRelationship(field))
                    continue;

                if (IsSaveSystemField(field.EntityFieldEnName))
                    continue;

                if (field.ElementTypeInfoEnName == "InnerList")
                    continue;

                if (string.IsNullOrWhiteSpace(
                    field.EntityFieldEnName))
                    continue;

                result.Add(
                    $"            [{field.EntityFieldEnName}]");
            }

            if (HasField(
                fields,
                "CreateByRecordID"))
            {
                result.Add(
                    "            [CreateByRecordID]");
            }

            if (HasField(
                fields,
                "CreateByDate"))
            {
                result.Add(
                    "            [CreateByDate]");
            }

            return string.Join(
                "," + Environment.NewLine,
                result);
        }

        private string GenerateSaveInsertValues(
            List_SelectModel_Entity entity,
            List<List_SelectModel_EntityField> fields)
        {
            var result = new List<string>();

            result.Add(
                "            @NewRowRecordID");

            foreach (var field in fields)
            {
                if (IsRelationship(field))
                    continue;

                if (IsSaveSystemField(
                    field.EntityFieldEnName))
                    continue;

                if (string.IsNullOrWhiteSpace(
                    field.EntityFieldEnName))
                    continue;


                if (field.ElementTypeInfoEnName == "InnerList")
                    continue;

                result.Add(
                    $"            @{field.EntityFieldEnName}");
            }

            if (HasField(
                fields,
                "CreateByRecordID"))
            {
                result.Add(
                    "            @CurrentUserRecordID");
            }

            if (HasField(
                fields,
                "CreateByDate"))
            {
                result.Add(
                    "            GETDATE()");
            }

            return string.Join(
                "," + Environment.NewLine,
                result);
        }

        #endregion

        #region Update

        private string GenerateSaveUpdateFields(
            List_SelectModel_Entity entity,
            List<List_SelectModel_EntityField> fields)
        {
            var result = new List<string>();

            foreach (var field in fields)
            {
                if (IsRelationship(field))
                    continue;

                if (IsSaveSystemField(
                    field.EntityFieldEnName))
                    continue;

                if (string.IsNullOrWhiteSpace(
                    field.EntityFieldEnName))
                    continue;


                if (field.ElementTypeInfoEnName == "InnerList")
                    continue;

                result.Add(
                    $"                [{field.EntityFieldEnName}] = @{field.EntityFieldEnName}");
            }

            if (HasField(
                fields,
                "ModifyByRecordID"))
            {
                result.Add(
                    "                [ModifyByRecordID] = @CurrentUserRecordID");
            }

            if (HasField(
                fields,
                "ModifyByDate"))
            {
                result.Add(
                    "                [ModifyByDate] = GETDATE()");
            }

            return string.Join(
                "," + Environment.NewLine,
                result);
        }

        #endregion



        #region Access

        private string GenerateSaveAccessCheck(
            List_SelectModel_Entity entity,
            List<List_SelectModel_EntityField> fields)
        {
            /*
             * فعلاً ساختار Access را مشابه SP فعلی نگه می‌داریم.
             *
             * بعداً می‌توان این قسمت را به
             * GenerateDynamicAccessRecordIds
             * و منطق Authorization فعلی متصل کرد.
             */

            return """
        DECLARE @AccessRecordIDsQuery VARCHAR(MAX) = ''

        DECLARE @ErrorAccessRecordIDsCount INT = 0
""";
        }

        #endregion

        #region Field Helpers

        private bool IsSaveSystemField(
            string fieldName)
        {
            if (string.IsNullOrWhiteSpace(fieldName))
                return true;

            return
                string.Equals(
                    fieldName,
                    "RecordID",
                    StringComparison.OrdinalIgnoreCase)
                ||
                string.Equals(
                    fieldName,
                    "CreateByRecordID",
                    StringComparison.OrdinalIgnoreCase)
                ||
                string.Equals(
                    fieldName,
                    "CreateByDate",
                    StringComparison.OrdinalIgnoreCase)
                ||
                string.Equals(
                    fieldName,
                    "ModifyByRecordID",
                    StringComparison.OrdinalIgnoreCase)
                ||
                string.Equals(
                    fieldName,
                    "ModifyByDate",
                    StringComparison.OrdinalIgnoreCase);
        }

        private bool HasField(
            List<List_SelectModel_EntityField> fields,
            string fieldName)
        {
            return fields.Any(
                x =>
                    !string.IsNullOrWhiteSpace(
                        x.EntityFieldEnName)
                    &&
                    string.Equals(
                        x.EntityFieldEnName,
                        fieldName,
                        StringComparison.OrdinalIgnoreCase));
        }

        private bool IsRelationship(
            List_SelectModel_EntityField field)
        {
            if (field == null)
                return false;

            return
                field.IsRelationship
                ||
                string.Equals(
                    field.ElementTypeInfoEnName,
                    "RelationshipField",
                    StringComparison.OrdinalIgnoreCase)
                ||
                field.RelationshipNameRecordID.HasValue
             ;
        }

        #endregion



        #region Schema

        private string GetSchemaName(
            List_SelectModel_Entity entity)
        {
            if (entity == null)
                return "dbo";

            /*
             * اگر Entity مدل شما SchemaName دارد،
             * این قسمت را به property واقعی مدل وصل کن.
             */

            if (!string.IsNullOrWhiteSpace(
                    entity.SchemaName))
            {
                return entity.SchemaName;
            }

            return "dbo";
        }

        #endregion

        #region Existing List Helpers

   

   





        #endregion
    }
}