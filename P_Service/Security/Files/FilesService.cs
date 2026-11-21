using  P_Model;
using P_DAL;
using System.Drawing;
using P_Service.GeneralService;
using System.Drawing.Imaging;

namespace P_Service //
{
    public class FilesService
    {
        private readonly RequestContext? _request;
        public FilesService(RequestContext request)
        {
            DapperDALObj = new DapperDAL(request);
            _request = request;
            GeneralToolsObj = new GeneralTools(request);
        }
        DapperDAL DapperDALObj;
        GeneralTools GeneralToolsObj;




        public async Task<mdlResponse<List_SelectModel_Files>> ListFiles(List_ParametersModel_Files list_ParametersModel_Files)
        {
            list_ParametersModel_Files.ElementType = Enums_ElementType.grid.ToString();
            mdlResponse<List_SelectModel_Files> mdlResponseObj = new mdlResponse<List_SelectModel_Files>();
            try
            {
                mdlResponseObj = await DapperDALObj.SelectAsync<List_ParametersModel_Files, List_SelectModel_Files>(list_ParametersModel_Files, "[sec].SP_Files_List");
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return mdlResponseObj;
        }


        public async Task<mdlResponse<List_SelectModel_Files>> ListDownloadFiles(List_ParametersModel_Files list_ParametersModel_Files)
        {
            list_ParametersModel_Files.ElementType = Enums_ElementType.download.ToString();
            mdlResponse<List_SelectModel_Files> mdlResponseObj = new mdlResponse<List_SelectModel_Files>();
            try
            {
                mdlResponseObj = await DapperDALObj.SelectAsync<List_ParametersModel_Files, List_SelectModel_Files>(list_ParametersModel_Files, "[sec].SP_Files_List");
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return mdlResponseObj;
        }

        public async Task<mdlResponse<List_SelectModel_Files>> ListFilesForComboBox(List_ParametersModel_Files list_ParametersModel_Files)
        {
            list_ParametersModel_Files.ElementType = Enums_ElementType.selectBox.ToString();
            mdlResponse<List_SelectModel_Files> mdlResponseObj = new mdlResponse<List_SelectModel_Files>();
            try
            {
                mdlResponseObj = await DapperDALObj.SelectAsync<List_ParametersModel_Files, List_SelectModel_Files>(list_ParametersModel_Files, "[sec].SP_Files_List");
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return mdlResponseObj;
        }


        public async Task<mdlResponse<List_SelectModel_Files>> InsertFiles(Insert_ParametersModel_Files insert_ParametersModel_Files)
        {
            mdlResponse<List_SelectModel_Files> mdlResponseObj = new mdlResponse<List_SelectModel_Files>();
            try
            {
                //insert_ParametersModel_Files.SystemFile = new Byte?[0];
                //if (insert_ParametersModel_Files.SystemFileBase64 != null)
                //{
                //    insert_ParametersModel_Files.SystemFile = Convert.FromBase64String(insert_ParametersModel_Files.SystemFileBase64);
                //    Image image;
                //    using (MemoryStream ms = new MemoryStream(bytes))
                //    {
                //        image = Image.FromStream(ms);
                //    }
                //}

                //insert_ParametersModel_Files.SystemFile = Convert.FromBase64String(insert_ParametersModel_Files.SystemFileBase64) as Byte?[];
                if (insert_ParametersModel_Files.SystemFileBase64 != null && insert_ParametersModel_Files.SystemFile == null)
                    insert_ParametersModel_Files.SystemFile = Convert.FromBase64String(insert_ParametersModel_Files.SystemFileBase64);

                //if ()
                //    insert_ParametersModel_Files.SystemFile = null;

                //if (insert_ParametersModel_Files.SystemFileBase64 != null && insert_ParametersModel_Files.FullFileTypeName.IndexOf("image") != -1)
                //{
                //    byte[] SmallImage = GetSmallImage(insert_ParametersModel_Files.SystemFile, 500, 500);
                //    insert_ParametersModel_Files.SmallSystemFileBase64 = Convert.ToBase64String(SmallImage);
                //}
                PrepareFile(insert_ParametersModel_Files);


                mdlResponseObj = await DapperDALObj.InsertAsync<Insert_ParametersModel_Files, List_SelectModel_Files>(insert_ParametersModel_Files, "[sec].SP_Files_Save");

               // File.WriteAllBytes(@"d:\Foo.txt"+ insert_ParametersModel_Files., insert_ParametersModel_Files.SystemFile);

            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add("__ Service Layer __");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return mdlResponseObj;
        }

        private void PrepareFile(Insert_ParametersModel_Files model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            // تبدیل Base64 به byte[]
            if (!string.IsNullOrWhiteSpace(model.SystemFileBase64))
            {
                string base64 = model.SystemFileBase64;

                // حذف Data URI در صورت وجود
                int commaIndex = base64.IndexOf(',');

                if (base64.StartsWith("data:", StringComparison.OrdinalIgnoreCase)
                    && commaIndex >= 0)
                {
                    base64 = base64.Substring(commaIndex + 1);
                }

                model.SystemFile = Convert.FromBase64String(base64);
            }

            if (model.SystemFile == null || model.SystemFile.Length == 0)
                return;

            model.Size = model.SystemFile.Length;

            // تشخیص تصویر
            bool isImage =
                (!string.IsNullOrWhiteSpace(model.FullFileTypeName) &&
                 model.FullFileTypeName.StartsWith(
                     "image/", StringComparison.OrdinalIgnoreCase))
                ||
                (!string.IsNullOrWhiteSpace(model.FileTypeEnName) &&
                 new[] { "JPG", "JPEG", "PNG", "GIF", "BMP", "WEBP" }
                     .Contains(model.FileTypeEnName.ToUpperInvariant()));

            if (!isImage)
            {
                model.SmallSystemFileBase64 = null;
                return;
            }

            // تولید Thumbnail
            byte[] smallImage = GetSmallImage(model.SystemFile, 500, 500);

            model.SmallSystemFileBase64 = smallImage != null
                ? Convert.ToBase64String(smallImage)
                : null;
        }


        private byte[] GetSmallImage(byte[] imageBytes, int maxWidth, int maxHeight)
        {
            if (imageBytes == null || imageBytes.Length == 0)
                return null;

            using (var stream = new MemoryStream(imageBytes))
            using (var sourceImage = Image.FromStream(stream))
            {
                double ratio = Math.Min(
                    (double)maxWidth / sourceImage.Width,
                    (double)maxHeight / sourceImage.Height
                );

                // جلوگیری از بزرگ‌کردن تصویرهای کوچک
                ratio = Math.Min(ratio, 1.0);

                int width = Math.Max(1, (int)(sourceImage.Width * ratio));
                int height = Math.Max(1, (int)(sourceImage.Height * ratio));

                using (var thumbnail = new Bitmap(width, height))
                using (var graphics = Graphics.FromImage(thumbnail))
                using (var outputStream = new MemoryStream())
                {
                    graphics.InterpolationMode =
                        System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

                    graphics.SmoothingMode =
                        System.Drawing.Drawing2D.SmoothingMode.HighQuality;

                    graphics.PixelOffsetMode =
                        System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

                    graphics.DrawImage(sourceImage, 0, 0, width, height);

                    thumbnail.Save(outputStream, ImageFormat.Jpeg);

                    // خروجی مستقیم byte[]
                    return outputStream.ToArray();
                }
            }
        }




        private byte[] CreateBytesFromBitmap(Bitmap newBitmap)
        {
            using (var stream = new MemoryStream())
            {
                newBitmap.Save(stream, System.Drawing.Imaging.ImageFormat.Jpeg);
                return stream.ToArray();
            }
        }

        private Bitmap CreateBitmapFromBytes(byte[] imageBytes)
        {
            Bitmap bmp;
            using (var ms = new MemoryStream(imageBytes))
            {
                bmp = new Bitmap(ms);
            }
            return bmp;
        }

        public async Task<mdlResponse<List_SelectModel_Files>> UpdateFiles(Insert_ParametersModel_Files update_ParametersModel_Files)
        {
            mdlResponse<List_SelectModel_Files> mdlResponseObj = new mdlResponse<List_SelectModel_Files>();
            try
            {



                if (update_ParametersModel_Files.SystemFileBase64 != null && update_ParametersModel_Files.SystemFile == null)
                    update_ParametersModel_Files.SystemFile = Convert.FromBase64String(update_ParametersModel_Files.SystemFileBase64);

                if (update_ParametersModel_Files.SystemFileBase64 != null && update_ParametersModel_Files.FullFileTypeName.IndexOf("image") != -1)
                {
                    byte[] SmallImage = GetSmallImage(update_ParametersModel_Files.SystemFile, 500, 500);
                    update_ParametersModel_Files.SmallSystemFileBase64 = Convert.ToBase64String(SmallImage);
                }
                PrepareFile(update_ParametersModel_Files);
                mdlResponseObj = await DapperDALObj.UpdateAsync<Insert_ParametersModel_Files, List_SelectModel_Files>(update_ParametersModel_Files, "[sec].SP_Files_Save");
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return mdlResponseObj;
        }


        public async Task<mdlResponse<List_SelectModel_Files>> DeleteFiles(mdlEntityMultiRecordID delete_ParametersModel_Files)
        {
            mdlResponse<List_SelectModel_Files> mdlResponseObj = new mdlResponse<List_SelectModel_Files>();
            try
            {
                mdlResponseObj = await DapperDALObj.DeleteAsync<mdlEntityMultiRecordID, List_SelectModel_Files>(delete_ParametersModel_Files, "[sec].SP_Files_Delete");
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return mdlResponseObj;
        }

    }
}

