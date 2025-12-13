using System;
using System.Collections.Generic;
using System.Text;
using P_Model;

namespace ProjectMode
{
    public class List_SelectModel_PageMenu
    {
        public mdlModal ShowModalModel { set; get; }
        public string? Id { set; get; }
        public string? ParentId { set; get; }
        public string? Title { set; get; }
        public string? Icon { set; get; }
        public int Number { set; get; }
        public List<List_SelectModel_PageMenu> SubMenu { set; get; }
        public string? MenuFilterName { set; get; }

        public Boolean? IsShowInTab { set; get; }
        public string? MainModelstr { set; get; }

    }
}
