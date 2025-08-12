using DotNetDBF;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace P_Service.GeneralService
{
//    internal class dbfwriter2
//    {

//        public void checkDataType_M()
//        {
//            var fieldLength = 2400;
//            MemoValue writtenValue;
//            using (
//                Stream fos =
//                    File.Open(TestMemoPath,
//                              FileMode.OpenOrCreate,
//                              FileAccess.ReadWrite))
//            {
//                var writer = new DBFWriter
//                {
//                    DataMemoLoc = Path.ChangeExtension(TestMemoPath, "DBT")
//                };
//                var field = new DBFField("F1", NativeDbType.Memo);
//                writer.Fields = new[] { field };

//                writtenValue = new MemoValue(GetCharacters(fieldLength));
//                writer.AddRecord(writtenValue);
//                writer.Write(fos);
//            }
//            using (
//                Stream fis =
//                    File.Open(TestMemoPath,
//                              FileMode.OpenOrCreate,
//                              FileAccess.ReadWrite))
//            {
//                var reader = new DBFReader(fis)
//                {
//                    DataMemoLoc = Path.ChangeExtension(TestMemoPath, "DBT")
//                };
//                var readValues = reader.NextRecord();

//                Assert.That(readValues[0], EqualTo(writtenValue), "Written Value not equaling Read");
//            }
//        }
//        EXAMPLE #30
//File: DotNetDBFTest.cs Project: xdusongwei/dotnetdbf
// public void WriteSample()
//        {
//            var field = new DBFField { Name = "F1", DataType = NativeDbType.Numeric };
//            var writer = new DBFWriter { Fields = new[] { field } };
//            writer.AddRecord(3);
//            using (
//                Stream fos =
//                    File.Open(TestPath,
//                              FileMode.OpenOrCreate,
//                              FileAccess.ReadWrite))
//            {
//                writer.Write(fos);
//            }
//        }
//    }
}
