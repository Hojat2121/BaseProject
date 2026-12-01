using P_DAL;
using P_Model;
using P_Service.GeneralService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P_Service.AOT.CodeGenerator.SQLSide_Generator.StoredProcedureGenerator
{
    public class StoredProcedureAppendGenerator
    {
        private readonly RequestContext _request;

        private readonly DapperDAL DapperDALObj;
        private readonly GeneralTools GeneralToolsObj;

        public StoredProcedureAppendGenerator(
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

            string sqlAppend1 =
                 GenerateAppend1SQL_SP(
                    entity,
                    entityFields);

            string sqlAppend2 =
     GenerateAppend2SQL_SP(
        entity,
        entityFields);

            string Delete_ByDisAppend =
 GenerateDelete_ByDisAppendSQL_SP(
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
                await DapperDALObj.ExecuteSqlAsync(sqlAppend1);

            var sqlResponse2 =
                 await DapperDALObj.ExecuteSqlAsync(sqlAppend2);

            var sqlResponse3 =
                  await DapperDALObj.ExecuteSqlAsync(Delete_ByDisAppend);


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
                        $"Stored Procedure [{schemaName}].[SP_{entity.EntityEnNameUpper}_Append] با موفقیت ایجاد/به‌روزرسانی شد."
                    },

                SelectedList =
                    new List<List_SelectModel_Entity>()
                    {
                        entity
                    }
            };
        }

        private string GenerateAppend1SQL_SP(
       List_SelectModel_Entity entity,
       List<List_SelectModel_EntityField> entityFields)
        {
            string schemaName = string.IsNullOrWhiteSpace(entity.SchemaName)
                ? "dbo"
                : entity.SchemaName;

            string entityName = entity.EntityEnNameUpper;

            string sql = $"""
        CREATE OR ALTER PROCEDURE [{schemaName}].[SP_{entityName}_Save_ByAppend{entity.LinkEntity1EnNameUpper}]
        (
            @RecordID UNIQUEIDENTIFIER,
            @CurrentUserRecordID UNIQUEIDENTIFIER,
            @SelectedRecordIDs NVARCHAR(MAX),
            @ActionMethodNames NVARCHAR(MAX) = NULL,
            @IsAdmin BIT = 0,
            @NewRowRecordID UNIQUEIDENTIFIER OUTPUT,
            @ResultTypeCode INT OUTPUT,
            @ResultMessageList NVARCHAR(2000) OUTPUT
        )
        AS
        BEGIN
            SET NOCOUNT ON;
            SET XACT_ABORT ON;

            BEGIN TRY

                SET @NewRowRecordID = NULL;
                SET @ResultTypeCode = 0;
                SET @ResultMessageList = NULL;

                IF @RecordID IS NULL
                BEGIN
                    SET @ResultTypeCode = 0;
                    SET @ResultMessageList = N'رکورد اصلی مشخص نشده است.';
                    RETURN;
                END;

                IF NULLIF(LTRIM(RTRIM(@SelectedRecordIDs)), '') IS NULL
                BEGIN
                    SET @ResultTypeCode = 0;
                    SET @ResultMessageList = N'کاربری برای انتصاب انتخاب نشده است.';
                    RETURN;
                END;

                BEGIN TRANSACTION;

                DECLARE @{entity.LinkEntity1EnNameUpper} TABLE
                (
                    {entity.LinkEntity1EnNameUpper}RecordID UNIQUEIDENTIFIER PRIMARY KEY
                );

                INSERT INTO @{entity.LinkEntity1EnNameUpper} ({entity.LinkEntity1EnNameUpper}RecordID)
                SELECT DISTINCT
                    TRY_CONVERT(UNIQUEIDENTIFIER, LTRIM(RTRIM(value)))
                FROM STRING_SPLIT(@SelectedRecordIDs, ',')
                WHERE TRY_CONVERT(UNIQUEIDENTIFIER, LTRIM(RTRIM(value))) IS NOT NULL;

                IF NOT EXISTS (SELECT 1 FROM @{entity.LinkEntity1EnNameUpper})
                BEGIN
                    ROLLBACK TRANSACTION;
                    SET @ResultTypeCode = 0;
                    SET @ResultMessageList = N'شناسه کاربران معتبر نیست.';
                    RETURN;
                END;

                INSERT INTO [{schemaName}].[{entityName}]
                (
                    RecordID,
                    {entity.LinkEntity2EnNameUpper}RecordID,
                    {entity.LinkEntity1EnNameUpper}RecordID,
                    CreateByDate,
                    CreateByRecordID,
                    ShowIndex,
                    IsActive
                )
                SELECT
                    NEWID(),
                    @RecordID,
                    U.{entity.LinkEntity1EnNameUpper}RecordID,
                    GETDATE(),
                    @CurrentUserRecordID,
                    0,
                    1
                FROM @{entity.LinkEntity1EnNameUpper} U
                WHERE NOT EXISTS
                (
                    SELECT 1
                    FROM [{schemaName}].[{entityName}] T
                    WHERE T.{entity.LinkEntity2EnNameUpper}RecordID = @RecordID
                      AND T.{entity.LinkEntity1EnNameUpper}RecordID = U.{entity.LinkEntity1EnNameUpper}RecordID
                      AND T.IsActive = 1
                );

                SET @NewRowRecordID = NEWID();
                SET @ResultTypeCode = 1;
                SET @ResultMessageList = N'انتصاب کاربران با موفقیت انجام شد.';

                COMMIT TRANSACTION;

            END TRY
            BEGIN CATCH

                IF @@TRANCOUNT > 0
                    ROLLBACK TRANSACTION;

                SET @ResultTypeCode = 0;
                SET @ResultMessageList = ERROR_MESSAGE();
                SET @NewRowRecordID = NULL;

            END CATCH
        END;
        """;

            return sql;
        }


        private string GenerateAppend2SQL_SP(
List_SelectModel_Entity entity,
List<List_SelectModel_EntityField> entityFields)
        {
            string schemaName = string.IsNullOrWhiteSpace(entity.SchemaName)
                ? "dbo"
                : entity.SchemaName;

            string entityName = entity.EntityEnNameUpper;

            string sql = $"""
        CREATE OR ALTER PROCEDURE [{schemaName}].[SP_{entityName}_Save_ByAppend{entity.LinkEntity2EnNameUpper}]
        (
            @RecordID UNIQUEIDENTIFIER,
            @CurrentUserRecordID UNIQUEIDENTIFIER,
            @SelectedRecordIDs NVARCHAR(MAX),
            @ActionMethodNames NVARCHAR(MAX) = NULL,
            @IsAdmin BIT = 0,
            @NewRowRecordID UNIQUEIDENTIFIER OUTPUT,
            @ResultTypeCode INT OUTPUT,
            @ResultMessageList NVARCHAR(2000) OUTPUT
        )
        AS
        BEGIN
            SET NOCOUNT ON;
            SET XACT_ABORT ON;

            BEGIN TRY

                SET @NewRowRecordID = NULL;
                SET @ResultTypeCode = 0;
                SET @ResultMessageList = NULL;

                IF @RecordID IS NULL
                BEGIN
                    SET @ResultTypeCode = 0;
                    SET @ResultMessageList = N'رکورد اصلی مشخص نشده است.';
                    RETURN;
                END;

                IF NULLIF(LTRIM(RTRIM(@SelectedRecordIDs)), '') IS NULL
                BEGIN
                    SET @ResultTypeCode = 0;
                    SET @ResultMessageList = N'کاربری برای انتصاب انتخاب نشده است.';
                    RETURN;
                END;

                BEGIN TRANSACTION;

                DECLARE @{entity.LinkEntity2EnNameUpper} TABLE
                (
                    {entity.LinkEntity2EnNameUpper}RecordID UNIQUEIDENTIFIER PRIMARY KEY
                );

                INSERT INTO @{entity.LinkEntity2EnNameUpper} ({entity.LinkEntity2EnNameUpper}RecordID)
                SELECT DISTINCT
                    TRY_CONVERT(UNIQUEIDENTIFIER, LTRIM(RTRIM(value)))
                FROM STRING_SPLIT(@SelectedRecordIDs, ',')
                WHERE TRY_CONVERT(UNIQUEIDENTIFIER, LTRIM(RTRIM(value))) IS NOT NULL;

                IF NOT EXISTS (SELECT 1 FROM @{entity.LinkEntity2EnNameUpper})
                BEGIN
                    ROLLBACK TRANSACTION;
                    SET @ResultTypeCode = 0;
                    SET @ResultMessageList = N'شناسه کاربران معتبر نیست.';
                    RETURN;
                END;

                INSERT INTO [{schemaName}].[{entityName}]
                (
                    RecordID,
                    {entity.LinkEntity1EnNameUpper}RecordID,
                    {entity.LinkEntity2EnNameUpper}RecordID,
                    CreateByDate,
                    CreateByRecordID,
                    ShowIndex,
                    IsActive
                )
                SELECT
                    NEWID(),
                    @RecordID,
                    U.{entity.LinkEntity2EnNameUpper}RecordID,
                    GETDATE(),
                    @CurrentUserRecordID,
                    0,
                    1
                FROM @{entity.LinkEntity2EnNameUpper} U
                WHERE NOT EXISTS
                (
                    SELECT 1
                    FROM [{schemaName}].[{entityName}] T
                    WHERE T.{entity.LinkEntity1EnNameUpper}RecordID = @RecordID
                      AND T.{entity.LinkEntity2EnNameUpper}RecordID = U.{entity.LinkEntity2EnNameUpper}RecordID
                      AND T.IsActive = 1
                );

                SET @NewRowRecordID = NEWID();
                SET @ResultTypeCode = 1;
                SET @ResultMessageList = N'انتصاب کاربران با موفقیت انجام شد.';

                COMMIT TRANSACTION;

            END TRY
            BEGIN CATCH

                IF @@TRANCOUNT > 0
                    ROLLBACK TRANSACTION;

                SET @ResultTypeCode = 0;
                SET @ResultMessageList = ERROR_MESSAGE();
                SET @NewRowRecordID = NULL;

            END CATCH
        END;
        """;

            return sql;
        }


        private string GenerateDelete_ByDisAppendSQL_SP(
List_SelectModel_Entity entity,
List<List_SelectModel_EntityField> entityFields)
        {
            string schemaName = string.IsNullOrWhiteSpace(entity.SchemaName)
                ? "dbo"
                : entity.SchemaName;

            string entityName = entity.EntityEnNameUpper;

            string sql = $"""
        CREATE OR ALTER PROCEDURE [{schemaName}].[SP_{entityName}_Delete_ByDisAppend]
        (
             @RecordID UNIQUEIDENTIFIER,
            @CurrentUserRecordID UNIQUEIDENTIFIER,
            @SelectedRecordIDs NVARCHAR(MAX),
            @ActionMethodNames NVARCHAR(MAX) = NULL,
            @IsAdmin BIT = 0,

            @ResultTypeCode INT OUTPUT,
            @ResultMessageList NVARCHAR(2000) OUTPUT
        )
        AS
        BEGIN
            SET NOCOUNT ON;
            SET XACT_ABORT ON;

            BEGIN TRY

                SET @ResultTypeCode = 0;
                SET @ResultMessageList = NULL;


                IF NULLIF(LTRIM(RTRIM(@SelectedRecordIDs)), '') IS NULL
                BEGIN
                    SET @ResultTypeCode = 0;
                    SET @ResultMessageList = N'رکوردی برای حذف انتخاب نشده است.';
                    RETURN;
                END;

                BEGIN TRANSACTION;



        		DELETE FROM [{entity.SchemaName}].[{entity.EntityEnNameUpper}]
        				WHERE RecordID IN
        				(
        					SELECT TRY_CONVERT(UNIQUEIDENTIFIER, LTRIM(RTRIM(value)))
        					FROM STRING_SPLIT(@SelectedRecordIDs, ',')
        					WHERE TRY_CONVERT(UNIQUEIDENTIFIER, LTRIM(RTRIM(value))) IS NOT NULL
        				);

                SET @ResultTypeCode = 1;
                SET @ResultMessageList = N'حذف با موفقیت انجام شد.';

                COMMIT TRANSACTION;

            END TRY
            BEGIN CATCH

                IF @@TRANCOUNT > 0
                    ROLLBACK TRANSACTION;

                SET @ResultTypeCode = 0;
                SET @ResultMessageList = ERROR_MESSAGE();

            END CATCH
        END
        
        """;

            return sql;
        }


    }
}
