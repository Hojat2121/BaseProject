using P_DAL;
using P_Model;
using P_Service.GeneralService;
using P_Service.Report.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static P_Model.FormDesignerModel;

namespace P_Service.AOT.CodeGenerator.ClientSide_Generator.Angular.form
{
    public class AngularFormHtmlGenerator
    {

        private readonly RequestContext _request;
        public AngularFormHtmlGenerator(RequestContext request)
        {
            DapperDALObj = new DapperDAL(request);
            GeneralToolsObj = new GeneralTools(request);
            _request = request;
        }
        DapperDAL DapperDALObj;
        GeneralTools GeneralToolsObj;
        List_SelectModel_Entity entity;

        public async Task<mdlResponse<List_SelectModel_Entity>> Generat(List_SelectModel_Entity _entity, List<List_SelectModel_EntityField> entityFields)
        {
            entity = _entity;
            string mainPath = @"G:\SafahanProject\Project2025\AOT2025";

            string htmlPath =
                Path.Combine(
                    mainPath,
                    "P_UI",
                    "ClientApp",
                    "src",
                    "app",
                    "features",
                    entity.ModuleFolderNameLower,
                    entity.EntityEnNameLower,
                    "ui",
                    $"{entity.EntityEnNameLower}-form"
                );

            // اگر پوشه وجود نداشت، ایجادش کن
            Directory.CreateDirectory(htmlPath);

            // تولید HTML
            string html = Generate(entity.FormDesigneJson);

            // مسیر فایل HTML
            string htmlFilePath =
                Path.Combine(
                    htmlPath,
                    $"{entity.EntityEnNameLower}-form.component.html"
                );

            // ذخیره فایل
            await File.WriteAllTextAsync(
                htmlFilePath,
                html,
                Encoding.UTF8
            );

            return new mdlResponse<List_SelectModel_Entity>()
            {
                ResultTypeCode = 0,
                SelectedList = new List<List_SelectModel_Entity>()
                 {
                 entity
                  }
            };
        }

        public string Generate(string formDesigneJson)
        {
            //var tabs = JsonSerializer.Deserialize<List<FormDesignerTabModel>>(
            //    formDesigneJson
            //);

            var tabs = DeserializeTabs(formDesigneJson);

            var tabCount = tabs?.Count ?? 0;

            var rowCount = tabs?.Sum(x => x.Rows?.Count ?? 0) ?? 0;

            var html = new StringBuilder();

            html.AppendLine("<div class=\"sfn-entity-form\">");

            html.AppendLine();
            html.AppendLine("  <nz-tabs [nzTabPosition]=\"position\"");
            html.AppendLine("             [nzType]=\"nzType\">");

            foreach (var tab in tabs ?? [])
            {
                GenerateTab(html, tab);
            }

            html.AppendLine("  </nz-tabs>");
            html.AppendLine();
            html.AppendLine("</div>");

            html.AppendLine();
            html.AppendLine();
            html.AppendLine("<!-- دکمه‌های فرم -->");

            html.AppendLine("<div class=\"button-group\">");

            html.AppendLine("""
              <sfn-button btnTitle="ذخیره"
                          icon="fontawesome"
                          iconClass="fas fa-save"
                          (onClick)="save()"
                          btnType="save"
                          class="btn-small sfn-form-btn">
              </sfn-button>
            """);

            html.AppendLine();

            html.AppendLine("""
              <sfn-button btnTitle="حذف"
                          icon="fontawesome"
                          iconClass="fas fa-trash"
                          (onClick)="onDelete()"
                          btnType="delete"
                          class="btn-small sfn-form-btn">
              </sfn-button>
            """);

            html.AppendLine("</div>");

            return html.ToString();
        }

        public List<FormDesignerModel.FormDesignerTabModel> DeserializeTabs(string? json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return new List<FormDesignerModel.FormDesignerTabModel>();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            try
            {
                json = json.Trim();

                if (json.StartsWith("["))
                {
                    return JsonSerializer.Deserialize<List<FormDesignerModel.FormDesignerTabModel>>(
                        json,
                        options
                    ) ?? new List<FormDesignerModel.FormDesignerTabModel>();
                }

                if (json.StartsWith("{"))
                {
                    var formDesigner = JsonSerializer.Deserialize<FormDesignerModel>(
                        json,
                        options
                    );

                    return formDesigner?.Tabs
                        ?? new List<FormDesignerModel.FormDesignerTabModel>();
                }

                throw new JsonException("ساختار JSON فرم نامعتبر است.");
            }
            catch (JsonException ex)
            {
                throw new Exception("خطا در خواندن FormDesigner JSON.", ex);
            }
        }
        private void GenerateTab(StringBuilder html, FormDesignerTabModel tab)
        {
            html.AppendLine($@"
    <nz-tab nzTitle=""{tab.TabName}"">");

            foreach (var row in tab.Rows)
            {
                html.AppendLine(@"
        <div class=""row"">");

                foreach (var column in row.Columns)
                {
                    html.AppendLine($@"
            <div class=""TabColumn TabColumn_{column.ColumnIndex}
                        col-lg-{column.ColLg}
                        col-md-{column.ColMd}
                        col-sm-{column.ColSm}
                        col-xs-{column.ColXs}"">

                <div class=""sfn_InnerTabColumn"">");

                    foreach (var field in column.Fields)
                    {
                            GenerateField(html, field);
                    }

                    html.AppendLine(@"
                </div>
            </div>");
                }

                html.AppendLine(@"
        </div>");
            }

            html.AppendLine(@"
    </nz-tab>");
        }

        private void GenerateField(
            StringBuilder html,
            List_SelectModel_EntityField field)
        {

            html.AppendLine(@"
        <div class=""form-group"">");

            if (field.ElementTypeInfoEnName != "Switch")
            {
                html.AppendLine($@"
            <label class=""LabelForField"">
                {field.EntityFieldName}:
            </label>");
            }


            switch (field.ElementTypeInfoEnName)
            {
                case "RelationshipField":
                    GenerateRelationshipField(html, field);
                    break;

                case "Progress":
                    GenerateProgress(html, field);
                    break;

                case "StarRating":
                    GenerateStarRating(html, field);
                    break;

                case "Sheba":
                    GenerateSheba(html, field);
                    break;

                case "CardNumber":
                    GenerateCardNumber(html, field);
                    break;

                case "NationalCode":
                    GenerateNationalCode(html, field);
                    break;

                //case "MapPicker":
                //    GenerateMapPicker(html, field);
                //    break;

                case "ColorPicker":
                    GenerateColorPicker(html, field);
                    break;

                case "FileUpload":
                    GenerateFileUpload(html, field);
                    break;

                case "Switch":
                    GenerateSwitch(html, field);
                    break;

                case "MultiSelect":
                    GenerateMultiSelect(html, field);
                    break;

                case "RadioGroup":
                    GenerateRadioGroup(html, field);
                    break;

                case "SelectBox":
                    GenerateSelectBox(html, field);
                    break;

                case "DecimalBox":
                    GenerateDecimalBox(html, field);
                    break;

                case "IntegerBox":
                    GenerateIntegerBox(html, field);
                    break;

                case "UrlBox":
                    GenerateUrlBox(html, field);
                    break;

                case "Mobile":
                    GenerateMobile(html, field);
                    break;

                case "EmailBox":
                    GenerateEmailBox(html, field);
                    break;

                case "PasswordBox":
                    GeneratePasswordBox(html, field);
                    break;

                case "TextArea":
                    GenerateTextArea(html, field);
                    break;

                case "TextBox":
                    GenerateTextBox(html, field);
                    break;

                case "DateBoxDay":
                    GenerateDateBoxDay(html, field);
                    break;

                //case "DateBoxMonth":
                //    GenerateDateBoxMonth(html, field);
                //    break;

                default:
                    GenerateTextBox(html, field);
                    break;
            }

            html.AppendLine(@"
        </div>");
        }

        private void GenerateRelationshipField(StringBuilder html, List_SelectModel_EntityField field)
        {
            var disabledAttribute = field.IsDisabled ? @"[disabled]=""true""" : string.Empty;

            html.AppendLine($@"
                  <div class=""form-group"">
                    <label class=""LabelForField""> جدول ارتباطی:</label>
                    <{field.RelationshipEntityEnNameLower}-select (onChanged)=""on{field.RelationshipEntityEnNameUpper}Change($event)"" ngDefaultControl {disabledAttribute} [(ngModelValue)]=""mainModel.{field.EntityFieldEnNameLower}RecordID"" name=""{field.EntityFieldEnNameLower}RecordID"" alwaysFilterName=""UseIn{entity.EntityEnNameUpper}""></{field.RelationshipEntityEnNameLower}-select>
                  </div>

");
        
        }

        private void GenerateTextBox(
    StringBuilder html,
    List_SelectModel_EntityField field)
        {
            var disabledAttribute = field.IsDisabled ? @"[disabled]=""true""": string.Empty;

            html.AppendLine($@"
        <sfn-text-box
            ngDefaultControl
            {disabledAttribute}
            sfnValidator
            [(ngModel)]=""mainModel.{field.EntityFieldEnNameLower}"">
        </sfn-text-box>");
        }


        private void GenerateTextArea(
            StringBuilder html,
            List_SelectModel_EntityField field)
        {
            var disabledAttribute = field.IsDisabled ? @"[disabled]=""true""" : string.Empty;

            html.AppendLine($@"
        <sfn-text-area
            ngDefaultControl
            {disabledAttribute}
            sfnValidator
            [(ngModel)]=""mainModel.{field.EntityFieldEnNameLower}"">
        </sfn-text-area>");
        }


        
       private void GenerateDateBoxDay(
            StringBuilder html,
            List_SelectModel_EntityField field)
        {
            var disabledAttribute = field.IsDisabled ? @"[disabled]=""true""" : string.Empty;

            html.AppendLine($@"
        <sfn-number-box
            format=""#""
            ngDefaultControl
            {disabledAttribute}
            sfnValidator
            [(ngModel)]=""mainModel.{field.EntityFieldEnNameLower}"">
        </sfn-number-box>");
        }



        private void GenerateIntegerBox(
            StringBuilder html,
            List_SelectModel_EntityField field)
        {
            var disabledAttribute = field.IsDisabled ? @"[disabled]=""true""" : string.Empty;

            html.AppendLine($@"
        <sfn-number-box
            format=""#""
            ngDefaultControl
            {disabledAttribute}
            sfnValidator
            [(ngModel)]=""mainModel.{field.EntityFieldEnNameLower}"">
        </sfn-number-box>");
        }


        private void GenerateDecimalBox(
            StringBuilder html,
            List_SelectModel_EntityField field)
        {

            var disabledAttribute = field.IsDisabled ? @"[disabled]=""true""" : string.Empty;

            html.AppendLine($@"
        <sfn-number-box
            format=""#,##0.##""
            ngDefaultControl
            {disabledAttribute}
            sfnValidator
            [(ngModel)]=""mainModel.{field.EntityFieldEnNameLower}"">
        </sfn-number-box>");


        }




        private void GenerateSwitch(
            StringBuilder html,
            List_SelectModel_EntityField field)
        {
            var disabledAttribute = field.IsDisabled ? @"[disabled]=""true""" : string.Empty;

            html.AppendLine($@"
                <div class=""form-group"">
                  <sfn-switch ngDefaultControl {disabledAttribute} label=""{field.EntityFieldName}"" [(ngModel)]=""mainModel.{field.EntityFieldEnNameLower}""></sfn-switch>
                </div>");
        }


        private void GenerateProgress(
            StringBuilder html,
            List_SelectModel_EntityField field)
        {
            var disabledAttribute = field.IsDisabled ? @"[disabled]=""true""" : string.Empty;
            html.AppendLine($@"
        <sfn-progress-bar
            ngDefaultControl
            {disabledAttribute}
            [(ngModel)]=""mainModel.{field.EntityFieldEnNameLower}"">
        </sfn-progress-bar>");
        }


        private void GenerateStarRating(
            StringBuilder html,
            List_SelectModel_EntityField field)
        {
            var disabledAttribute = field.IsDisabled ? @"[disabled]=""true""" : string.Empty;
            html.AppendLine($@"
        <sfn-star-rating
            ngDefaultControl
            {disabledAttribute}
            [(ngModel)]=""mainModel.{field.EntityFieldEnNameLower}"">
        </sfn-star-rating>");
        }


        private void GenerateColorPicker(
            StringBuilder html,
            List_SelectModel_EntityField field)
        {
            var disabledAttribute = field.IsDisabled ? @"[disabled]=""true""" : string.Empty;
            html.AppendLine($@"
        <sfn-color-box
            ngDefaultControl
            {disabledAttribute}
            [(ngModel)]=""mainModel.{field.EntityFieldEnNameLower}"">
        </sfn-color-box>");
        }


        private void GenerateFileUpload(
            StringBuilder html,
            List_SelectModel_EntityField field)
        {
            var disabledAttribute = field.IsDisabled ? @"[disabled]=""true""" : string.Empty;
            html.AppendLine($@"
        <sfn-file-uploader
            ngDefaultControl
            {disabledAttribute}
            [(ngModel)]=""mainModel.{field.EntityFieldEnNameLower}"">
        </sfn-file-uploader>");
        }


        private void GenerateRadioGroup(
            StringBuilder html,
            List_SelectModel_EntityField field)
        {
            var disabledAttribute = field.IsDisabled ? @"[disabled]=""true""" : string.Empty;
            html.AppendLine($@"
        <sfn-radio-group
            ngDefaultControl
            {disabledAttribute}
            [(ngModel)]=""mainModel.{field.EntityFieldEnNameLower}"">
        </sfn-radio-group>");
        }


        private void GenerateSelectBox(
            StringBuilder html,
            List_SelectModel_EntityField field)
        {
            var disabledAttribute = field.IsDisabled ? @"[disabled]=""true""" : string.Empty;
            html.AppendLine($@"
        <sfn-select-box
            ngDefaultControl
            {disabledAttribute}
            [(ngModelValue)]=""mainModel.{field.EntityFieldEnNameLower}"">
            name=""{field.EntityFieldEnNameLower}""
        </sfn-select-box>");
        }


        private void GenerateMultiSelect(
            StringBuilder html,
            List_SelectModel_EntityField field)
        {
            var disabledAttribute = field.IsDisabled ? @"[disabled]=""true""" : string.Empty;
            html.AppendLine($@"
        <sfn-select-box
            ngDefaultControl
            {disabledAttribute}
            [multiple]=""true""
            [(ngModelValue)]=""mainModel.{field.EntityFieldEnNameLower}"">
            name=""{field.EntityFieldEnNameLower}""
        </sfn-select-box>");
        }


        private void GeneratePasswordBox(
            StringBuilder html,
            List_SelectModel_EntityField field)
        {
            var disabledAttribute = field.IsDisabled ? @"[disabled]=""true""" : string.Empty;
            html.AppendLine($@"
        <sfn-text-box
            type=""password""
            ngDefaultControl
            {disabledAttribute}
            sfnValidator
            [(ngModel)]=""mainModel.{field.EntityFieldEnNameLower}"">
        </sfn-text-box>");
        }


        private void GenerateEmailBox(
            StringBuilder html,
            List_SelectModel_EntityField field)
        {
            var disabledAttribute = field.IsDisabled ? @"[disabled]=""true""" : string.Empty;
            html.AppendLine($@"
        <sfn-text-box
            type=""email""
            ngDefaultControl
            {disabledAttribute}
            sfnValidator
            [(ngModel)]=""mainModel.{field.EntityFieldEnNameLower}"">
        </sfn-text-box>");
        }


        private void GenerateMobile(
            StringBuilder html,
            List_SelectModel_EntityField field)
        {
            var disabledAttribute = field.IsDisabled ? @"[disabled]=""true""" : string.Empty;
            html.AppendLine($@"
        <sfn-text-box
            type=""tel""
            ngDefaultControl
            {disabledAttribute}
            sfnValidator
            [(ngModel)]=""mainModel.{field.EntityFieldEnNameLower}"">
        </sfn-text-box>");
        }


        private void GenerateUrlBox(
            StringBuilder html,
            List_SelectModel_EntityField field)
        {
            var disabledAttribute = field.IsDisabled ? @"[disabled]=""true""" : string.Empty;
            html.AppendLine($@"
        <sfn-text-box
            type=""url""
            ngDefaultControl
            {disabledAttribute}
            sfnValidator
            [(ngModel)]=""mainModel.{field.EntityFieldEnNameLower}"">
        </sfn-text-box>");
        }


        private void GenerateSheba(
            StringBuilder html,
            List_SelectModel_EntityField field)
        {
            var disabledAttribute = field.IsDisabled ? @"[disabled]=""true""" : string.Empty;
            html.AppendLine($@"
        <sfn-text-box
            ngDefaultControl
            {disabledAttribute}
            sfnValidator
            [(ngModel)]=""mainModel.{field.EntityFieldEnNameLower}"">
        </sfn-text-box>");
        }


        private void GenerateCardNumber(
            StringBuilder html,
            List_SelectModel_EntityField field)
        {
            var disabledAttribute = field.IsDisabled ? @"[disabled]=""true""" : string.Empty;
            html.AppendLine($@"
        <sfn-text-box
            ngDefaultControl
            {disabledAttribute}
            sfnValidator
            [(ngModel)]=""mainModel.{field.EntityFieldEnNameLower}"">
        </sfn-text-box>");
        }


        private void GenerateNationalCode(
            StringBuilder html,
            List_SelectModel_EntityField field)
        {
            var disabledAttribute = field.IsDisabled ? @"[disabled]=""true""" : string.Empty;
            html.AppendLine($@"
        <sfn-text-box
            ngDefaultControl
            {disabledAttribute}
            sfnValidator
            [(ngModel)]=""mainModel.{field.EntityFieldEnNameLower}"">
        </sfn-text-box>");
        }




    }
}
