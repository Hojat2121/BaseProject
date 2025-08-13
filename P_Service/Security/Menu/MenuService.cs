using ProjectMode;
using P_DAL;
using P_Service.GeneralService;
using P_Model.SfnSystemModels;
using P_Model;

namespace P_Service.Public.Menu
{
    public class MenuService
    {
        private readonly RequestContext _request;
        public MenuService(RequestContext request)
        {
            _request = request;
            DapperDALObj = new DapperDAL(request);
        }
        DapperDAL DapperDALObj;

        public async Task<mdlResponse<List_SelectModel_Menu>> ListMenuAsync(List_ParametersModel_Menu list_ParametersModel_Menu)
        {
            list_ParametersModel_Menu.ElementType = Enums_ElementType.grid.ToString();
            mdlResponse<List_SelectModel_Menu> mdlResponseObj = new mdlResponse<List_SelectModel_Menu>();
            try
            {
                mdlResponseObj = await DapperDALObj.SelectAsync<List_ParametersModel_Menu, List_SelectModel_Menu>(list_ParametersModel_Menu, "[dbo].SP_Menu_List");
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return mdlResponseObj;
        }

        public async Task<mdlResponse<List_SelectModel_Menu>> ListMenuForComboBoxAsync(List_ParametersModel_Menu list_ParametersModel_Menu)
        {
            list_ParametersModel_Menu.ElementType = Enums_ElementType.selectBox.ToString();
            mdlResponse<List_SelectModel_Menu> mdlResponseObj = new mdlResponse<List_SelectModel_Menu>();
            try
            {
                mdlResponseObj = await DapperDALObj.SelectAsync<List_ParametersModel_Menu, List_SelectModel_Menu>(list_ParametersModel_Menu, "[dbo].SP_Menu_List");
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return mdlResponseObj;
        }

        public async Task<mdlResponse<List_SelectModel_PageMenu>> ListMenuForPageMenuAsync(List_ParametersModel_Menu list_ParametersModel_Menu)
        {
            list_ParametersModel_Menu.ElementType = "homePage";
            mdlResponse<List_SelectModel_Menu> mdlResponseObjFlat = new mdlResponse<List_SelectModel_Menu>();
            mdlResponse<List_SelectModel_PageMenu> mdlResponseObj = new mdlResponse<List_SelectModel_PageMenu>();
            try
            {
                mdlResponseObjFlat = await DapperDALObj.SelectAsync<List_ParametersModel_Menu, List_SelectModel_Menu>(list_ParametersModel_Menu, "[dbo].SP_Menu_List");
                //--------------------------------
                var menu = (from fc in mdlResponseObjFlat.SelectedList
                            select new List_SelectModel_PageMenu()
                            {
                                Id = fc.RecordID.ToString(),
                                ParentId = fc.ParentMenuRecordID.ToString(),
                                Icon = fc.Icon,
                                ShowModalModel = new mdlModal()
                                {
                                    ComponentName = fc.ComponentName
                                    ,
                                    ModalTitle = fc.ModalTitle
                                    ,
                                    NotShowParts = fc.NotShowParts
                                },
                                Title = fc.MenuName,
                                IsShowInTab = fc.IsShowInTab ?? true,
                                MenuFilterName = fc.MenuFilterName,
                                SubMenu = new List<List_SelectModel_PageMenu>()
                            }).ToList();

                //var lookup = menu.ToLookup(c => c.Id);
                //List<List_SelectModel_PageMenu> NewMenu = new List<List_SelectModel_PageMenu>();
                //NewMenu = menu.Where(m => m.ParentId == null).ToList();
                //foreach (var c in menu)
                //{
                //    if
                //    // you can skip the check if you want an empty list instead of null
                //    // when there is no children
                //    if (lookup.Contains(c.ParentId))
                //        c.SubMenu = lookup[c.ParentId].ToList();
                //}
                mdlResponseObj.ResultTypeCode = 0;
                mdlResponseObj.ResultMessageList.Add("عملیات با موفقیت انجام گردید");
                mdlResponseObj.SelectedList = menu;

            }
            catch (Exception ex)
            {
                mdlResponseObjFlat.ResultTypeCode = -1;
                mdlResponseObjFlat.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObjFlat.ResultMessageList.Add(ex.Message.ToString());
            }
            return mdlResponseObj;
        }

        public async Task<mdlResponse<List_SelectModel_Menu>> InsertMenuAsync(Insert_ParametersModel_Menu insert_ParametersModel_Menu)
        {
            mdlResponse<List_SelectModel_Menu> mdlResponseObj = new mdlResponse<List_SelectModel_Menu>();
            try
            {
                mdlResponseObj = await DapperDALObj.InsertAsync<Insert_ParametersModel_Menu, List_SelectModel_Menu>(insert_ParametersModel_Menu, "[dbo].SP_Menu_Save");
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return mdlResponseObj;
        }

        public async Task<mdlResponse<List_SelectModel_Menu>> UpdateMenuAsync(Update_ParametersModel_Menu update_ParametersModel_Menu)
        {
            mdlResponse<List_SelectModel_Menu> mdlResponseObj = new mdlResponse<List_SelectModel_Menu>();
            try
            {
                mdlResponseObj = await DapperDALObj.UpdateAsync<Update_ParametersModel_Menu, List_SelectModel_Menu>(update_ParametersModel_Menu, "[dbo].SP_Menu_Save");
            }
            catch (Exception ex)
            {
                mdlResponseObj.ResultTypeCode = -20;
                mdlResponseObj.ResultMessageList.Add("خطا در انجام عملیات");
                mdlResponseObj.ResultMessageList.Add(ex.Message.ToString());
            }
            return mdlResponseObj;
        }


        public async Task<mdlResponse<List_SelectModel_Menu>> DeleteMenuAsync(mdlEntityMultiRecordID delete_ParametersModel_Menu)
        {
            mdlResponse<List_SelectModel_Menu> mdlResponseObj = new mdlResponse<List_SelectModel_Menu>();
            try
            {
                mdlResponseObj = await DapperDALObj.DeleteAsync<mdlEntityMultiRecordID, List_SelectModel_Menu>(delete_ParametersModel_Menu, "[dbo].SP_Menu_Delete");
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

