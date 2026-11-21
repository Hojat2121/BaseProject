
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using P_Model;
using P_Service; //;
using System.Threading.Tasks;

namespace ProjectApi.Controllers
{
    [Route("api/Security/[controller]/[action]")]
    [EnableCors("CorsPolicy")]
    [ApiController]

    public class FilesController : ControllerBase
    {
        private readonly RequestContext _request;

        public FilesController(RequestContext request)
        {
            _request = request;
        }


        [HttpPost]
        [AuthorizationMetadata("نمایش لیست فایل ها برای فرم ها", Enums_ActionType.GridSelect)]
        public async Task<mdlResponse<List_SelectModel_Files>> ListFiles([FromBody] List_ParametersModel_Files list_ParametersModel_Files)
        {
            return await new FilesService(_request).ListFiles(list_ParametersModel_Files);
        }

        [HttpPost]
        [AuthorizationMetadata("نمایش نام فایل ها برای انتخابگرها", Enums_ActionType.ComboSelect)]
        public async Task<mdlResponse<List_SelectModel_Files>> ListFilesForComboBox([FromBody] List_ParametersModel_Files list_ParametersModel_Files)
        {
            return await new FilesService(_request).ListFilesForComboBox(list_ParametersModel_Files);
        }
        [HttpPost]
        [AuthorizationMetadata("ثبت فایل جدید", Enums_ActionType.Insert, true)]
        public async Task<mdlResponse<List_SelectModel_Files>> InsertFiles([FromBody] Insert_ParametersModel_Files insert_ParametersModel_Files)
        {
            return await new FilesService(_request).InsertFiles(insert_ParametersModel_Files);
        }
        [HttpPost]
        [AuthorizationMetadata("ویرایش فایل ", Enums_ActionType.Update)]
        public async Task<mdlResponse<List_SelectModel_Files>> UpdateFiles([FromBody] Insert_ParametersModel_Files update_ParametersModel_Files)
        {
            return await new FilesService(_request).UpdateFiles(update_ParametersModel_Files);
        }
        [HttpPost]
        [AuthorizationMetadata("حذف فایل ", Enums_ActionType.Delete)]
        public async Task<mdlResponse<List_SelectModel_Files>> DeleteFiles([FromBody] mdlEntityMultiRecordID delete_ParametersModel_Files)
        {
            return await new FilesService(_request).DeleteFiles(delete_ParametersModel_Files);
        }

        // Use this annotation attribute to create as a api service(but not as a general mvc controller action with HttpGet attribute )  
        [HttpPost]
        [AuthorizationMetadata("دانلود فایل ", Enums_ActionType.DownloadFile)]
        public async Task<ActionResult> DownloadFiles(
            [FromBody] List_ParametersModel_Files list_ParametersModel_Files)
        {
            try
            {
                if (list_ParametersModel_Files == null)
                {
                    return BadRequest("اطلاعات درخواست معتبر نیست.");
                }

                var parameters = new List_ParametersModel_Files
                {
                    RecordID = list_ParametersModel_Files.RecordID,
                    BaseTableRecordID = list_ParametersModel_Files.BaseTableRecordID,
                    BaseTableName = list_ParametersModel_Files.BaseTableName,
                    CurrentUserRecordID = list_ParametersModel_Files.CurrentUserRecordID
                };

                var result =await new FilesService(_request)
                    .ListDownloadFiles(parameters)
                    ;





                var selectedFiles = result?.SelectedList;

                if (selectedFiles == null || selectedFiles.Count == 0)
                {
                    return NotFound("فایل موردنظر پیدا نشد.");
                }

                if (selectedFiles.Count != 1)
                {
                    return BadRequest("برای دانلود باید دقیقاً یک فایل انتخاب شود.");
                }

                var selectedFile = selectedFiles[0];

                if (selectedFile.SystemFile == null ||
                    selectedFile.SystemFile.Length == 0)
                {
                    return BadRequest("محتوای فایل خالی است.");
                }

                var contentType =
                    string.IsNullOrWhiteSpace(selectedFile.FullFileTypeName)
                        ? "application/octet-stream"
                        : selectedFile.FullFileTypeName;

                var extension = selectedFile.FileTypeEnName?
                    .Trim()
                    .TrimStart('.');

                var fileName = selectedFile.FilesName;

                if (string.IsNullOrWhiteSpace(fileName))
                {
                    fileName = selectedFile.RecordID.ToString();
                }

                if (!string.IsNullOrWhiteSpace(extension) &&
                    !Path.HasExtension(fileName))
                {
                    fileName += "." + extension;
                }

                // ثبت اطلاعات برای بررسی
                System.Diagnostics.Debug.WriteLine(
                    $"RecordID: {selectedFile.RecordID}");

                System.Diagnostics.Debug.WriteLine(
                    $"File Size: {selectedFile.SystemFile.Length}");

                System.Diagnostics.Debug.WriteLine(
                    $"Content Type: {contentType}");

                System.Diagnostics.Debug.WriteLine(
                    $"File Name: {fileName}");

                Response.Headers.CacheControl = "no-store";

                return File(
                    selectedFile.SystemFile,
                    contentType,
                    fileName
                );
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "خطا در دانلود فایل."
                );
            }
        }




        [HttpPost]
        [AuthorizationMetadata("نمایش تصویر در گالری", Enums_ActionType.DownloadFile)]
        public async Task<IActionResult> GetFileContent(
            [FromBody] List_ParametersModel_Files parameters)
        {
            if (parameters == null || parameters.RecordID == null)
                return BadRequest("شناسه فایل معتبر نیست.");

            try
            {
                var result = await new FilesService(_request)
                    .ListDownloadFiles(parameters);

                if (result?.SelectedList == null ||
                    result.SelectedList.Count != 1)
                {
                    return NotFound();
                }

                var file = result.SelectedList[0];

                if (file.SystemFile == null ||
                    file.SystemFile.Length == 0)
                {
                    return NotFound();
                }

                string contentType =
                    string.IsNullOrWhiteSpace(file.FullFileTypeName)
                        ? "application/octet-stream"
                        : file.FullFileTypeName;

                if (!contentType.StartsWith("image/",
                    StringComparison.OrdinalIgnoreCase))
                {
                    return BadRequest("این فایل تصویر نیست.");
                }

                Response.Headers.CacheControl = "private, no-store";

                return File(file.SystemFile, contentType);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                return StatusCode(500, "خطا در دریافت تصویر.");
            }
        }


    }
}
