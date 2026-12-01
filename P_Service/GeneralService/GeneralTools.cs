using P_Model;
using P_Service.Security.CallActionLog;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace P_Service.GeneralService
{
    public class GeneralTools
    {

        private readonly RequestContext _request;
        public GeneralTools(RequestContext request)
        {
            _request = request;
        }

        public string ToCamelCase(string? value)
        {
            if (string.IsNullOrEmpty(value))
                return value;

            return char.ToLowerInvariant(value[0]) + value.Substring(1);
        }

        public string ToPascalCase(string? value)
        {
            if (string.IsNullOrEmpty(value))
                return value;

            return char.ToUpperInvariant(value[0]) + value.Substring(1);
        }

        //public string ToKebabCase(string? value)
        //{
        //    if (string.IsNullOrEmpty(value))
        //        return value;

        //    var result = new StringBuilder();

        //    for (int i = 0; i < value.Length; i++)
        //    {
        //        char c = value[i];

        //        if (char.IsUpper(c) && i > 0)
        //            result.Append('-');

        //        result.Append(char.ToLowerInvariant(c));
        //    }

        //    return result.ToString();
        //}

        public DataTable ConvertToTable<T>(List<T> selectedList, string tableName)
        {
            //DataTable ProjectSettingObj = new DataTable();
            //using (var reader = ObjectReader.Create(selectedList))
            //{
            //    ProjectSettingObj.Load(reader);
            //}
            //ProjectSettingObj.TableName = tableName;
            //return ProjectSettingObj;
            PropertyDescriptorCollection properties =
       TypeDescriptor.GetProperties(typeof(T));
            DataTable table = new DataTable();
            foreach (PropertyDescriptor prop in properties)
                table.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
            foreach (T item in selectedList)
            {
                DataRow row = table.NewRow();
                foreach (PropertyDescriptor prop in properties)
                    row[prop.Name] = prop.GetValue(item) ?? DBNull.Value;
                table.Rows.Add(row);
            }
            table.TableName = tableName;
            if (selectedList.Count == 0)
                table.Rows.Add(table.NewRow());
            return table;
        }

        public byte[] ConvertStreamToByteArr(Stream input)
        {
            byte[] buffer = new byte[16 * 1024];
            using (MemoryStream ms = new MemoryStream())
            {
                int read;
                while ((read = input.Read(buffer, 0, buffer.Length)) > 0)
                {
                    ms.Write(buffer, 0, read);
                }
                return ms.ToArray();
            }
        }


        public string GetPersianDateTime()
        {
            PersianCalendar pc = new PersianCalendar();
            return pc.GetYear(DateTime.Now) + "/" + ConvertTo2Space(pc.GetMonth(DateTime.Now)) + "/" + ConvertTo2Space(pc.GetDayOfMonth(DateTime.Now))
               + " " + ConvertTo2Space(DateTime.Now.Hour) + ":" + ConvertTo2Space(DateTime.Now.Minute) + ":" + ConvertTo2Space(DateTime.Now.Second)
               ;
        }




        public string GetPersianDateTimeNumberOnly()
        {
            PersianCalendar pc = new PersianCalendar();
            return pc.GetYear(DateTime.Now) + ConvertTo2Space(pc.GetMonth(DateTime.Now)) + ConvertTo2Space(pc.GetDayOfMonth(DateTime.Now))
                + ConvertTo2Space(DateTime.Now.Hour) + ConvertTo2Space(DateTime.Now.Minute) + ConvertTo2Space(DateTime.Now.Second) + DateTime.Now.Millisecond;
            ;
        }

        public string GetPersianDateByAddedDays(Int32 addedDays)
        {



            string ReturnVal = "";
            DateTime dateTime = DateTime.UtcNow.Date;
            DateTime FinalDate = dateTime.AddDays(addedDays);
            ReturnVal = ConvertMiladiToShamsi(FinalDate);
            return ReturnVal;
        }


        public DateTime ConvertShamsiToMiladi(string ShamsiDate)
        {
            Int32 DayNumber = Convert.ToInt32(ShamsiDate.Substring(8, 2));
            Int32 NewDayNumber = DayNumber;
            if (DayNumber > 28)
            {
                NewDayNumber = 28;
            }

            PersianCalendar pc = new PersianCalendar();
            DateTime dt = new DateTime(Convert.ToInt32(ShamsiDate.Substring(0, 4)), Convert.ToInt32(ShamsiDate.Substring(5, 2)), NewDayNumber, pc);
            dt.AddDays(DayNumber- NewDayNumber);
            return dt;
        }

        public DateTime ConvertShamsiOnlyNumberToMiladi(string ShamsiDate)
        {
            Int32 DayNumber = Convert.ToInt32(ShamsiDate.Substring(6, 2));
            Int32 NewDayNumber = DayNumber ;
            if(DayNumber>28)
            {
                NewDayNumber = 28;
            }


            PersianCalendar pc = new PersianCalendar();
            DateTime dt = new DateTime(Convert.ToInt32(ShamsiDate.Substring(0, 4)), Convert.ToInt32(ShamsiDate.Substring(4, 2)), NewDayNumber, pc);
            dt.AddDays(DayNumber- NewDayNumber);
            return dt;
        }


        public string ConvertMiladiToShamsi(DateTime? miladiDate2)
        {


            DateTime miladiDate;

            if (miladiDate2 == null)
                return "";
            else
                miladiDate = miladiDate2 ?? DateTime.Now;
            PersianCalendar persianDate = new PersianCalendar();
            return $"{persianDate.GetYear(miladiDate)}/{persianDate.GetMonth(miladiDate).ToString("00")}/{persianDate.GetDayOfMonth(miladiDate).ToString("00")}";
        }

        public string GetPersianDate()
        {
            PersianCalendar pc = new PersianCalendar();
            return pc.GetYear(DateTime.Now) + "/" + ConvertTo2Space(pc.GetMonth(DateTime.Now)) + "/" + ConvertTo2Space(pc.GetDayOfMonth(DateTime.Now));
        }

        public string GetPersianTime()
        {
            return ConvertTo2Space(DateTime.Now.Hour) + ":" + ConvertTo2Space(DateTime.Now.Minute) + ":" + ConvertTo2Space(DateTime.Now.Second);
        }

        private string ConvertTo2Space(int number)
        {
            if (number.ToString().Length >= 2)
                return number.ToString();
            else
                return "0" + number.ToString();
        }

        internal string[] GetDateFilter(string mainQuery2)
        {
            string[] RetyrnVal = new string[2];
            Int32 StartDateIndex = mainQuery2.IndexOf("@Date");

            if (StartDateIndex == -1)
            {
                RetyrnVal[0] = "-1";
                RetyrnVal[1] = "-1";
            }
            else
            {
                string Part2 = mainQuery2.Substring(StartDateIndex + 1);
                Int32 EndDateIndex = Part2.IndexOf("@");

                RetyrnVal[0] = "@" + Part2.Substring(0, EndDateIndex) + "@";
                RetyrnVal[1] = RetyrnVal[0].Substring(5, RetyrnVal[0].Length - 6);
            }

            return RetyrnVal;
        }


        public string Encrypt(string clearText, string EncryptionKey)
        {
            byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(clearBytes, 0, clearBytes.Length);
                        cs.Close();
                    }
                    clearText = Convert.ToBase64String(ms.ToArray());
                }
            }
            return clearText;
        }
        public string Decrypt(string cipherText, string EncryptionKey)
        {
            cipherText = cipherText.Replace(" ", "+");
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(cipherBytes, 0, cipherBytes.Length);
                        cs.Close();
                    }
                    cipherText = Encoding.Unicode.GetString(ms.ToArray());
                }
            }
            return cipherText;
        }

        public void WriteToLogTable(string writeText)
        {
            new CallActionLogService(_request).InsertCallActionLogAsync(new Insert_ParametersModel_CallActionLog()
            {
                CallActionLogName = writeText
                ,
                CurrentUserRecordID = Guid.Parse("26a21e90-f409-42fb-a2b3-da192d854a6e")
                ,
                RequestJson = ""
                ,
                ResponseJson = ""
                ,
                TableEnName = "FileLog"
                ,
                IsActive = true

            });
        }

        public void WriteToLogTable(string title, object writeObject)
        {
            string writeText = JsonSerializer.Serialize(writeObject);
            new CallActionLogService(_request).InsertCallActionLogAsync(new Insert_ParametersModel_CallActionLog()
            {
                CallActionLogName = title
                ,
                CurrentUserRecordID = Guid.Parse("26a21e90-f409-42fb-a2b3-da192d854a6e")
                ,
                RequestJson = ""
                ,
                ResponseJson = writeText
                ,
                TableEnName = "FileLog"
                ,
                IsActive = true

            });
        }

        internal async Task<string> GetProjectPath()
        {
            return (await new SettingService(_request).ListSettingAsync(new List_ParametersModel_Setting() { IsAdmin = true })).SelectedList[0].ProjectFolder;
        }
    }



    public static class Reflection
    {
        /// <summary>
        /// Extension for 'Object' that copies the properties to a destination object.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="destination">The destination.</param>
        public static void CopyProperties(this object source, object destination)
        {
            // If any this null throw an exception
            if (source == null || destination == null)
                throw new Exception("Source or/and Destination Objects are null");
            // Getting the Types of the objects
            Type typeDest = destination.GetType();
            Type typeSrc = source.GetType();

            // Iterate the Properties of the source instance and  
            // populate them from their desination counterparts  
            PropertyInfo[] srcProps = typeSrc.GetProperties();
            foreach (PropertyInfo srcProp in srcProps)
            {
                if (!srcProp.CanRead)
                {
                    continue;
                }
                PropertyInfo targetProperty = typeDest.GetProperty(srcProp.Name);
                if (targetProperty == null)
                {
                    continue;
                }
                if (!targetProperty.CanWrite)
                {
                    continue;
                }
                if (targetProperty.GetSetMethod(true) != null && targetProperty.GetSetMethod(true).IsPrivate)
                {
                    continue;
                }
                if ((targetProperty.GetSetMethod().Attributes & MethodAttributes.Static) != 0)
                {
                    continue;
                }
                if (!targetProperty.PropertyType.IsAssignableFrom(srcProp.PropertyType))
                {
                    continue;
                }
                // Passed all tests, lets set the value
                targetProperty.SetValue(destination, srcProp.GetValue(source, null), null);
            }
        }
    }
}
