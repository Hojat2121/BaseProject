using P_Model.wage.PersonnelMonthWorkDetail;
using P_Service.GeneralService.IranSystem;
using SocialExplorer.IO.FastDBF;
using System.Text;

namespace P_Service.GeneralService
{
    public class TestDbfLib
    {
        //https://github.com/alexxonline/FastDBF/blob/master/TestDbfLib/Program.cs

        public void TestWriteNewDbf(List<DSKWOR00> selectedList)
        {
            //var odbf = new DbfFile(Encoding.GetEncoding(1252));
            var odbf = new DbfFile(Encoding.GetEncoding("windows-1256"));
            //var odbf = new DbfFile();
            odbf.Open(Path.Combine("d:\\", "UTF82.dbf"), FileMode.Create);


            odbf.Header.AddColumn(new DbfColumn("dsw_id", DbfColumn.DbfColumnType.Character, 10, 0)); // bigint(20) DEFAULT NULL,0
            odbf.Header.AddColumn(new DbfColumn("dsw_yy", DbfColumn.DbfColumnType.Number, 2, 0)); // tinyint(4) DEFAULT NULL,1
            odbf.Header.AddColumn(new DbfColumn("dsw_mm", DbfColumn.DbfColumnType.Number, 2, 0)); // tinyint(4) DEFAULT NULL,2
            odbf.Header.AddColumn(new DbfColumn("dsw_listno", DbfColumn.DbfColumnType.Character, 12, 0)); // varchar(12) DEFAULT NULL,3
            odbf.Header.AddColumn(new DbfColumn("dsw_id1", DbfColumn.DbfColumnType.Number, 11, 0)); // int(11) DEFAULT NULL,4
            odbf.Header.AddColumn(new DbfColumn("dsw_fname", DbfColumn.DbfColumnType.Character, 25, 0)); // varchar(25) DEFAULT NULL,5
            odbf.Header.AddColumn(new DbfColumn("dsw_lname", DbfColumn.DbfColumnType.Character, 25, 0)); // varchar(25) DEFAULT NULL,5
            odbf.Header.AddColumn(new DbfColumn("dsw_dname", DbfColumn.DbfColumnType.Character, 20, 0)); // varchar(20) DEFAULT NULL,6
            odbf.Header.AddColumn(new DbfColumn("dsw_idno", DbfColumn.DbfColumnType.Character, 15, 0)); // varchar(15) DEFAULT NULL,7
            odbf.Header.AddColumn(new DbfColumn("dsw_idplc", DbfColumn.DbfColumnType.Character, 30, 0)); // varchar(30) DEFAULT NULL,8
            odbf.Header.AddColumn(new DbfColumn("dsw_idate", DbfColumn.DbfColumnType.Character, 8, 0)); // varchar(8) DEFAULT NULL,9
            odbf.Header.AddColumn(new DbfColumn("dsw_bdate", DbfColumn.DbfColumnType.Character, 8, 0)); // varchar(8) DEFAULT NULL,10
            odbf.Header.AddColumn(new DbfColumn("dsw_sex", DbfColumn.DbfColumnType.Character, 3, 0)); // varchar(3) DEFAULT NULL,11
            odbf.Header.AddColumn(new DbfColumn("dsw_nat", DbfColumn.DbfColumnType.Character, 10, 0)); // varchar(10) DEFAULT NULL,12
            odbf.Header.AddColumn(new DbfColumn("dsw_ocp", DbfColumn.DbfColumnType.Character, 50, 0)); // varchar(50) DEFAULT NULL,13
            odbf.Header.AddColumn(new DbfColumn("dsw_sdate", DbfColumn.DbfColumnType.Character, 8, 0)); // varchar(8) DEFAULT NULL,14
            odbf.Header.AddColumn(new DbfColumn("dsw_edate", DbfColumn.DbfColumnType.Character, 8, 0)); // varchar(8) DEFAULT NULL,15
            odbf.Header.AddColumn(new DbfColumn("dsw_dd", DbfColumn.DbfColumnType.Number, 4, 0)); // tinyint(4) DEFAULT NULL,16
            odbf.Header.AddColumn(new DbfColumn("dsw_rooz", DbfColumn.DbfColumnType.Number, 11, 0)); // int(11) DEFAULT NULL,17
            odbf.Header.AddColumn(new DbfColumn("dsw_mah", DbfColumn.DbfColumnType.Number, 11, 0)); // int(11) DEFAULT NULL,18
            odbf.Header.AddColumn(new DbfColumn("dsw_maz", DbfColumn.DbfColumnType.Number, 11, 0)); // int(11) DEFAULT NULL,19
            odbf.Header.AddColumn(new DbfColumn("dsw_mash", DbfColumn.DbfColumnType.Number, 11, 0)); // int(11) DEFAULT NULL,20
            odbf.Header.AddColumn(new DbfColumn("dsw_totl", DbfColumn.DbfColumnType.Number, 11, 0)); // int(11) DEFAULT NULL,21
            odbf.Header.AddColumn(new DbfColumn("dsw_bime", DbfColumn.DbfColumnType.Number, 11, 0)); // int(11) DEFAULT NULL,22
            odbf.Header.AddColumn(new DbfColumn("dsw_prate", DbfColumn.DbfColumnType.Number, 4, 0)); // tinyint(4) DEFAULT NULL,23
            odbf.Header.AddColumn(new DbfColumn("dsw_job", DbfColumn.DbfColumnType.Number, 9, 0)); // mediumint(9) DEFAULT NULL,24
            odbf.Header.AddColumn(new DbfColumn("per_natcod", DbfColumn.DbfColumnType.Number, 20, 0)); // bigint(20) DEFAULT.25
                                                                                                       // 
            //add some records...
            var orec = new DbfRecord(odbf.Header);

            foreach (var personnel in selectedList)
            {

                orec[0] = ConvertToIranSystem.ToIranSystem(personnel.dsw_id); //  DbfColumn.DbfColumnType.Number, 20, 0)); // bigint(20) DEFAULT NULL,
                orec[1] = ConvertToIranSystem.ToIranSystem(personnel.dsw_yy); //  DbfColumn.DbfColumnType.Number, 4, 0)); // tinyint(4) DEFAULT NULL,
                orec[2] = ConvertToIranSystem.ToIranSystem(personnel.dsw_mm); //  DbfColumn.DbfColumnType.Number, 4, 0)); // tinyint(4) DEFAULT NULL,
                orec[3] = ConvertToIranSystem.ToIranSystem(personnel.dsw_listno); //  DbfColumn.DbfColumnType.Character, 12, 0)); // varchar(12) DEFAULT NULL,
                orec[4] = ConvertToIranSystem.ToIranSystem(personnel.dsw_id1); //  DbfColumn.DbfColumnType.Number, 11, 0)); // int(11) DEFAULT NULL,
                orec[5] = ConvertToIranSystem.ToIranSystem(personnel.dsw_fname); //  DbfColumn.DbfColumnType.Character, 25, 0)); // varchar(25) DEFAULT NULL,
                orec[6] = ConvertToIranSystem.ToIranSystem(personnel.dsw_lname); //  DbfColumn.DbfColumnType.Character, 25, 0)); // varchar(25) DEFAULT NULL,
                orec[7] = ConvertToIranSystem.ToIranSystem(personnel.dsw_dname); //  DbfColumn.DbfColumnType.Character, 20, 0)); // varchar(20) DEFAULT NULL,
                orec[8] = ConvertToIranSystem.ToIranSystem(personnel.dsw_idno); //  DbfColumn.DbfColumnType.Character, 15, 0)); // varchar(15) DEFAULT NULL,
                orec[9] = ConvertToIranSystem.ToIranSystem(personnel.dsw_idplc); //  DbfColumn.DbfColumnType.Character, 30, 0)); // varchar(30) DEFAULT NULL,**********
                orec[10] = ConvertToIranSystem.ToIranSystem(personnel.dsw_idate); //  DbfColumn.DbfColumnType.Character, 8, 0)); // varchar(8) DEFAULT NULL,
                orec[11] = ConvertToIranSystem.ToIranSystem(personnel.dsw_bdate); //  DbfColumn.DbfColumnType.Character, 8, 0)); // varchar(8) DEFAULT NULL,
                orec[12] = ConvertToIranSystem.ToIranSystem(personnel.dsw_sex); //  DbfColumn.DbfColumnType.Character, 3, 0)); // varchar(3) DEFAULT NULL,*************
                orec[13] = ConvertToIranSystem.ToIranSystem(personnel.dsw_nat); //  DbfColumn.DbfColumnType.Character, 10, 0)); // varchar(10) DEFAULT NULL,,*************
                orec[14] = ConvertToIranSystem.ToIranSystem(personnel.dsw_ocp); //  DbfColumn.DbfColumnType.Character, 50, 0)); // varchar(50) DEFAULT NULL,,*************
                orec[15] = ConvertToIranSystem.ToIranSystem(personnel.dsw_sdate); //  DbfColumn.DbfColumnType.Character, 8, 0)); // varchar(8) DEFAULT NULL,
                orec[16] = ConvertToIranSystem.ToIranSystem(personnel.dsw_edate); //  DbfColumn.DbfColumnType.Character, 8, 0)); // varchar(8) DEFAULT NULL,
                orec[17] = ConvertToIranSystem.ToIranSystem(personnel.dsw_dd); //  DbfColumn.DbfColumnType.Number, 4, 0)); // tinyint(4) DEFAULT NULL,
                orec[18] = ConvertToIranSystem.ToIranSystem(personnel.dsw_rooz); //  DbfColumn.DbfColumnType.Number, 11, 0)); // int(11) DEFAULT NULL,
                orec[19] = ConvertToIranSystem.ToIranSystem(personnel.dsw_mah); //  DbfColumn.DbfColumnType.Number, 11, 0)); // int(11) DEFAULT NULL,
                orec[20] = ConvertToIranSystem.ToIranSystem(personnel.dsw_maz); //  DbfColumn.DbfColumnType.Number, 11, 0)); // int(11) DEFAULT NULL,
                orec[21] = ConvertToIranSystem.ToIranSystem(personnel.dsw_mash); //  DbfColumn.DbfColumnType.Number, 11, 0)); // int(11) DEFAULT NULL,
                orec[22] = ConvertToIranSystem.ToIranSystem(personnel.dsw_totl); //  DbfColumn.DbfColumnType.Number, 11, 0)); // int(11) DEFAULT NULL,
                orec[23] = ConvertToIranSystem.ToIranSystem(personnel.dsw_bime); //  DbfColumn.DbfColumnType.Number, 11, 0)); // int(11) DEFAULT NULL,
                orec[24] = ConvertToIranSystem.ToIranSystem(personnel.dsw_prate); //  DbfColumn.DbfColumnType.Number, 4, 0)); // tinyint(4) DEFAULT NULL,
                orec[25] = ConvertToIranSystem.ToIranSystem(personnel.dsw_job); //  DbfColumn.DbfColumnType.Number, 9, 0)); // mediumint(9) DEFAULT NULL,
                orec[26] = ConvertToIranSystem.ToIranSystem(personnel.per_natcod); //  DbfColumn.DbfColumnType.Number, 20, 0)); // bigint(20) DEFAULT

                odbf.Write(orec, true);
            }
            odbf.Close();
        }

    }
}
