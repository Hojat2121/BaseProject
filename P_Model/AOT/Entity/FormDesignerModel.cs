using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P_Model
{
    public class FormDesignerModel
    {
        public List<FormDesignerTabModel> Tabs { get; set; } = new();


        // =========================================================
        // Tab
        // =========================================================
        public class FormDesignerTabModel
        {
            public string TabRecordID { get; set; } = string.Empty;

            public string TabName { get; set; } = string.Empty;

            public int TabIndex { get; set; }

            public List<FormDesignerRowModel> Rows { get; set; } = new();
        }


        // =========================================================
        // Row
        // =========================================================
        public class FormDesignerRowModel
        {
            public int RowIndex { get; set; }

            public int ColumnCount { get; set; }

            public List<FormDesignerColumnModel> Columns { get; set; } = new();
        }


        // =========================================================
        // Column
        // =========================================================
        public class FormDesignerColumnModel
        {
            public int ColumnIndex { get; set; }

            /// <summary>
            /// Bootstrap 5 - col-lg-X
            /// </summary>
            public int ColLg { get; set; }

            /// <summary>
            /// Bootstrap 5 - col-md-X
            /// </summary>
            public int ColMd { get; set; }

            /// <summary>
            /// Bootstrap 5 - col-sm-X
            /// </summary>
            public int ColSm { get; set; }

            /// <summary>
            /// Bootstrap 5 - col-X
            /// </summary>
            public int ColXs { get; set; }

            public List<List_SelectModel_EntityField> Fields { get; set; } = new();
        }


        // =========================================================
        // Field
        // =========================================================
   
    }
}
