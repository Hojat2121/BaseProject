using P_DAL;
using P_Model;
using P_Service.AOT.CodeGenerator.ServerSide_Generator.model;
using P_Service.GeneralService;
using P_Service.Report.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace P_Service
{
    public class StoredProcedureListGenerator
    {
        private readonly RequestContext _request;

        private readonly DapperDAL DapperDALObj;
        private readonly GeneralTools GeneralToolsObj;
        private readonly EntityService EntityServiceObj;


        public StoredProcedureListGenerator(
            RequestContext request)
        {
            _request = request;

            DapperDALObj = new DapperDAL(request);
            GeneralToolsObj = new GeneralTools(request);
            EntityServiceObj = new EntityService(request);
            modelsMethodObj = new modelsMethod();
        }
        private readonly modelsMethod modelsMethodObj;

        // =========================================================
        // Generate + Create/Alter SQL Stored Procedure
        // =========================================================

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
                await GenerateSQL_SP(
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



                if (entity.IsLinkTable)
                {
                                        string filterCode = $$"""
                                                                    ------------------------------------------------------------
                                                                    -- {{entity.EntityEnNameUpper}} Append Filter
                                                                    ------------------------------------------------------------

                                                                    IF @AlwaysFilterName = N'UseIn{{entity.EntityEnNameUpper}}Append'
                                                                    BEGIN

                                                                        SET @SQLQuery += N'

                                                                            AND {{entity.LinkEntity1EnNameUpper}}.RecordID NOT IN
                                                                            (
                                                                                SELECT relTable.{{entity.LinkEntity1EnNameUpper}}RecordID

                                                                                FROM {{entity.SchemaName}}.{{entity.EntityEnNameUpper}} relTable

                                                                                WHERE relTable.{{entity.LinkEntity2EnNameUpper}}RecordID = @RefrenceRecordID
                                                                            )

                                                                        ';

                                                                    END;
                                                                    """;

                                        bool result = await AddAlwaysFilterToSP(
                                            entity.LinkEntity1SchemaName,
                                            "SP_" + entity.LinkEntity1EnNameUpper + "_List",
                                            filterCode,
                                            "-- " + entity.EntityEnNameUpper + " Append Filter"
                                        );
                    //-------------------------------------------------------------------------------------------------------
                     filterCode = $$"""
                                                                    ------------------------------------------------------------
                                                                    -- {{entity.EntityEnNameUpper}} Append Filter
                                                                    ------------------------------------------------------------

                                                                    IF @AlwaysFilterName = N'UseIn{{entity.EntityEnNameUpper}}Append'
                                                                    BEGIN

                                                                        SET @SQLQuery += N'

                                                                            AND {{entity.LinkEntity2EnNameUpper}}.RecordID NOT IN
                                                                            (
                                                                                SELECT relTable.{{entity.LinkEntity2EnNameUpper}}RecordID

                                                                                FROM {{entity.SchemaName}}.{{entity.EntityEnNameUpper}} relTable

                                                                                WHERE relTable.{{entity.LinkEntity1EnNameUpper}}RecordID = @RefrenceRecordID
                                                                            )

                                                                        ';

                                                                    END;
                                                                    """;

                    result = await AddAlwaysFilterToSP(
                        entity.LinkEntity2SchemaName,
                        "SP_" + entity.LinkEntity2EnNameUpper + "_List",
                        filterCode,
                        "-- " + entity.EntityEnNameUpper + " Append Filter"
                    );
                }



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


        // =========================================================
        // Generate SQL Stored Procedure
        // =========================================================

        public async Task<string> GenerateSQL_SP(
            List_SelectModel_Entity entity,
            List<List_SelectModel_EntityField> entityFields)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            entityFields ??=
                new List<List_SelectModel_EntityField>();


            // =====================================================
            // Entity
            // =====================================================

            string entityName =
                entity.EntityEnNameUpper;

            if (string.IsNullOrWhiteSpace(entityName))
            {
                throw new ArgumentException(
                    "EntityEnName is required.",
                    nameof(entity));
            }

            string schemaName =
                string.IsNullOrWhiteSpace(entity.SchemaName)
                    ? "dbo"
                    : entity.SchemaName;


            // =====================================================
            // Fields
            // =====================================================

            var fields =
         entityFields
             .Where(x =>
                 !string.IsNullOrWhiteSpace(
                     x.EntityFieldEnName))
             .GroupBy(
                 x => x.EntityFieldEnName,
                 StringComparer.OrdinalIgnoreCase)
             .Select(x => x.First())
             .ToList();

            var parameterFields =
                fields
                    .Where(x =>
                        modelsMethodObj.IsOkForListParameter(x))
                    .ToList();

            // =====================================================
            // Generate Parts
            // =====================================================

            string selectFields =
                GenerateSelectFields(
                    entity,
                    fields);

            string joins =
                await GenerateJoins(
                    entity,
                    fields);

            string parameters =
                GenerateParameters(
                    parameterFields);

            string dynamicFilters =
                GenerateDynamicFilters(
                    entity,
                    parameterFields);

            string dynamicSearch =
                GenerateDynamicSearch(
                    entity,
                    fields);

            string dynamicAccessRecordIds =
                GenerateDynamicAccessRecordIds(
                    entity);

            string dynamicReferenceFilter =
                GenerateDynamicReferenceFilter(
                    entity);

            string dynamicAccessFilter =
                GenerateDynamicAccessFilter(
                    entity);


            // =====================================================
            // Sort
            // =====================================================

            string sortColumns =
                GenerateSortColumnValidation(
                    fields);

            string defaultSortColumn =
                GetDefaultSortColumn(fields);


            // =====================================================
            // Dynamic Parameters
            // =====================================================



            string dynamicParameterDefinition =
                GenerateDynamicParameterDefinition(
                    parameterFields);

            string dynamicParameterExecution =
                GenerateDynamicParameterExecution(
                    parameterFields);


            // =====================================================
            // Final Stored Procedure
            // =====================================================

            string result = $"""
CREATE OR ALTER PROCEDURE [{schemaName}].[SP_{entityName}_List]

    @ActionMethodNames NVARCHAR(MAX),
    @RecordID UNIQUEIDENTIFIER = NULL,

    @JsonData NVARCHAR(MAX),
    @IsAdmin BIT,
    @IsActive BIT,
    @SearchValue NVARCHAR(MAX) = NULL,
    @ElementType NVARCHAR(MAX) = NULL,
    @AlwaysFilterName NVARCHAR(MAX) = NULL,
    @ViewFilterName NVARCHAR(MAX) = NULL,
    @PageIndex INT = 0,
    @PageSize INT = 10,
    @SortColumn NVARCHAR(MAX) = NULL,
    @SortType NVARCHAR(MAX) = NULL,
    @RefrenceRecordID UNIQUEIDENTIFIER = NULL,
    @AccessRecordIDs NVARCHAR(MAX) = NULL,
    @CurrentUserRecordID UNIQUEIDENTIFIER = NULL,
    @FromDate DATETIME = NULL,
    @ToDate DATETIME = NULL,
    @FromNumber DATETIME = NULL,
    @ToNumber DATETIME = NULL,
    @ResultTypeCode INT OUTPUT,
    @ResultMessageList NVARCHAR(MAX) OUTPUT,



{parameters}

AS
BEGIN

    SET NOCOUNT ON;

    BEGIN TRY

        BEGIN TRANSACTION;


        ------------------------------------------------------------
        -- Result
        ------------------------------------------------------------

        SET @ResultTypeCode = 0;

        SET @ResultMessageList =
            N'عملیات با موفقیت انجام گردید.';


        ------------------------------------------------------------
        -- Page Index
        ------------------------------------------------------------

        IF @PageIndex IS NULL
           OR @PageIndex < 0
        BEGIN
            SET @PageIndex = 0;
        END;


        ------------------------------------------------------------
        -- Page Size
        ------------------------------------------------------------

        IF @PageSize IS NULL
           OR @PageSize <= 0
        BEGIN
            SET @PageSize = 10;
        END;


        ------------------------------------------------------------
        -- Sort Type
        ------------------------------------------------------------

        IF @SortType IS NULL
           OR UPPER(LTRIM(RTRIM(@SortType))) NOT IN
           (
               N'ASC',
               N'DESC'
           )
        BEGIN
            SET @SortType = N'ASC';
        END;
        ELSE
        BEGIN
            SET @SortType =
                UPPER(LTRIM(RTRIM(@SortType)));
        END;


        ------------------------------------------------------------
        -- Default Sort Column
        ------------------------------------------------------------

        IF @SortColumn IS NULL
           OR LTRIM(RTRIM(@SortColumn)) = N''
        BEGIN
            SET @SortColumn =
                N'{defaultSortColumn}';
        END;


        ------------------------------------------------------------
        -- Access Data Type
        ------------------------------------------------------------

        DECLARE @AccessDataType NVARCHAR(MAX) = NULL;


        IF @IsAdmin <> 1
        BEGIN
            SET @AccessDataType =
                dbo.IsOnlyFullListByAccessData
                (
                    @CurrentUserRecordID,
                    @ActionMethodNames
                );
        END;


        ------------------------------------------------------------
        -- Dynamic SQL
        ------------------------------------------------------------

        DECLARE @SQLQuery NVARCHAR(MAX);


        SET @SQLQuery = N'
            SELECT

                COUNT(*) OVER() AS TotalCount,
                ROW_NUMBER() OVER (ORDER BY '+ QUOTENAME(@SortColumn)+ N' '+ @SortType+ N') AS RowNum, * from (
                Select 

{selectFields}

            FROM [{schemaName}].[{entityName}] [{entityName}]

{joins}
) {entityName}
            WHERE 1 = 1
        ';


        ------------------------------------------------------------
        -- Dynamic Field Filters
        ------------------------------------------------------------

{dynamicFilters}


        ------------------------------------------------------------
        -- Dynamic Search
        ------------------------------------------------------------

{dynamicSearch}


        ------------------------------------------------------------
        -- Access Record IDs
        ------------------------------------------------------------

{dynamicAccessRecordIds}


        ------------------------------------------------------------
        -- Reference Record
        ------------------------------------------------------------

{dynamicReferenceFilter}


        ------------------------------------------------------------
        -- Access
        ------------------------------------------------------------

{dynamicAccessFilter}


        ------------------------------------------------------------
        -- Paging
        ------------------------------------------------------------

        DECLARE @FinalSQLQuery NVARCHAR(MAX);


        SET @FinalSQLQuery = N'
            SELECT *
            FROM
            (
                '
                + @SQLQuery
                + N'
            ) AS ResultQuery

            WHERE RowNum >
                (@PageIndex * @PageSize)

              AND RowNum <=
                ((@PageIndex + 1) * @PageSize)

            ORDER BY RowNum';

        ------------------------------------------------------------
        -- Execute
        ------------------------------------------------------------

        EXEC sp_executesql
            @FinalSQLQuery,

            N'@ActionMethodNames NVARCHAR(MAX),
              @RecordID UNIQUEIDENTIFIER,
              @SearchValue NVARCHAR(MAX),
              @ElementType NVARCHAR(MAX),
              @AlwaysFilterName NVARCHAR(MAX),
              @ViewFilterName NVARCHAR(MAX),
              @PageIndex INT,
              @PageSize INT,
              @SortColumn NVARCHAR(MAX),
              @SortType NVARCHAR(MAX),
              @RefrenceRecordID UNIQUEIDENTIFIER,
              @AccessRecordIDs NVARCHAR(MAX),
              @CurrentUserRecordID UNIQUEIDENTIFIER,
              @FromDate DATETIME,
              @ToDate DATETIME,
              @FromNumber DATETIME ,
              @ToNumber DATETIME ,
              @AccessDataType NVARCHAR(MAX),
{dynamicParameterDefinition}',

            @ActionMethodNames = @ActionMethodNames,
            @RecordID = @RecordID,    
            @SearchValue = @SearchValue,
            @ElementType = @ElementType,
            @AlwaysFilterName = @AlwaysFilterName,
            @ViewFilterName = @ViewFilterName,
            @PageIndex = @PageIndex,
            @PageSize = @PageSize,
            @SortColumn = @SortColumn,
            @SortType = @SortType,
            @RefrenceRecordID = @RefrenceRecordID,
            @AccessRecordIDs = @AccessRecordIDs,
            @CurrentUserRecordID = @CurrentUserRecordID,
            @FromDate = @FromDate,
            @ToDate = @ToDate,
            @FromNumber = @FromNumber ,
            @ToNumber = @ToNumber ,
            @AccessDataType =@AccessDataType,

{dynamicParameterExecution};

        COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

        IF @@TRANCOUNT > 0
        BEGIN
            ROLLBACK TRANSACTION;
        END;


        SET @ResultTypeCode = -1;

        SET @ResultMessageList =
            N'خطا در انجام عملیات: '
            + CAST(ERROR_NUMBER() AS NVARCHAR)
            + N', '
            + CAST(ERROR_LINE() AS NVARCHAR)
            + N', '
            + ERROR_MESSAGE();

    END CATCH;

END;
""";

            return result;
        }


        // =========================================================
        // SELECT Fields
        // =========================================================

        private string GenerateSelectFields(
          List_SelectModel_Entity entity,
          List<List_SelectModel_EntityField> fields)
        {
            string entityName =
                entity.EntityEnName;

            var normalFields =
                fields
                    .Where(field =>
                        !field.IsRelationship &&
                        !field.RelationshipNameRecordID.HasValue)
                    .Select(
                        field =>
                            $"                [{entityName}].[{field.EntityFieldEnName}]")
                    .ToList();

            var relationshipFields =
                fields
                    .Where(field =>
                        !field.IsRelationship &&
                        field.RelationshipNameRecordID.HasValue)
                    .Select(
                        field =>
                            GetSelectFieldsByJoin(field))
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .ToList();

            var selectFields =
                normalFields
                    .Concat(relationshipFields)
                    .ToList();

            return string.Join(
                "," + Environment.NewLine,
                selectFields);
        }

        private string GetSelectFieldsByJoin(
    List_SelectModel_EntityField field)
        {
            var result = SplitFieldName(field.EntityFieldEnName);
            return $"                [{result.A}_{field.RelationshipEntityEnName}].[{field.RelationshipEntityEnName}{result.B}] AS [{field.EntityFieldEnName}]";

        }




        private (string A, string B) SplitFieldName(string fieldName)
        {
            if (string.IsNullOrWhiteSpace(fieldName))
                return (fieldName, string.Empty);

            if (fieldName.EndsWith("Name", StringComparison.OrdinalIgnoreCase))
            {
                return (
                    fieldName.Substring(0, fieldName.Length - "Name".Length),
                    "Name");
            }

            return (fieldName, string.Empty);
        }
        // =========================================================
        // JOIN
        // =========================================================

        private async Task<string> GenerateJoins(
            List_SelectModel_Entity entity,
            List<List_SelectModel_EntityField> fields)
        {
            string entityName =
                entity.EntityEnName;

            EntityService entityService =
                new EntityService(_request);

            var relationships =
                fields
                    .Where(IsRelationship)
                    .ToList();

            if (!relationships.Any())
                return string.Empty;


            var joinList =
                new List<string>();


            foreach (var field in relationships)
            {
                if (field.RelationshipEntityRecordID == null)
                    continue;


                var entityResponse =
                    await entityService.ListEntityAsync(
                        new List_ParametersModel_Entity()
                        {
                            RecordID =
                                field.RelationshipEntityRecordID
                        });


                var joinedEntity =
                    entityResponse
                        ?.SelectedList?
                        .FirstOrDefault();


                if (joinedEntity == null)
                    continue;


                string alias =
                    $"{field.EntityFieldEnName}_{joinedEntity.EntityEnNameUpper}";


                joinList.Add($"""             LEFT JOIN [{joinedEntity.SchemaName}].[{joinedEntity.EntityEnNameUpper}] [{alias}] ON [{alias}].[RecordID] = [{entityName}].[{field.EntityFieldEnName}RecordID] """);
            }


            return string.Join(
                Environment.NewLine,
                joinList);
        }


        // =========================================================
        // Dynamic Filters
        // =========================================================

        private string GenerateDynamicFilters(
            List_SelectModel_Entity entity,
            List<List_SelectModel_EntityField> fields)
        {
            string entityName =
                entity.EntityEnName;


            var filters =
                fields
                    .Select(
                        field => $""" IF @{field.EntityFieldEnName} IS NOT NULL    SET @SQLQuery += N' AND [{field.EntityFieldEnName}] = @{field.EntityFieldEnName}';""")
                    .ToList();

            filters.Add($""" IF @RecordID IS NOT NULL SET @SQLQuery += N' AND [{entityName}].[RecordID] = @RecordID' """);
            filters.Add($""" IF @FromDate IS NOT NULL SET @SQLQuery += N' AND [{entityName}].[CreateByDate] >= @FromDate'; """);
            filters.Add($""" IF @ToDate IS NOT NULL SET @SQLQuery += N' AND [{entityName}].[CreateByDate] <= @ToDate'; """);

            filters.Add($""" IF @FromNumber IS NOT NULL SET @SQLQuery += N' AND [{entityName}].[NumberCode] >= @FromNumber'; """);
            filters.Add($""" IF @ToNumber IS NOT NULL SET @SQLQuery += N' AND [{entityName}].[NumberCode] <= @ToNumber'; """);

            return string.Join(
                Environment.NewLine,
                filters);
        }


        // =========================================================
        // Dynamic Search
        // =========================================================

        private string GenerateDynamicSearch(
            List_SelectModel_Entity entity,
            List<List_SelectModel_EntityField> fields)
        {
            string entityName =
                entity.EntityEnName;


            var searchableFields =
                fields
                    .Where(IsSearchable)
                    .Where(field =>
                        !field.EntityFieldEnName.Contains(
                            "RecordID",
                            StringComparison.OrdinalIgnoreCase))
                    .Select(field =>
                        field.EntityFieldEnName)
                    .Distinct(
                        StringComparer.OrdinalIgnoreCase)
                    .ToList();


            if (!searchableFields.Any())
            {
                return """
        IF @SearchValue IS NOT NULL
           AND LTRIM(RTRIM(@SearchValue)) <> N''
        BEGIN

            SET @SQLQuery +=
                N' AND 1 = 0';

        END;
        """;
            }


            string gridConditions =
                string.Join(
                    Environment.NewLine +
                    "                    OR ",
                    searchableFields.Select(
                        field =>
                            $"[{field}] LIKE N''%'' + @SearchValue + N''%''"));


            string selectBoxField =
                searchableFields.First();


            return $"""
        IF @SearchValue IS NOT NULL
           AND LTRIM(RTRIM(@SearchValue)) <> N''
        BEGIN

            IF @ElementType = N'grid'
            BEGIN

                SET @SQLQuery += N'
                    AND
                    (
                        {gridConditions}
                    )';

            END;


            IF @ElementType = N'selectBox'
            BEGIN

                SET @SQLQuery +=
                    N' AND [{entityName}].[{selectBoxField}] LIKE N''%'' + @SearchValue + N''%''';

            END;

        END;
        """;
        }


        // =========================================================
        // Access Record IDs
        // =========================================================

        private string GenerateDynamicAccessRecordIds(
            List_SelectModel_Entity entity)
        {
            string entityName =
                entity.EntityEnName;


            return $"""
        IF @AccessRecordIDs IS NOT NULL
           AND LTRIM(RTRIM(@AccessRecordIDs)) <> N''
        BEGIN

            SET @SQLQuery +=
                N' AND [{entityName}].[RecordID] IN
                (
                    SELECT Code
                    FROM dbo.pub_fn_ConvertToCodeList(@AccessRecordIDs)
                )';

        END;
        """;
        }


        // =========================================================
        // Reference Filter
        // =========================================================

        private string GenerateDynamicReferenceFilter(
            List_SelectModel_Entity entity)
        {
            string entityName =
                entity.EntityEnName;


            return $"""
        IF @AlwaysFilterName =
               N'GetRecordForEditFormByRefrenceCode'
           AND @RefrenceRecordID IS NOT NULL
        BEGIN

            SET @SQLQuery +=
                N' AND [{entityName}].[RecordID] = @RefrenceRecordID';

        END;
        """;
        }


        // =========================================================
        // Access
        // =========================================================

        private string GenerateDynamicAccessFilter(
            List_SelectModel_Entity entity)
        {
            string entityName =
                entity.EntityEnName;


            return $"""
        IF @IsAdmin <> 1
           AND @AccessDataType IS NOT NULL
        BEGIN

            SET @SQLQuery +=
                N' AND [{entityName}].[RecordID] IN
                (
                    SELECT DataRecordID

                    FROM sec.sec_fn_getAccessRecordUser
                    (
                        @CurrentUserRecordID,
                        @ActionMethodNames,
                        @AccessDataType
                    )
                )';

        END;
        """;
        }


        // =========================================================
        // Sort Column Validation
        // =========================================================

        private string GenerateSortColumnValidation(
            List<List_SelectModel_EntityField> fields)
        {
            var columns =
                fields
                    .Select(
                        x => x.EntityFieldEnName)
                    .Where(
                        x =>
                            !string.IsNullOrWhiteSpace(x))
                    .Distinct(
                        StringComparer.OrdinalIgnoreCase)
                    .ToList();


            if (!columns.Any())
                return "            N'RecordID'";


            return string.Join(
                "," + Environment.NewLine,
                columns.Select(
                    x =>
                        $"            N'{x.Replace("'", "''")}'"));
        }


        // =========================================================
        // Parameters
        // =========================================================

        private string GenerateParameters(
            List<List_SelectModel_EntityField> fields)
        {
            if (!fields.Any())
                return "    @RecordID UNIQUEIDENTIFIER = NULL";


            return string.Join(
                "," + Environment.NewLine,
                fields.Select(
                    field =>
                        $"    @{field.EntityFieldEnName} {GetSqlType(field)} = NULL"));
        }


        // =========================================================
        // Dynamic Parameter Definition
        // =========================================================

        private string GenerateDynamicParameterDefinition(
            List<List_SelectModel_EntityField> fields)
        {
            if (!fields.Any())
                return
                    "              @RecordID UNIQUEIDENTIFIER";


            return string.Join(
                "," + Environment.NewLine,
                fields.Select(
                    field =>
                        $"              @{field.EntityFieldEnName} {GetSqlType(field)}"));
        }


        // =========================================================
        // Dynamic Parameter Execution
        // =========================================================

        private string GenerateDynamicParameterExecution(
            List<List_SelectModel_EntityField> fields)
        {
            if (!fields.Any())
                return
                    "            @RecordID = @RecordID";


            return string.Join(
                "," + Environment.NewLine,
                fields.Select(
                    field =>
                        $"            @{field.EntityFieldEnName} = @{field.EntityFieldEnName}"));
        }


        // =========================================================
        // Default Sort
        // =========================================================

        private string GetDefaultSortColumn(
            List<List_SelectModel_EntityField> fields)
        {
            if (fields.Any(x =>
                string.Equals(
                    x.EntityFieldEnName,
                    "ShowIndex",
                    StringComparison.OrdinalIgnoreCase)))
            {
                return "ShowIndex";
            }


            if (fields.Any(x =>
                string.Equals(
                    x.EntityFieldEnName,
                    "RecordID",
                    StringComparison.OrdinalIgnoreCase)))
            {
                return "RecordID";
            }


            return
                fields
                    .FirstOrDefault()
                    ?.EntityFieldEnName
                ?? "RecordID";
        }


        // =========================================================
        // Searchable
        // =========================================================

        private bool IsSearchable(
            List_SelectModel_EntityField field)
        {
            return field.ElementTypeInfoEnName switch
            {
                "TextBox" => true,
                "TextArea" => true,
                "String" => true,
                "NationalCode" => true,
                "CardNumber" => true,
                "Sheba" => true,

                _ => false
            };
        }


        // =========================================================
        // Relationship
        // =========================================================

        private bool IsRelationship(
            List_SelectModel_EntityField field)
        {
            return
                string.Equals(
                    field.ElementTypeInfoEnName,
                    "RelationshipField",
                    StringComparison.OrdinalIgnoreCase)
                ||
                field.IsRelationship;
        }


        // =========================================================
        // SQL Type
        // =========================================================

        private string GetSqlType(
            List_SelectModel_EntityField field)
        {
            return field.ElementTypeInfoEnName switch
            {
                "Guid" =>
                    "UNIQUEIDENTIFIER",

                "RelationshipField" =>
                    "UNIQUEIDENTIFIER",

                "Integer" =>
                    "INT",

                "Long" =>
                    "BIGINT",

                "DecimalBox" =>
                    "DECIMAL(18,2)",

                "Double" =>
                    "FLOAT",

                "Boolean" =>
                    "BIT",

                "DateBoxDay" =>
                    "DATETIME",

                "DateBox" =>
                    "DATETIME",

                "Progress" =>
                    "DECIMAL(5,2)",

                "StarRating" =>
                    "INT",

                "TextBox" =>
                    "NVARCHAR(MAX)",

                "TextArea" =>
                    "NVARCHAR(MAX)",

                "String" =>
                    "NVARCHAR(MAX)",

                "NationalCode" =>
                    "NVARCHAR(20)",

                "CardNumber" =>
                    "NVARCHAR(20)",

                "Sheba" =>
                    "NVARCHAR(50)",

                "MapPicker" =>
                    "NVARCHAR(MAX)",

                _ =>
                    "NVARCHAR(MAX)"
            };
        }




        // =========================================================
        // Add Always Filter To Stored Procedure
        // =========================================================

        private async Task<bool> AddAlwaysFilterToSP(
            string schemaName,
            string procedureName,
            string filterCode,
            string filterMarker)
        {
            if (string.IsNullOrWhiteSpace(filterCode))
                throw new ArgumentException(nameof(filterCode));

            if (string.IsNullOrWhiteSpace(filterMarker))
                throw new ArgumentException(nameof(filterMarker));

            return await DapperDALObj.UpdateStoredProcedureAsync(
                schemaName,
                procedureName,
                procedureContent =>
                {
                    // =================================================
                    // Check Duplicate
                    // =================================================

                    if (procedureContent.Contains(
                        filterMarker,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        return null;
                    }

                    // =================================================
                    // Find View Filters Section
                    // =================================================

                    const string anchor = "-- Reference Record";

                    int anchorIndex =
                        procedureContent.IndexOf(
                            anchor,
                            StringComparison.OrdinalIgnoreCase);

                    if (anchorIndex == -1)
                    {
                        throw new Exception(
                            "قسمت View Filters در Stored Procedure پیدا نشد.");
                    }

                    // =================================================
                    // Find Insert Position
                    // =================================================

                    const string separator =
                        "------------------------------------------------------------";

                    int insertIndex =
                        procedureContent.LastIndexOf(
                            separator,
                            anchorIndex,
                            StringComparison.Ordinal);

                    if (insertIndex == -1)
                    {
                        throw new Exception(
                            "محل درج فیلتر در Stored Procedure پیدا نشد.");
                    }

                    // =================================================
                    // Insert Filter
                    // =================================================

                    string updatedContent =
                        procedureContent.Insert(
                            insertIndex,
                            filterCode.Trim()
                            + Environment.NewLine
                            + Environment.NewLine);

                    // =================================================
                    // Convert CREATE To ALTER
                    // =================================================

                    updatedContent =
                        System.Text.RegularExpressions.Regex.Replace(
                            updatedContent,
                            @"^\s*CREATE\s+(PROC(?:EDURE)?)\b",
                            "ALTER $1",
                            System.Text.RegularExpressions.RegexOptions.IgnoreCase);

                    return updatedContent;
                });
        }
    }
}