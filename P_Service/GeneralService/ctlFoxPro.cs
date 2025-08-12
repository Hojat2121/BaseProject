using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Globalization;
using System.IO;
using System.Text;
//using dBASE.NET;
using Aronic.dBASE.NET;
using P_Model.wage.PersonnelMonthWorkDetail;
using P_Service.GeneralService.IranSystem;

//using dBASE.NET;
using SocialExplorer.IO.FastDBF;

namespace P_Service.GeneralService
{
    public class ctlFoxPro
    {



      

        public void DataSetIntoDBF(string fileName, DataSet dataSet)
        {
            string filePath = Directory.GetCurrentDirectory();
            ArrayList list = new ArrayList();

            if (File.Exists(filePath + fileName + ".dbf"))
            {
                File.Delete(filePath + fileName + ".dbf");
            }

            string createSql = "create table " + fileName + " (";

            foreach (DataColumn dc in dataSet.Tables[0].Columns)
            {
                string fieldName = dc.ColumnName;

                string type = dc.DataType.ToString();

                switch (type)
                {
                    case "System.String":
                        type = "varchar(100)";
                        break;

                    case "System.Boolean":
                        type = "varchar(10)";
                        break;

                    case "System.Int32":
                        type = "int";
                        break;

                    case "System.Double":
                        type = "Double";
                        break;

                    case "System.DateTime":
                        type = "TimeStamp";
                        break;
                }

                createSql = createSql + "[" + fieldName + "]" + " " + type + ",";

                list.Add(fieldName);
            }

            createSql = createSql.Substring(0, createSql.Length - 1) + ")";

            OleDbConnection con = new OleDbConnection(GetConnection(filePath, fileName));

            OleDbCommand cmd = new OleDbCommand();

            cmd.Connection = con;

            con.Open();

            cmd.CommandText = createSql;

            cmd.ExecuteNonQuery();

            foreach (DataRow row in dataSet.Tables[0].Rows)
            {
                string insertSql = "insert into " + fileName + " values(";

                for (int i = 0; i < list.Count; i++)
                {
                    insertSql = insertSql + "'" + ReplaceEscape(row[list[i].ToString()].ToString()) + "',";
                }

                insertSql = insertSql.Substring(0, insertSql.Length - 1) + ")";

                cmd.CommandText = insertSql;

                cmd.ExecuteNonQuery();
            }

            con.Close();
        }

        private static string GetConnection(string path, string fileName)
        {
            // return "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + "\\"+fileName+".dbf; Extended Properties=dBASE IV;";
            return "Provider = vfpoledb; Data Source = " + path + "\\" + fileName + "; Collating Sequence = machine;";

        }

        public static string ReplaceEscape(string str)
        {
            str = str.Replace("'", "''");
            return str;
        }

        internal byte[] CreatePersonelDBF(List<DSKWOR00> selectedList)
        {

            //string path = Directory.GetCurrentDirectory();
            //string jsonFilePath = path + "\\appsettings.json";

            if (File.Exists(Directory.GetCurrentDirectory()+ @"\wwwroot\assets\dbf\DSKWOR00.dbf"))
            {
                File.Delete(Directory.GetCurrentDirectory() + @"\wwwroot\assets\dbf\DSKWOR00.dbf");
            }
            File.Copy(Directory.GetCurrentDirectory()+@"\wwwroot\assets\dbf\DSKWOR.dbf", Directory.GetCurrentDirectory()+@"\wwwroot\assets\dbf\DSKWOR00.dbf");
            var odbf = new DbfFile(Encoding.GetEncoding("windows-1256"));

            odbf.Open(Directory.GetCurrentDirectory()+@"\wwwroot\assets\dbf\DSKWOR00.dbf", FileMode.Open);
            odbf.Header.Unlock();
            var orec = new SocialExplorer.IO.FastDBF.DbfRecord(odbf.Header);
            orec.AllowDecimalTruncate = true;
            orec.AllowIntegerTruncate = true;
            orec.AllowStringTurncate = true;
            foreach (var personnel in selectedList)
            {

                orec[0] = personnel.dsw_id; //  DbfColumn.DbfColumnType.Number, 20, 0)); // bigint(20) DEFAULT NULL,
                orec[1] = personnel.dsw_yy; //  DbfColumn.DbfColumnType.Number, 4, 0)); // tinyint(4) DEFAULT NULL,
                orec[2] = personnel.dsw_mm; //  DbfColumn.DbfColumnType.Number, 4, 0)); // tinyint(4) DEFAULT NULL,
                orec[3] = personnel.dsw_listno; //  DbfColumn.DbfColumnType.Character, 12, 0)); // varchar(12) DEFAULT NULL,
                orec[4] = personnel.dsw_id1; //  DbfColumn.DbfColumnType.Number, 11, 0)); // int(11) DEFAULT NULL,
                orec[5] = ConvertToIranSystem.ToIranSystem(personnel.dsw_fname); //  DbfColumn.DbfColumnType.Character, 25, 0)); // varchar(25) DEFAULT NULL,
                orec[6] = ConvertToIranSystem.ToIranSystem(personnel.dsw_lname); //  DbfColumn.DbfColumnType.Character, 25, 0)); // varchar(25) DEFAULT NULL,
                orec[7] = ConvertToIranSystem.ToIranSystem(personnel.dsw_dname); //  DbfColumn.DbfColumnType.Character, 20, 0)); // varchar(20) DEFAULT NULL,
                orec[8] = personnel.dsw_idno; //  DbfColumn.DbfColumnType.Character, 15, 0)); // varchar(15) DEFAULT NULL,
                orec[9] = ConvertToIranSystem.ToIranSystem(personnel.dsw_idplc); //  DbfColumn.DbfColumnType.Character, 30, 0)); // varchar(30) DEFAULT NULL,**********
                orec[10] = personnel.dsw_idate; //  DbfColumn.DbfColumnType.Character, 8, 0)); // varchar(8) DEFAULT NULL,
                orec[11] = personnel.dsw_bdate; //  DbfColumn.DbfColumnType.Character, 8, 0)); // varchar(8) DEFAULT NULL,
                orec[12] = ConvertToIranSystem.ToIranSystem(personnel.dsw_sex); //  DbfColumn.DbfColumnType.Character, 3, 0)); // varchar(3) DEFAULT NULL,*************
                orec[13] = ConvertToIranSystem.ToIranSystem(personnel.dsw_nat); //  DbfColumn.DbfColumnType.Character, 10, 0)); // varchar(10) DEFAULT NULL,,*************
                orec[14] = ConvertToIranSystem.ToIranSystem(personnel.dsw_ocp); //  DbfColumn.DbfColumnType.Character, 50, 0)); // varchar(50) DEFAULT NULL,,*************
                orec[15] = personnel.dsw_sdate; //  DbfColumn.DbfColumnType.Character, 8, 0)); // varchar(8) DEFAULT NULL,
                orec[16] = personnel.dsw_edate; //  DbfColumn.DbfColumnType.Character, 8, 0)); // varchar(8) DEFAULT NULL,
                orec[17] = personnel.dsw_dd; //  DbfColumn.DbfColumnType.Number, 4, 0)); // tinyint(4) DEFAULT NULL,
                orec[18] = personnel.dsw_rooz; //  DbfColumn.DbfColumnType.Number, 11, 0)); // int(11) DEFAULT NULL,
                orec[19] = personnel.dsw_mah; //  DbfColumn.DbfColumnType.Number, 11, 0)); // int(11) DEFAULT NULL,
                orec[20] = personnel.dsw_maz; //  DbfColumn.DbfColumnType.Number, 11, 0)); // int(11) DEFAULT NULL,
                orec[21] = personnel.dsw_mash; //  DbfColumn.DbfColumnType.Number, 11, 0)); // int(11) DEFAULT NULL,
                orec[22] = personnel.dsw_totl; //  DbfColumn.DbfColumnType.Number, 11, 0)); // int(11) DEFAULT NULL,
                orec[23] = personnel.dsw_bime; //  DbfColumn.DbfColumnType.Number, 11, 0)); // int(11) DEFAULT NULL,
                orec[24] = personnel.dsw_prate; //  DbfColumn.DbfColumnType.Number, 4, 0)); // tinyint(4) DEFAULT NULL,
                orec[25] = personnel.dsw_job; //  DbfColumn.DbfColumnType.Number, 9, 0)); // mediumint(9) DEFAULT NULL,
                orec[26] = personnel.per_natcod; //  DbfColumn.DbfColumnType.Number, 20, 0)); // bigint(20) DEFAULT
                orec[27] = personnel.dsw_inc; 
                orec[28] = personnel.dsw_spouse; 

               odbf.Write(orec, true);
            }
            odbf.Close();
            return File.ReadAllBytes(Directory.GetCurrentDirectory()+@"\wwwroot\assets\dbf\\DSKWOR00.dbf");
        }

        internal byte[] CreateTotalDBF(List<DSKKAR00> selectedList)
        {


            if (File.Exists(Directory.GetCurrentDirectory()+@"\wwwroot\assets\dbf\DSKKAR00.dbf"))
            {
                File.Delete(Directory.GetCurrentDirectory()+@"\wwwroot\assets\dbf\DSKKAR00.dbf");
            }
            File.Copy(Directory.GetCurrentDirectory()+@"\wwwroot\assets\dbf\DSKKAR.dbf", Directory.GetCurrentDirectory()+@"\wwwroot\assets\dbf\DSKKAR00.dbf");
            var odbf = new DbfFile(Encoding.GetEncoding("windows-1256"));

            odbf.Open(Directory.GetCurrentDirectory()+@"\wwwroot\assets\dbf\DSKKAR00.dbf", FileMode.Open);
            odbf.Header.Unlock();
            var orec = new SocialExplorer.IO.FastDBF.DbfRecord(odbf.Header);
            orec.AllowDecimalTruncate = true;
            orec.AllowIntegerTruncate = true;
            orec.AllowStringTurncate = true;

            foreach (var DSKKAR000obj in selectedList)
            {

                orec[0] = DSKKAR000obj.dsw_id;// ", DbfFieldType.General, 20))); // bigint(20) DEFAULT NULL,

                orec[1] = ConvertToIranSystem.ToIranSystem(DSKKAR000obj.dsk_name);
                orec[2] = ConvertToIranSystem.ToIranSystem(DSKKAR000obj.dsk_farm);
                orec[3] = ConvertToIranSystem.ToIranSystem(DSKKAR000obj.dsk_adrs);


                orec[4] = DSKKAR000obj.dsk_kind;
                orec[5] = DSKKAR000obj.dsk_yy;
                orec[6] = DSKKAR000obj.dsk_mm;

                orec[7] = DSKKAR000obj.dsk_listno;
                orec[8] = DSKKAR000obj.dsk_disc;


                orec[9] = DSKKAR000obj.dsk_num;
                orec[10] = DSKKAR000obj.dsk_tdd;
                orec[11] = DSKKAR000obj.dsk_trooz;
                orec[12] = DSKKAR000obj.dsk_tmah;
                orec[13] = DSKKAR000obj.dsk_tmaz;
                orec[14] = DSKKAR000obj.dsk_tmash;

                orec[15] = DSKKAR000obj.dsk_ttotl;
                orec[16] = DSKKAR000obj.dsk_tbime;
                orec[17] = DSKKAR000obj.dsk_tkoso;
                orec[18] = DSKKAR000obj.dsk_bic;


                orec[19] = DSKKAR000obj.dsk_rate;
                orec[20] = DSKKAR000obj.dsk_prate;
                orec[21] = DSKKAR000obj.dsk_bimh;
                orec[22] = DSKKAR000obj.mon_pym;

                orec[23] = DSKKAR000obj.dsk_inc;
                orec[24] = DSKKAR000obj.dsk_spouse;


                odbf.Write(orec, true);
            }
            odbf.Close();
            return File.ReadAllBytes(Directory.GetCurrentDirectory()+@"\wwwroot\assets\dbf\DSKKAR00.dbf");
        }




        public static void ReadDBF(string filename, DataTable table)
        {
            using (FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.ReadWrite))
            {
                byte[] buffer = new byte[4]; // Кол-во записей: 4 байтa, начиная с 5-го
                fs.Position = 4;
                fs.Read(buffer, 0, buffer.Length);

                int RowsCount = buffer[0] +
                    (buffer[1] * 0x100) +
                    (buffer[2] * 0x10000) +
                    (buffer[3] * 0x1000000);

                buffer = new byte[2]; // Кол-во полей: 2 байтa, начиная с 9-го
                fs.Position = 8;
                fs.Read(buffer, 0, buffer.Length);

                int FieldCount = (((buffer[0] + (buffer[1] * 0x100)) - 1) / 32) - 1;

                string[] FieldName = new string[FieldCount]; // Массив названий полей
                string[] FieldType = new string[FieldCount]; // Массив типов полей

                byte[] FieldSize = new byte[FieldCount]; // Массив размеров полей
                byte[] FieldDigs = new byte[FieldCount]; // Массив размеров дробной части

                buffer = new byte[32 * FieldCount]; // Описание полей: 32 байтa * кол-во, начиная с 33-го
                fs.Position = 32;
                fs.Read(buffer, 0, buffer.Length);
                int FieldsLength = 0;

                // Типы полей DBF
                Type typeC = Type.GetType("System.String");
                Type typeL = Type.GetType("System.Boolean");
                Type typeD = Type.GetType("System.DateTime");
                Type typeN0 = Type.GetType("System.Int32");
                Type typeN = Type.GetType("System.Decimal");
                Type typeF = Type.GetType("System.Double");

                for (int col = 0; col < FieldCount; col++)
                {
                    // Заголовки
                    FieldName[col] = Encoding.Default
                        .GetString(buffer, col * 32, 10)
                        .TrimEnd(new char[] { (char)0x00 });
                    FieldType[col] = "" + (char)buffer[col * 32 + 11];
                    FieldSize[col] = buffer[col * 32 + 16];
                    FieldDigs[col] = buffer[col * 32 + 17];

                    FieldsLength += FieldSize[col];

                    // Создаю колонки
                    Type type;
                    switch (FieldType[col])
                    {
                        case "C":
                            type = typeC;
                            break;

                        case "L":
                            type = typeL;
                            break;

                        case "D":
                            type = typeD;
                            break;

                        case "N":
                            type = FieldDigs[col] == 0 ? typeN0 : typeN;
                            break;

                        case "F":
                            type = typeF;
                            break;

                        default:
                            throw new Exception("Неизвестный тип поля DBF");
                    }
                    table.Columns.Add(FieldName[col], type);
                }
                fs.ReadByte(); // Пропускаю разделитель схемы и данных

                DateTimeFormatInfo dfi = new CultureInfo("en-US", false).DateTimeFormat;
                NumberFormatInfo nfi = new CultureInfo("en-US", false).NumberFormat;

                buffer = new byte[FieldsLength];
                table.BeginLoadData();

                for (int row = 0; row < RowsCount; row++)
                {
                    fs.ReadByte(); // Пропускаю стартовый байт элемента данных
                    fs.Read(buffer, 0, buffer.Length);
                    DataRow R = table.NewRow();
                    int Index = 0;

                    for (int col = 0; col < FieldCount; col++)
                    {
                        string value = Encoding.GetEncoding(866)
                            .GetString(buffer, Index, FieldSize[col])
                            .TrimEnd(new char[] { (char)0x00 })
                            .TrimEnd(new char[] { (char)0x20 });

                        Index += FieldSize[col];

                        if (string.IsNullOrEmpty(value))
                        {
                            R[col] = DBNull.Value;
                        }
                        else
                        {
                            switch (FieldType[col])
                            {
                                case "L":
                                    R[col] = value.Equals("T"); // ? true : false;
                                    break;

                                case "D":
                                    R[col] = DateTime.ParseExact(value, "yyyyMMdd", dfi);
                                    break;

                                case "N":
                                    if (FieldDigs[col] == 0)
                                    {
                                        R[col] = int.Parse(value, nfi);
                                    }
                                    else
                                    {
                                        R[col] = decimal.Parse(value, nfi);
                                    }
                                    break;

                                case "F":
                                    R[col] = double.Parse(value, nfi);
                                    break;

                                default:
                                    R[col] = value;
                                    break;
                            }
                        }
                    }
                    table.Rows.Add(R);
                    //Application.DoEvents();
                }
                table.EndLoadData();
                fs.Close();
            }
        }

    }
}
