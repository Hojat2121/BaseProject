using P_DAL;
using P_Model;
using P_Service.GeneralService;
using SixLabors.Fonts.Tables.AdvancedTypographic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Stimulsoft.Report.Images.StiReportImages;

namespace P_Service.AOT.CodeGenerator.ClientSide_Generator.Angular.ComponentRegistry
{
    public class ComponentRegistry
    {
        private readonly RequestContext _request;
        public ComponentRegistry(RequestContext request)
        {
            DapperDALObj = new DapperDAL(request);
            GeneralToolsObj = new GeneralTools(request);
            _request = request;
        }
        DapperDAL DapperDALObj;
        GeneralTools GeneralToolsObj;



        public async Task<mdlResponse<List_SelectModel_Entity>> UpdateComponentRegistry(List_SelectModel_Entity entity, List<List_SelectModel_EntityField> entityFields)
        {
            string mainPath =
                @"G:\SafahanProject\Project2025\AOT2025";

            string registryPath =
                Path.Combine(
                    mainPath,
                    "P_UI",
                    "ClientApp",
                    "src",
                    "app",
                    "shared",
                    "components",
                    "sfn-tab-container",
                    "component-registry.ts"
                );


            //// اگر فایل وجود نداشت، کاری نکن
            //if (!File.Exists(registryPath))
            //    return null;

            string content =
                await File.ReadAllTextAsync(
                    registryPath,
                    Encoding.UTF8);

            // ---------------------------------------------------------
            // Names
            // ---------------------------------------------------------





            // مثال:
            // PolFormComponent
            string formComponentClass =
                $"{entity.EntityEnNameUpper}FormComponent";

            // مثال:
            // PolListComponent
            string listComponentClass =
                $"{entity.EntityEnNameUpper}ListComponent";




            // مثال:
            // ../../../features/security/pol/...
            string featurePath =
                $"../../../features/{entity.ModuleFolderNameLower}/" +
                $"{entity.EntityEnNameLower}/ui";

            // ---------------------------------------------------------
            // Form
            // ---------------------------------------------------------

            string formKey =
                $"'{entity.EntityEnNameLower}-form'";

            bool formExists =
                content.Contains(
                    formKey,
                    StringComparison.Ordinal);

            if (!formExists)
            {
                string formRegistry =
                    $"""

  , '{entity.EntityEnNameLower}-form': () =>
    import('{featurePath}/{entity.EntityEnNameLower}-form/{entity.EntityEnNameLower}-form.component')
      .then(m => m.{formComponentClass})
""";

                content =
                    InsertBeforeLastClosingBrace(
                        content,
                        formRegistry);
            }

            // ---------------------------------------------------------
            // List
            // ---------------------------------------------------------

            string listKey =
                $"'{entity.EntityEnNameLower}-list'";

            bool listExists =
                content.Contains(
                    listKey,
                    StringComparison.Ordinal);

            if (!listExists)
            {
                string listRegistry =
                    $"""

  , '{entity.EntityEnNameLower}-list': () =>
    import('{featurePath}/{entity.EntityEnNameLower}-list/{entity.EntityEnNameLower}-list.component')
      .then(m => m.{listComponentClass})
""";

                content =
                    InsertBeforeLastClosingBrace(
                        content,
                        listRegistry);
            }

            if (entity.IsLinkTable)
            {
                string append1ComponentClass =
          $"{entity.EntityEnNameUpper}ListAppend{entity.LinkEntity1EnNameUpper}Component";


                string append2ComponentClass =
                     $"{entity.EntityEnNameUpper}ListAppend{entity.LinkEntity2EnNameUpper}Component";


                // ---------------------------------------------------------
                // append1
                // ---------------------------------------------------------

                string append1Key =
                    $"'{entity.EntityEnNameLower}-list-append-{entity.LinkEntity1EnNameLower}'";

                bool append1Exists =
                    content.Contains(
                        append1Key,
                        StringComparison.Ordinal);

                if (!append1Exists)
                {
                    string append1Registry =
                        $"""

  , '{entity.EntityEnNameLower}-list-append-{entity.LinkEntity1EnNameLower}': () =>
    import('{featurePath}/{entity.EntityEnNameLower}-list-append-{entity.LinkEntity1EnNameLower}/{entity.EntityEnNameLower}-list-append-{entity.LinkEntity1EnNameLower}.component')
      .then(m => m.{append1ComponentClass})
""";

                    content =
                        InsertBeforeLastClosingBrace(
                            content,
                            append1Registry);
                }
                // ---------------------------------------------------------
                // append2
                // ---------------------------------------------------------

                string append2Key =
                    $"'{entity.EntityEnNameLower}-list-append-{entity.LinkEntity2EnNameLower}'";

                bool append2Exists =
                    content.Contains(
                        append2Key,
                        StringComparison.Ordinal);

                if (!append2Exists)
                {
                    string append2Registry =
                        $"""

  , '{entity.EntityEnNameLower}-list-append-{entity.LinkEntity2EnNameLower}': () =>
    import('{featurePath}/{entity.EntityEnNameLower}-list-append-{entity.LinkEntity2EnNameLower}/{entity.EntityEnNameLower}-list-append-{entity.LinkEntity2EnNameLower}.component')
      .then(m => m.{append2ComponentClass})
""";

                    content =
                        InsertBeforeLastClosingBrace(
                            content,
                            append2Registry);
                }

            }

            // ---------------------------------------------------------
            // Save
            // ---------------------------------------------------------

            await File.WriteAllTextAsync(
                registryPath,
                content,
                Encoding.UTF8);



            return new mdlResponse<List_SelectModel_Entity>()
            {
                ResultTypeCode = 0,
                SelectedList = new List<List_SelectModel_Entity>()
                 {
                 entity
                  }
            };
        }




        private string InsertBeforeLastClosingBrace(
    string content,
    string newContent)
        {
            int index =
                content.LastIndexOf('}');

            if (index < 0)
                return content;

            return
                content.Substring(0, index) +
                newContent +
                "\n" +
                content.Substring(index);
        }
    }
}
