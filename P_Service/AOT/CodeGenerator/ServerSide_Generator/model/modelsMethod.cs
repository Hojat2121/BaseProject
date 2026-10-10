using P_Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P_Service.AOT.CodeGenerator.ServerSide_Generator.model
{
    public class modelsMethod
    {
        public string GetCSharpType(List_SelectModel_EntityField field)
        {
            string type = field.ElementTypeInfoName switch
            {
                "GUID" => "Guid",
                "RelationshipField" => "Guid",
                "SelectBox" => "Guid",

                "Progress" => "int",
                "StarRating" => "int",
                "IntegerBox" => "int",

                "DecimalBox" => "decimal",

                "Switch" => "bool",

                "DateBoxDay" => "DateTime",
                "DateBoxMonth" => "DateTime",

                "Sheba" => "string",
                "CardNumber" => "string",
                "NationalCode" => "string",
                "MapPicker" => "string",
                "ColorPicker" => "string",
                "FileUpload" => "string",
                "MultiSelect" => "string",
                "RadioGroup" => "string",
                "UrlBox" => "string",
                "Mobile" => "string",
                "EmailBox" => "string",
                "PasswordBox" => "string",
                "TextArea" => "string",
                "TextBox" => "string",

                _ => "string"
            };

            if (field.IsNotNull)
                return type;

            return type == "string"
                ? "string?"
                : $"{type}?";
        }

        public Boolean IsOkForInsertParameter(List_SelectModel_EntityField field) {


            var mdlPublicAllSaveParameters = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase)
                    {
                        "CurrentUserRecordID",
                        "IsAdmin",
                        "RecordID",
                        "ShowIndex",
                        "NumberCode",

                        "IsActive",
                        "Description",
                        "ModifyByRecordID",
                        "CreateByRecordID"




    };


            return
                (!mdlPublicAllSaveParameters.Contains(field.EntityFieldEnNameUpper)
                && !field.IsRelationship
                && field.RelationshipNameRecordID == null
                && ( !field.IsDisabled || field.RelationshipCodeRecordID.HasValue)
                && field.ElementTypeInfoEnName != "InnerList"
                );


        }


        public HashSet<string> getDefaultListParameters()
        {
            var mdlPublicAllListParameters = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                    {
                        "JsonData",
                        "AlwaysFilterName",
                        "ViewFilterName",
                        "RefrenceRecordID",
                        "CurrentUserRecordID",

                        "PageIndex",
                        "PageSize",
                        "SortColumn",
                        "SortType",
                        "SearchValue",
                        "ElementType",

                        "AccessRecordIDs",
                        "ActionMethodNames",
                        "IsAdmin",
                        "IsActive",

                        "FromDate",
                        "ToDate",

                        "FromNumber",
                        "ToNumber",
                        "RecordID",
    };

          
            return mdlPublicAllListParameters;
        }


        public Boolean IsOkForListParameter(List_SelectModel_EntityField field)
        {
            var mdlPublicAllListParameters = getDefaultListParameters();
           
            var CSharpType = GetCSharpType(field);
            CSharpType= CSharpType.Replace("?", "");
            Boolean returnVal =
                (
                !mdlPublicAllListParameters.Contains(field.EntityFieldEnNameUpper)
                && (CSharpType == "Guid" || CSharpType == "bool")
                && !field.IsRelationship
                && (!field.IsDisabled || CSharpType == "Guid")
                && field.ElementTypeInfoEnName != "InnerList"
                );


            return returnVal;
        }


        public Boolean IsOkForList(List_SelectModel_EntityField field)
        {
            var mdlPublicAllList = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                    {
                        "RowNum",
                        "NumberCode",
                        "IsActive",
                        "ModifyByDate",
                        "PersianModifyByDate",
                        "CreateByDate",
                        "PersianCreateByDate",
                        "ShowIndex",
                        "Description",
                        "RecordID",
                        "ModifyByRecordID",
                        "CreateByRecordID",
                        "ModifyByName",
                        "CreateByName",
                        "FullName",
                        "GridRowColor",
                        "GridRowTitle"

    };

            var CSharpType = GetCSharpType(field);
            return
                (
                !mdlPublicAllList.Contains(field.EntityFieldEnNameUpper)
                && !field.IsRelationship
                && field.ElementTypeInfoEnName != "InnerList"
                );
        }

        #region SQL Type

        public string GetSqlType(
            List_SelectModel_EntityField field)
        {
            return field.ElementTypeInfoEnName switch
            {
                "GUID" =>
                    "UNIQUEIDENTIFIER",

                "RelationshipField" =>
                    "UNIQUEIDENTIFIER",

                "SelectBox" =>
                    "UNIQUEIDENTIFIER",

                "Progress" =>
                    "INT",

                "StarRating" =>
                    "INT",

                "IntegerBox" =>
                    "INT",

                "DecimalBox" =>
                    "DECIMAL(18,2)",

                "Switch" =>
                    "BIT",

                "DateBoxDay" =>
                    "DATETIME",

                "DateBoxMonth" =>
                    "DATETIME",

                "Sheba" =>
                    "NVARCHAR(50)",

                "CardNumber" =>
                    "NVARCHAR(20)",

                "NationalCode" =>
                    "NVARCHAR(20)",

                "MapPicker" =>
                    "NVARCHAR(MAX)",

                "ColorPicker" =>
                    "NVARCHAR(50)",

                "FileUpload" =>
                    "NVARCHAR(MAX)",

                "MultiSelect" =>
                    "NVARCHAR(MAX)",

                "RadioGroup" =>
                    "NVARCHAR(MAX)",

                "UrlBox" =>
                    "NVARCHAR(MAX)",

                "Mobile" =>
                    "NVARCHAR(20)",

                "EmailBox" =>
                    "NVARCHAR(320)",

                "PasswordBox" =>
                    "NVARCHAR(MAX)",

                "TextArea" =>
                    "NVARCHAR(MAX)",

                "TextBox" =>
                    "NVARCHAR(MAX)",

                _ =>
                    "NVARCHAR(MAX)"
            };
        }

        #endregion


    }
}
