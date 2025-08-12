using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Text;

namespace P_Service.GeneralService
{
    public class ctlFoxPro3
    {
        public void createb2()
        {
            OleDbConnection conn;
            OleDbCommand cmd;
            OleDbDataReader dr;
            string sqlStr = "";
            DataSet myDataSet;
            OleDbDataAdapter myAdapter;
            conn = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=D:\\;Extended Properties=DBASE IV;");
            conn.Open();
            sqlStr = "Select * from testdbf.dbf";
            //Make a DataSet object
            myDataSet = new DataSet();
            //Using the OleDbDataAdapter execute the query
            myAdapter = new OleDbDataAdapter(sqlStr, conn);
            //Build the Update and Delete SQL Statements
            OleDbCommandBuilder myBuilder = new OleDbCommandBuilder(myAdapter);

            //Fill the DataSet with the Table 
            myAdapter.Fill(myDataSet, "somename");
        }

    }
}
