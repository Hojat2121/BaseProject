using P_DAL;
using P_Model;
using P_Service.GeneralService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P_Service.AOT.CodeGenerator.ClientSide_Generator.Angular.append1
{
    public class AngularAppend1CSSGenerator
    {
        private readonly RequestContext _request;
        public AngularAppend1CSSGenerator(RequestContext request)
        {
            DapperDALObj = new DapperDAL(request);
            GeneralToolsObj = new GeneralTools(request);
            _request = request;
        }
        DapperDAL DapperDALObj;
        GeneralTools GeneralToolsObj;

        public async Task<mdlResponse<List_SelectModel_Entity>> Generat(List_SelectModel_Entity entity, List<List_SelectModel_EntityField> entityFields)
        {
            string mainPath = await GeneralToolsObj.GetProjectPath();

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
                    $"{entity.EntityEnNameLower}-list-append-{entity.LinkEntity1EnNameLower}"
                );

            // اگر پوشه وجود نداشت، ایجادش کن
            Directory.CreateDirectory(htmlPath);

            // تولید HTML
            string html = GenerateCSS(entity);

            // مسیر فایل HTML
            string htmlFilePath =
                Path.Combine(
                    htmlPath,
                    $"{entity.EntityEnNameLower}-list-append-{entity.LinkEntity1EnNameLower}.component.css"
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

        private string GenerateCSS(List_SelectModel_Entity entity)
        {
            var ts = new StringBuilder();

            ts.Append(
                $$"""
                                  
                 .user-assignment {
                   direction: rtl;
                   padding: 12px;
                 }

                 .assignment-card {
                   height: 100%;
                   display: flex;
                   flex-direction: column;
                   background: #fff;
                   border: 1px solid #e5e7eb;
                   border-radius: 12px;
                   overflow: hidden;
                   box-shadow: 0 3px 12px rgba(0, 0, 0, 0.045);
                   transition: box-shadow 0.2s ease, transform 0.2s ease;
                 }

                   .assignment-card:hover {
                     box-shadow: 0 5px 18px rgba(0, 0, 0, 0.08);
                   }

                 .assignment-header {
                   display: flex;
                   align-items: center;
                   justify-content: space-between;
                   padding: 14px 16px;
                   background: #f8fafc;
                   border-bottom: 1px solid #e5e7eb;
                 }

                 .assignment-title {
                   display: flex;
                   align-items: center;
                   gap: 10px;
                   font-size: 14px;
                   font-weight: 700;
                   color: #334155;
                 }

                   .assignment-title i {
                     font-size: 17px;
                   }

                 .assigned-card .assignment-title i {
                   color: #16a34a;
                 }

                 .available-card .assignment-title i {
                   color: #2563eb;
                 }

                 .assignment-badge {
                   font-size: 11px;
                   color: #64748b;
                   background: #e2e8f0;
                   padding: 5px 10px;
                   border-radius: 20px;
                 }

                 .assignment-content {
                   flex: 1;
                   min-height: 260px;
                   padding: 12px;
                 }

                 .assignment-footer {
                   display: flex;
                   justify-content: center;
                   align-items: center;
                   padding: 12px 16px;
                   background: #fafafa;
                   border-top: 1px solid #e5e7eb;
                 }

                   .assignment-footer sfn-button {
                     min-width: 125px;
                   }

                 @media (max-width: 991px) {
                   .assignment-card {
                     min-height: 350px;
                   }
                 }
                 
                
                 """);
return ts.ToString();   
                
        }
    }
}
