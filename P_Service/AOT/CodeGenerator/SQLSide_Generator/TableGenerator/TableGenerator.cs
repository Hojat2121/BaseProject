using P_DAL;
using P_Model;
using P_Service.AOT.CodeGenerator.ServerSide_Generator.model;
using P_Service.GeneralService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Wangkanai.Extensions;

namespace P_Service
{
    public class TableGenerator
    {
        private readonly RequestContext _request;
        private readonly DapperDAL DapperDALObj;
        private readonly GeneralTools GeneralToolsObj;

        public TableGenerator(RequestContext request)
        {
            _request = request;

            DapperDALObj = new DapperDAL(_request);
            GeneralToolsObj = new GeneralTools(_request);
        }

        // =============================================================
        // Generate Table
        // =============================================================

        public async Task<mdlResponse<object>> Generat(
            List_SelectModel_Entity entity,
            List<List_SelectModel_EntityField> entityFields)
        {
            var response =
                new mdlResponse<object>();

            try
            {
                // =====================================================
                // Validate Entity
                // =====================================================

                if (entity == null)
                {
                    response.ResultTypeCode = -1;

                    response.ResultMessageList =
                        new List<string>
                        {
                            "Entity مشخص نشده است."
                        };

                    return response;
                }

                if (string.IsNullOrWhiteSpace(
                    entity.EntityEnName))
                {
                    response.ResultTypeCode = -1;

                    response.ResultMessageList =
                        new List<string>
                        {
                            "نام انگلیسی Entity مشخص نشده است."
                        };

                    return response;
                }

                entityFields ??=
                    new List<List_SelectModel_EntityField>();

                // =====================================================
                // Generate SQL
                // =====================================================

                string sql =
                    GenerateSQL_Table(
                        entity,
                        entityFields);

                string schemaName =
                    GetSchemaName(entity);

                // =====================================================
                // Create Schema
                // =====================================================

                string createSchemaSql = $"""
IF NOT EXISTS
(
    SELECT 1
    FROM sys.schemas
    WHERE name = N'{schemaName}'
)
BEGIN
    EXEC(N'CREATE SCHEMA [{schemaName}]');
END;
""";

                var schemaResponse =
                    await DapperDALObj.ExecuteSqlAsync(
                        createSchemaSql);

                if (schemaResponse.ResultTypeCode != 0)
                {
                    response.ResultTypeCode =
                        schemaResponse.ResultTypeCode;

                    response.ResultMessageList =
                        schemaResponse.ResultMessageList;

                    return response;
                }

                // =====================================================
                // Create Table
                // =====================================================

                var tableResponse =
                    await DapperDALObj.ExecuteSqlAsync(
                        sql);

                if (tableResponse.ResultTypeCode != 0)
                {
                    response.ResultTypeCode =
                        tableResponse.ResultTypeCode;

                    response.ResultMessageList =
                        tableResponse.ResultMessageList;

                    return response;
                }

                // =====================================================
                // Success
                // =====================================================

                response.ResultTypeCode = 0;

                response.ResultMessageList =
                    new List<string>
                    {
                        $"جدول [{schemaName}].[{entity.EntityEnName}] با موفقیت ایجاد شد."
                    };

                return response;
            }
            catch (Exception ex)
            {
                response.ResultTypeCode = -1;

                response.ResultMessageList =
                    new List<string>
                    {
                        $"خطا در ایجاد جدول: {ex.Message}"
                    };

                return response;
            }
        }

        // =============================================================
        // Generate Table SQL
        // =============================================================

        private string GenerateSQL_Table(
            List_SelectModel_Entity entity,
            List<List_SelectModel_EntityField> entityFields)
        {
            string schemaName =
                GetSchemaName(entity);

            string tableName =
                entity.EntityEnName;

            // =========================================================
            // Remove Empty / Duplicate Fields
            // =========================================================

            var fields = entityFields
                .Where(x =>
                    !string.IsNullOrWhiteSpace(x.EntityFieldEnName)
                    &&
                    !x.IsRelationship
                    &&
                    (
                        x.EntityFieldEnName.Equals(
                            "ModifyByDate",
                            StringComparison.OrdinalIgnoreCase)
                        ||
                        x.EntityFieldEnName.Equals(
                            "CreateByDate",
                            StringComparison.OrdinalIgnoreCase)
                        ||
                        !x.IsDisabled
                        ||
                        x.RelationshipCodeRecordID.HasValue
                    )
                )
                .GroupBy(
                    x => x.EntityFieldEnName,
                    StringComparer.OrdinalIgnoreCase)
                .Select(x => x.First())
                .ToList();
            // =========================================================
            // RecordID
            // همیشه اولین فیلد جدول
            // =========================================================

            var recordIdField =
                fields.FirstOrDefault(x =>
                    string.Equals(
                        x.EntityFieldEnName,
                        "RecordID",
                        StringComparison.OrdinalIgnoreCase));

            if (recordIdField == null)
            {
                recordIdField =
                    new List_SelectModel_EntityField
                    {
                        EntityFieldEnName = "RecordID",
                        ElementTypeInfoEnName = "Guid",
                        IsNotNull = true
                    };
            }

            // RecordID را از لیست حذف می‌کنیم
            fields =
                fields
                    .Where(x =>
                        !string.Equals(
                            x.EntityFieldEnName,
                            "RecordID",
                            StringComparison.OrdinalIgnoreCase))
                    .ToList();

            // RecordID همیشه اول
            fields.Insert(
                0,
                recordIdField);

            // =========================================================
            // Columns
            // =========================================================

            string columns =
                string.Join(
                    "," + Environment.NewLine,
                    fields.Select(
                        GenerateColumnDefinition));

            // =========================================================
            // Primary Key
            // =========================================================

            string primaryKey =
                $"""
    CONSTRAINT [PK_{tableName}]
        PRIMARY KEY ([RecordID])
""";

            // =========================================================
            // Column Descriptions
            // =========================================================

            string descriptions =
                string.Join(
                    Environment.NewLine +
                    Environment.NewLine,

                    fields
                        .Where(x =>
                            !string.IsNullOrWhiteSpace(
                                GetFieldTitle(x)))
                        .Select(x =>
                            GenerateColumnDescription(
                                schemaName,
                                tableName,
                                x)));

            // =========================================================
            // Final SQL
            // =========================================================

            if (string.IsNullOrWhiteSpace(descriptions))
            {
                return $"""
CREATE TABLE [{schemaName}].[{tableName}]
(
{columns},

{primaryKey}
);
""";
            }

            return $"""
CREATE TABLE [{schemaName}].[{tableName}]
(
{columns},

{primaryKey}
);

{descriptions}
""";
        }

        // =============================================================
        // Generate Column
        // =============================================================

        private string GenerateColumnDefinition(
            List_SelectModel_EntityField field)
        {
            string fieldName =
                field.EntityFieldEnName;

            string sqlType =
                new modelsMethod().GetSqlType(field);

            bool isRecordID =
                string.Equals(
                    fieldName,
                    "RecordID",
                    StringComparison.OrdinalIgnoreCase);

            string nullability =
                isRecordID || field.IsNotNull
                    ? "NOT NULL"
                    : "NULL";

            return
                $"    [{fieldName}] {sqlType} {nullability}";
        }

        // =============================================================
        // Generate Column Description
        // =============================================================

        private string GenerateColumnDescription(
            string schemaName,
            string tableName,
            List_SelectModel_EntityField field)
        {
            string fieldName =
                field.EntityFieldEnName;

            string title =
                GetFieldTitle(field);

            if (string.IsNullOrWhiteSpace(title))
                return string.Empty;

            // =========================================================
            // Escape Single Quote
            // =========================================================

            string escapedTitle =
                title.Replace(
                    "'",
                    "''");

            string escapedSchemaName =
                schemaName.Replace(
                    "'",
                    "''");

            string escapedTableName =
                tableName.Replace(
                    "'",
                    "''");

            string escapedFieldName =
                fieldName.Replace(
                    "'",
                    "''");

            return $"""
EXEC sys.sp_addextendedproperty
    @name = N'MS_Description',
    @value = N'{escapedTitle}',
    @level0type = N'SCHEMA',
    @level0name = N'{escapedSchemaName}',
    @level1type = N'TABLE',
    @level1name = N'{escapedTableName}',
    @level2type = N'COLUMN',
    @level2name = N'{escapedFieldName}';
""";
        }

        // =============================================================
        // Get Schema Name
        // =============================================================

        private string GetSchemaName(
            List_SelectModel_Entity entity)
        {
            var property =
                entity.GetType()
                    .GetProperty("SchemaName");

            if (property != null)
            {
                var value =
                    property.GetValue(entity)?
                        .ToString();

                if (!string.IsNullOrWhiteSpace(value))
                    return value;
            }

            return "dbo";
        }

        // =============================================================
        // Get Field Title
        // =============================================================

        private string GetFieldTitle(
            List_SelectModel_EntityField field)
        {
            var property =
                field.GetType()
                    .GetProperty("EntityFieldName");

            if (property == null)
                return string.Empty;

            return
                property.GetValue(field)?
                    .ToString()
                ?? string.Empty;
        }

        // =============================================================
        // Get SQL Type
        // =============================================================

 
    }
}