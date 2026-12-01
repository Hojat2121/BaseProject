
using Microsoft.Extensions.Caching.Memory;
using P_DAL;
using P_Model;
using P_Model.SfnSystemModels;
using P_Service.GeneralService;
using P_Service.Report.ActionMethod;
using P_Service.Report.EntityField;
using P_Service.Report.ReportDesign;
using P_Service.Report.ReportTools_service;
using System.Data;
using System.Text.Json;
using System.Threading.Tasks;
using static P_Model.FormDesignerModel;
namespace P_Service.Report.Entity
{
    public class EntityService
    {
        private readonly RequestContext _request;
        public EntityService(RequestContext request)
        {
            DapperDALObj = new DapperDAL(request);
            GeneralToolsObj = new GeneralTools(request);
            _request = request;
        }
        DapperDAL DapperDALObj;
        GeneralTools GeneralToolsObj;


        public async Task<mdlResponse<ReportTokenModel>> SaveReportObjList(List_ParametersModel_Entity list_ParametersModel_Entity)
        {
            Guid ReportToken = new Guid();
            ReportToken = Guid.NewGuid();
            mdlResponse<ReportTokenModel> obj = new mdlResponse<ReportTokenModel>();

            obj.ResultTypeCode = 0;
            obj.ResultMessageList.Add("عملیات با موفقیت انجام گردید .");
            try
            {
                mdlReport mdlReportObj = new mdlReport();
                List_ParametersModel_ReportDesign list_ParametersModel_ReportDesign = new List_ParametersModel_ReportDesign();
                list_ParametersModel_ReportDesign.MethodName = "EntityList";
                list_ParametersModel_ReportDesign.IsAdmin = true;
                var ListReportDesign = new ReportDesignService(_request).ListReportDesignAsync(list_ParametersModel_ReportDesign).Result.SelectedList;
                if (ListReportDesign.Count == 0)
                {
                    obj.ResultTypeCode = 1;
                    obj.ResultMessageList[0] = "خطا در انجام عملیات .";
                    obj.ResultMessageList.Add("صفحه گزارشی برای این مورد طراحی نشده است  .");
                }
                else
                {
                    var methods = new ActionMethodService(_request).ListUserAccessActionMethodAsync(new List_ParametersModel_UserAccessActionMethods()
                    {
                        ControllerName = "EntityController"
                    ,
                        ActionName = "ListEntity"
                    ,
                        UserRecordID = list_ParametersModel_Entity.CurrentUserRecordID
                    }).Result.SelectedList;

                    list_ParametersModel_Entity.PageIndex = 0;
                    list_ParametersModel_Entity.PageSize = 999999999;
                    list_ParametersModel_Entity.ElementType = Enums_ElementType.grid.ToString();
                    list_ParametersModel_Entity.ActionMethodNames = methods.Select(ControllerAction => ControllerAction.ActionMethodName).ToList();
                    mdlReportObj.ReportDataSet =await GetReportObjectList(list_ParametersModel_Entity, Enums_ReportPageType.View);
                    mdlReportObj.ReportDesignXML = ListReportDesign[0].ReportXML;
                    var cacheEntryOptions = new MemoryCacheEntryOptions().SetSlidingExpiration(TimeSpan.FromSeconds(5000));
                    _request.Cache.Set(ReportToken, mdlReportObj, cacheEntryOptions);
                    obj.SelectedList.Add(new ReportTokenModel()
                    {
                        ReportToken = ReportToken
                        ,
                        ReportDesignRecordID = ListReportDesign[0].RecordID
                    });
                }

            }
            catch (System.Exception ex)
            {
                obj.ResultTypeCode = -20;
                obj.ResultMessageList[0] = "خطا در انجام عملیات .";
                obj.ResultMessageList[1] = ex.Message.ToString();
            }
            return obj;
        }

        public async Task<DataSet> GetReportObjectList(List_ParametersModel_Entity list_ParametersModel_Entity, Enums_ReportPageType ReportPageType)
        {
            mdlResponse<List_SelectModel_Entity> mdlResponseObj = new mdlResponse<List_SelectModel_Entity>();
            DataSet DataSetObj = new DataSet();
            try
            {
                mdlResponseObj = await DapperDALObj.SelectAsync<List_ParametersModel_Entity, List_SelectModel_Entity>(list_ParametersModel_Entity, "[aot].SP_Entity_List");

                if (mdlResponseObj.ResultTypeCode == 0)
                {
                    ReportTools ReportToolsObj = new ReportTools(_request);
                    var dataList = mdlResponseObj.SelectedList;

                    DataSetObj.Tables.Add(ReportToolsObj.ConvertToTable<List_SelectModel_Entity>(mdlResponseObj.SelectedList, "Entity"));
                    DataSetObj.Tables.Add(ReportToolsObj.GetCompanySettingTable());
                }

            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return DataSetObj;
        }





        public async Task<mdlResponse<List_SelectModel_Entity>> ListEntityAsync(List_ParametersModel_Entity list_ParametersModel_Entity)
        {
            list_ParametersModel_Entity.ElementType = Enums_ElementType.grid.ToString();
            mdlResponse<List_SelectModel_Entity> mdlResponseObj = new mdlResponse<List_SelectModel_Entity>();
            try
            {
                mdlResponseObj = await DapperDALObj.SelectAsync<List_ParametersModel_Entity, List_SelectModel_Entity>(list_ParametersModel_Entity, "[aot].SP_Entity_List");
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return mdlResponseObj;
        }

        public async Task<mdlResponse<List_SelectModel_Entity>> ListEntityForComboBoxAsync(List_ParametersModel_Entity list_ParametersModel_Entity)
        {
            list_ParametersModel_Entity.ElementType = Enums_ElementType.selectBox.ToString();
            mdlResponse<List_SelectModel_Entity> mdlResponseObj = new mdlResponse<List_SelectModel_Entity>();
            try
            {
                mdlResponseObj =await DapperDALObj.SelectAsync<List_ParametersModel_Entity, List_SelectModel_Entity>(list_ParametersModel_Entity, "[aot].SP_Entity_List");
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return mdlResponseObj;
        }


        public async Task<mdlResponse<List_SelectModel_Entity>> InsertEntityAsync(Insert_ParametersModel_Entity insert_ParametersModel_Entity)
        {
            insert_ParametersModel_Entity.EntityEnName = GeneralToolsObj.ToPascalCase(insert_ParametersModel_Entity.EntityEnName);
            insert_ParametersModel_Entity.ModuleFolderName = GeneralToolsObj.ToPascalCase(insert_ParametersModel_Entity.ModuleFolderName);

            mdlResponse<List_SelectModel_Entity> mdlResponseObj = new mdlResponse<List_SelectModel_Entity>();
            try
            {
                mdlResponseObj = (await DapperDALObj.InsertAsync<Insert_ParametersModel_Entity, List_SelectModel_Entity>(insert_ParametersModel_Entity, "[aot].SP_Entity_Save"));




                if (mdlResponseObj.ResultTypeCode == 0)
                {
                    insert_ParametersModel_Entity.RecordID = mdlResponseObj.NewRowRecordID;

                    List_SelectModel_Entity entity = ListEntityAsync(new List_ParametersModel_Entity() { IsAdmin = true, RecordID = mdlResponseObj.NewRowRecordID }).Result.SelectedList[0];


                    await CreateDefaultFieldsAsync(entity,insert_ParametersModel_Entity);

                    insert_ParametersModel_Entity.FormDesigneJson = JsonSerializer.Serialize(
                        (await CreateDefaultForm(insert_ParametersModel_Entity)),
                        new JsonSerializerOptions
                        {
                            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                        });

                    await UpdateEntityAsync(insert_ParametersModel_Entity);
                }
                //-------



            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return mdlResponseObj;
        }

        private async Task<FormDesignerModel> CreateDefaultForm(Insert_ParametersModel_Entity insert_ParametersModel_Entity)
        {

           string EntityEnNameUpper = GeneralToolsObj.ToPascalCase(insert_ParametersModel_Entity.EntityEnName);


            EntityFieldService EntityFieldServiceobj =
                new EntityFieldService(_request);

            FormDesignerModel FormDesignerModelibj =
                new FormDesignerModel();

            // =====================================================
            // Tab 0 - اطلاعات اصلی
            // =====================================================

            FormDesignerModelibj.Tabs.Add(
                new FormDesignerModel.FormDesignerTabModel()
                {
                    TabIndex = 0,
                    TabName = "اطلاعات اصلی",
                    TabRecordID = Guid.NewGuid().ToString(),
                    Rows = []
                });

            FormDesignerModelibj.Tabs[0].Rows.Add(
                new FormDesignerModel.FormDesignerRowModel()
                {
                    RowIndex = 0,
                    ColumnCount = 3,
                    Columns = []
                });

            for (int i = 0; i < 3; i++)
            {
                FormDesignerModelibj.Tabs[0].Rows[0].Columns.Add(
                    new FormDesignerModel.FormDesignerColumnModel()
                    {
                        ColumnIndex = i,
                        ColLg = 4,
                        ColMd = 4,
                        ColSm = 12,
                        ColXs = 12,
                        Fields = []
                    });
            }

            // =====================================================
            // Tab 1 - اطلاعات سیستمی
            // =====================================================

            FormDesignerModelibj.Tabs.Add(
                new FormDesignerModel.FormDesignerTabModel()
                {
                    TabIndex = 1,
                    TabName = "اطلاعات سیستمی",
                    TabRecordID = Guid.NewGuid().ToString(),
                    Rows = []
                });

            FormDesignerModelibj.Tabs[1].Rows.Add(
                new FormDesignerModel.FormDesignerRowModel()
                {
                    RowIndex = 0,
                    ColumnCount = 3,
                    Columns = []
                });

            for (int i = 0; i < 3; i++)
            {
                FormDesignerModelibj.Tabs[1].Rows[0].Columns.Add(
                    new FormDesignerModel.FormDesignerColumnModel()
                    {
                        ColumnIndex = i,
                        ColLg = 4,
                        ColMd = 4,
                        ColSm = 12,
                        ColXs = 12,
                        Fields = []
                    });
            }

            // =====================================================
            // دریافت Field ها
            // =====================================================

            var fieldResponse =
                await EntityFieldServiceobj.ListEntityFieldAsync(
                    new List_ParametersModel_EntityField()
                    {
                        EntityRecordID = insert_ParametersModel_Entity.RecordID,
                        PageSize = 99999
                    });

            var FieldList = fieldResponse.SelectedList;

            // =====================================================
            // فیلدهای اطلاعات اصلی
            // =====================================================



            var nameField = FieldList.FirstOrDefault(
                x => x.EntityFieldEnName == EntityEnNameUpper + "Name");

            var descriptionField = FieldList.FirstOrDefault(
                x => x.EntityFieldEnName == "Description");

            var isActiveField = FieldList.FirstOrDefault(
                x => x.EntityFieldEnName == "IsActive");

            if (nameField != null)
            {
                FormDesignerModelibj.Tabs[0]
                    .Rows[0]
                    .Columns[0]
                    .Fields.Add(nameField);
            }

            if (descriptionField != null)
            {
                FormDesignerModelibj.Tabs[0]
                    .Rows[0]
                    .Columns[0]
                    .Fields.Add(descriptionField);
            }

            if (isActiveField != null)
            {
                FormDesignerModelibj.Tabs[0]
                    .Rows[0]
                    .Columns[0]
                    .Fields.Add(isActiveField);
            }

            // =====================================================
            // فیلدهای اطلاعات سیستمی
            // =====================================================

            var createByNameField =
                FieldList.FirstOrDefault(
                    x => x.EntityFieldEnName == "CreateByName");

            var createByDateField =
                FieldList.FirstOrDefault(
                    x => x.EntityFieldEnName == "CreateByDate");

            var modifyByNameField =
                FieldList.FirstOrDefault(
                    x => x.EntityFieldEnName == "ModifyByName");

            var modifyByDateField =
                FieldList.FirstOrDefault(
                    x => x.EntityFieldEnName == "ModifyByDate");

            if (createByNameField != null)
            {
                FormDesignerModelibj.Tabs[1]
                    .Rows[0]
                    .Columns[0]
                    .Fields.Add(createByNameField);
            }

            if (createByDateField != null)
            {
                FormDesignerModelibj.Tabs[1]
                    .Rows[0]
                    .Columns[0]
                    .Fields.Add(createByDateField);
            }

            if (modifyByNameField != null)
            {
                FormDesignerModelibj.Tabs[1]
                    .Rows[0]
                    .Columns[0]
                    .Fields.Add(modifyByNameField);
            }

            if (modifyByDateField != null)
            {
                FormDesignerModelibj.Tabs[1]
                    .Rows[0]
                    .Columns[0]
                    .Fields.Add(modifyByDateField);
            }

            return FormDesignerModelibj;
        }

        private async Task CreateDefaultFieldsAsync(List_SelectModel_Entity entity , Insert_ParametersModel_Entity insert_ParametersModel_Entity)
        {
            string EntityEnNameUpper = GeneralToolsObj.ToPascalCase(insert_ParametersModel_Entity.EntityEnName);

            EntityFieldService EntityFieldServiceobj = new EntityFieldService(_request);
            //-------------------------
            Insert_ParametersModel_EntityField entityField_RecordID = new Insert_ParametersModel_EntityField();
            entityField_RecordID.EntityRecordID = insert_ParametersModel_Entity.RecordID;
            entityField_RecordID.IsRelationship = false;
            entityField_RecordID.IsDisabled = false;
            entityField_RecordID.RelationshipEntityRecordID = null;
            entityField_RecordID.ElementTypeInfoRecordID = Guid.Parse("9f2527f5-1717-41fd-a239-379a6aa55597");
            entityField_RecordID.EntityFieldName = "رکورد آی دی";
            entityField_RecordID.EntityFieldEnName = "RecordID";
            entityField_RecordID.RecordID = (await EntityFieldServiceobj.InsertEntityFieldAsync(entityField_RecordID)).NewRowRecordID;
            //-------------------------
            Insert_ParametersModel_EntityField entityField_Name = new Insert_ParametersModel_EntityField();
            entityField_Name.EntityRecordID = insert_ParametersModel_Entity.RecordID;
            entityField_Name.IsRelationship = false;
            entityField_Name.IsDisabled = false;
            entityField_Name.RelationshipEntityRecordID = null;
            entityField_Name.ElementTypeInfoRecordID = Guid.Parse("8d063e46-7b18-4b81-bf89-4a6ea3478981");
            entityField_Name.EntityFieldName = "نام " + insert_ParametersModel_Entity.EntityName;
            entityField_Name.EntityFieldEnName = EntityEnNameUpper + "Name";
            entityField_Name.RecordID = (await EntityFieldServiceobj.InsertEntityFieldAsync(entityField_Name)).NewRowRecordID;


            //-------------------------
            Insert_ParametersModel_EntityField entityField_EnName = new Insert_ParametersModel_EntityField();
            entityField_EnName.EntityRecordID = insert_ParametersModel_Entity.RecordID;
            entityField_EnName.IsRelationship = false;
            entityField_EnName.IsDisabled = false;
            entityField_EnName.RelationshipEntityRecordID = null;
            entityField_EnName.ElementTypeInfoRecordID = Guid.Parse("8d063e46-7b18-4b81-bf89-4a6ea3478981");
            entityField_EnName.EntityFieldName = "کد لاتین " + insert_ParametersModel_Entity.EntityName;
            entityField_EnName.EntityFieldEnName = EntityEnNameUpper + "EnName";
            entityField_EnName.RecordID = (await EntityFieldServiceobj.InsertEntityFieldAsync(entityField_EnName)).NewRowRecordID;

            //-------------------------
            Insert_ParametersModel_EntityField entityField_NumberCode = new Insert_ParametersModel_EntityField();
            entityField_NumberCode.EntityRecordID = insert_ParametersModel_Entity.RecordID;
            entityField_NumberCode.IsRelationship = false;
            entityField_NumberCode.IsDisabled = false;
            entityField_NumberCode.RelationshipEntityRecordID = null;
            entityField_NumberCode.ElementTypeInfoRecordID = Guid.Parse("dde43d30-8884-47b6-a476-0ddc25d05cca");
            entityField_NumberCode.EntityFieldName = "کد " + insert_ParametersModel_Entity.EntityName;
            entityField_NumberCode.EntityFieldEnName = "NumberCode";
            entityField_NumberCode.RecordID = (await EntityFieldServiceobj.InsertEntityFieldAsync(entityField_NumberCode)).NewRowRecordID;
            //-------------------------
            Insert_ParametersModel_EntityField entityField_Description = new Insert_ParametersModel_EntityField();
            entityField_Description.EntityRecordID = insert_ParametersModel_Entity.RecordID;
            entityField_Description.IsRelationship = false;
            entityField_Description.IsDisabled = false;
            entityField_Description.RelationshipEntityRecordID = null;
            entityField_Description.ElementTypeInfoRecordID = Guid.Parse("34dfb445-054e-4869-8089-f11106576188");
            entityField_Description.EntityFieldName = "توضیحات";
            entityField_Description.EntityFieldEnName = "Description";
            entityField_Description.RecordID = (await EntityFieldServiceobj.InsertEntityFieldAsync(entityField_Description)).NewRowRecordID;
            //-------------------------
            Insert_ParametersModel_EntityField entityField_IsActive = new Insert_ParametersModel_EntityField();
            entityField_IsActive.EntityRecordID = insert_ParametersModel_Entity.RecordID;
            entityField_IsActive.IsRelationship = false;
            entityField_IsActive.IsDisabled = false;
            entityField_IsActive.RelationshipEntityRecordID = null;
            entityField_IsActive.ElementTypeInfoRecordID = Guid.Parse("bbb61ce7-1133-4f8d-9905-9f287e1f1760");
            entityField_IsActive.EntityFieldName = "وضعیت فعال";
            entityField_IsActive.EntityFieldEnName = "IsActive";
            entityField_IsActive.IsNotNull = true;
            entityField_IsActive.ListValues = "بله\r\nخیر";
            entityField_IsActive.RecordID = (await EntityFieldServiceobj.InsertEntityFieldAsync(entityField_IsActive)).NewRowRecordID;
            //-------------------------
            Insert_ParametersModel_EntityField entityField_ShowIndex = new Insert_ParametersModel_EntityField();
            entityField_ShowIndex.EntityRecordID = insert_ParametersModel_Entity.RecordID;
            entityField_ShowIndex.IsRelationship = false;
            entityField_ShowIndex.IsDisabled = false;
            entityField_ShowIndex.RelationshipEntityRecordID = null;
            entityField_ShowIndex.ElementTypeInfoRecordID = Guid.Parse("dde43d30-8884-47b6-a476-0ddc25d05cca");
            entityField_ShowIndex.EntityFieldName = "اولویت نمایش";
            entityField_ShowIndex.EntityFieldEnName = "ShowIndex";
            entityField_ShowIndex.RecordID = (await EntityFieldServiceobj.InsertEntityFieldAsync(entityField_ShowIndex)).NewRowRecordID;
            //-------------------------
            Insert_ParametersModel_EntityField entityField_CreateBy = new Insert_ParametersModel_EntityField();
            entityField_CreateBy.EntityRecordID = insert_ParametersModel_Entity.RecordID;
            entityField_CreateBy.IsRelationship = true;
            entityField_CreateBy.RelationshipEntityRecordID = Guid.Parse("e6c79ae8-7bba-4757-9ba6-a3f53a9ee136");
            entityField_CreateBy.EntityFieldName = "ایجاد کننده";
            entityField_CreateBy.EntityFieldEnName = "CreateBy";
            entityField_CreateBy.RecordID = (await EntityFieldServiceobj.InsertEntityFieldAsync(entityField_CreateBy)).NewRowRecordID;
            //-------------------------
            Insert_ParametersModel_EntityField entityField_ModifyBy = new Insert_ParametersModel_EntityField();
            entityField_ModifyBy.EntityRecordID = insert_ParametersModel_Entity.RecordID;
            entityField_ModifyBy.IsRelationship = true;
            entityField_ModifyBy.RelationshipEntityRecordID = Guid.Parse("e6c79ae8-7bba-4757-9ba6-a3f53a9ee136");
            entityField_ModifyBy.EntityFieldName = "ویرایش کننده";
            entityField_ModifyBy.EntityFieldEnName = "ModifyBy";
            entityField_ModifyBy.RecordID = (await EntityFieldServiceobj.InsertEntityFieldAsync(entityField_ModifyBy)).NewRowRecordID;
            //-------------------------
            Insert_ParametersModel_EntityField entityField_ModifyByDate = new Insert_ParametersModel_EntityField();
            entityField_ModifyByDate.EntityRecordID = insert_ParametersModel_Entity.RecordID;
            entityField_ModifyByDate.IsRelationship = false;
            entityField_ModifyByDate.IsDisabled = true;
            entityField_ModifyByDate.RelationshipEntityRecordID = null;
            entityField_ModifyByDate.ElementTypeInfoRecordID = Guid.Parse("b1bc2b58-2b48-4ee5-ba96-16f7d40da275");
            entityField_ModifyByDate.EntityFieldName = "تاریخ ویرایش";
            entityField_ModifyByDate.EntityFieldEnName = "ModifyByDate";
            entityField_ModifyByDate.RecordID = (await EntityFieldServiceobj.InsertEntityFieldAsync(entityField_ModifyByDate)).NewRowRecordID;
            //-------------------------
            Insert_ParametersModel_EntityField entityField_CreateByDate = new Insert_ParametersModel_EntityField();
            entityField_CreateByDate.EntityRecordID = insert_ParametersModel_Entity.RecordID;
            entityField_CreateByDate.IsRelationship = false;
            entityField_CreateByDate.IsDisabled = true;
            entityField_CreateByDate.RelationshipEntityRecordID = null;
            entityField_CreateByDate.ElementTypeInfoRecordID = Guid.Parse("b1bc2b58-2b48-4ee5-ba96-16f7d40da275");
            entityField_CreateByDate.EntityFieldName = "تاریخ ایجاد";
            entityField_CreateByDate.EntityFieldEnName = "CreateByDate";
            entityField_CreateByDate.RecordID = (await EntityFieldServiceobj.InsertEntityFieldAsync(entityField_CreateByDate)).NewRowRecordID;
            //-----------------------------------------


            if(entity.IsLinkTable)
            {
                //-------------------------
                Insert_ParametersModel_EntityField entityField_LinkEntity1 = new Insert_ParametersModel_EntityField();
                entityField_LinkEntity1.EntityRecordID = insert_ParametersModel_Entity.RecordID;
                entityField_LinkEntity1.IsRelationship = true;
                entityField_LinkEntity1.RelationshipEntityRecordID = entity.LinkEntity1RecordID;
                entityField_LinkEntity1.EntityFieldName = entity.LinkEntity1Name;
                entityField_LinkEntity1.EntityFieldEnName = entity.LinkEntity1EnNameUpper;
                entityField_LinkEntity1.RecordID = (await EntityFieldServiceobj.InsertEntityFieldAsync(entityField_LinkEntity1)).NewRowRecordID;
                //-------------------------

                //-------------------------
                Insert_ParametersModel_EntityField entityField_LinkEntity2 = new Insert_ParametersModel_EntityField();
                entityField_LinkEntity2.EntityRecordID = insert_ParametersModel_Entity.RecordID;
                entityField_LinkEntity2.IsRelationship = true;
                entityField_LinkEntity2.RelationshipEntityRecordID = entity.LinkEntity2RecordID;
                entityField_LinkEntity2.EntityFieldName = entity.LinkEntity2Name;
                entityField_LinkEntity2.EntityFieldEnName = entity.LinkEntity2EnNameUpper;
                entityField_LinkEntity2.RecordID = (await EntityFieldServiceobj.InsertEntityFieldAsync(entityField_LinkEntity2)).NewRowRecordID;
                //-------------------------
            }
        }


        public async Task<mdlResponse<List_SelectModel_Entity>> UpdateEntityAsync(Insert_ParametersModel_Entity insert_ParametersModel_Entity)
        {
            insert_ParametersModel_Entity.EntityEnName = GeneralToolsObj.ToPascalCase(insert_ParametersModel_Entity.EntityEnName);
            insert_ParametersModel_Entity.ModuleFolderName = GeneralToolsObj.ToPascalCase(insert_ParametersModel_Entity.ModuleFolderName);
            mdlResponse<List_SelectModel_Entity> mdlResponseObj = new mdlResponse<List_SelectModel_Entity>();
            try
            {
                mdlResponseObj = await DapperDALObj.UpdateAsync<Insert_ParametersModel_Entity, List_SelectModel_Entity>(insert_ParametersModel_Entity, "[aot].SP_Entity_Save");
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return mdlResponseObj;
        }


        public async Task<mdlResponse<List_SelectModel_Entity>> DeleteEntityAsync(mdlEntityOneRecordID delete_ParametersModel_Entity)
        {
            mdlResponse<List_SelectModel_Entity> mdlResponseObj = new mdlResponse<List_SelectModel_Entity>();
            try
            {
                mdlResponseObj =await DapperDALObj.DeleteAsync<mdlEntityOneRecordID, List_SelectModel_Entity>(delete_ParametersModel_Entity, "[aot].SP_Entity_Delete");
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

