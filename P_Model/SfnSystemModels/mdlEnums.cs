using System;
using System.Collections.Generic;
using System.Text;

namespace P_Model.SfnSystemModels
{
    public enum Enums_Day { Sat = 1, Sun, Mon, Tue, Wed, Thu, Fri };
    public enum Enums_ActionType { Insert = 1, Delete = 2, Update = 3, GridSelect = 4, ComboSelect = 5, Append = 6, ViewReport = 7, DesignReport = 8, DownloadFile = 9 };
    public enum Enums_ElementType { grid, selectBox, download };
    public enum Enums_ReportPageType { View, Design };
    public enum Enums_WorkFlowStepMoveType { Previous, Current, Next };


}
