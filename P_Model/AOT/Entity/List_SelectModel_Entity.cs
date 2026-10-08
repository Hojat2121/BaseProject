using P_Model.SfnSystemModels;

namespace P_Model
{
    public class List_SelectModel_Entity : mdlPublicAllList
    {
        public Boolean IsNtoN { set; get; }
        public string? EntityName { set; get; }
        public string? EntityEnName { set; get; }
        public string? EntityEnNameUpper { set; get; }
        public string? EntityEnNameLower { set; get; }

        public string? ModuleFolderName { set; get; }
        public string? ModuleFolderNameUpper { set; get; }
        public string? ModuleFolderNameLower { set; get; }

        public string? SchemaName { set; get; }
        public Guid? MenuRecordID { set; get; }
        public Guid? NtoNEntity2RecordID { set; get; }
        public Guid? NtoNEntity1RecordID { set; get; }
        public string? MenuName { set; get; }
        public string? NtoNEntity2Name { set; get; }
        public string? NtoNEntity1Name { set; get; }
        public string? FormDesigneJson { set; get; }

    }
}

