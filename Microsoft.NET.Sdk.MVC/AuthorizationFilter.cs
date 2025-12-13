using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using P_Model;
using P_Model.Security.Login;
using P_Model.SfnSystemModels;
using P_Service.Report.ReportTools_service;
using P_Service.Security.CallActionLog;
using System.Reflection;

public class AuthorizationFilter : IAsyncActionFilter
{
    private readonly RequestContext _requestContext;

    public AuthorizationFilter(RequestContext requestContext)
    {
        _requestContext = requestContext;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var result = new mdlResponse<login_token_Model>();

        // دریافت Attribute از متد یا کنترلر
        var descriptor = context.ActionDescriptor as Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor;
        var metadata = descriptor?.MethodInfo.GetCustomAttribute<AuthorizationMetadataAttribute>()
                      ?? descriptor?.ControllerTypeInfo.GetCustomAttribute<AuthorizationMetadataAttribute>();

        // اگر متا دیتا نبود، ادامه بده و کاری نکن
        if (metadata == null)
        {
            await next();
            return;
        }

        string controller = context.RouteData.Values["controller"]?.ToString();
        string action = context.RouteData.Values["action"]?.ToString();
        string title = metadata.Title ?? "";
        Enums_ActionType actionType = metadata.ActionType;
        bool isSaveLog = metadata.IsSaveLog;

        // اگر ModelState نامعتبر بود
        if (!context.ModelState.IsValid)
        {
            result.ResultTypeCode = -30;
            result.ResultMessageList.Add("خطا در انجام عملیات");
            foreach (var modelState in context.ModelState.Values)
                foreach (var error in modelState.Errors)
                    result.ResultMessageList.Add(error.ErrorMessage);

            context.Result = new OkObjectResult(result);
            return;
        }

        // اعتبارسنجی توکن کاربر
        var userIdClaim = _requestContext.UserId;
        if (!Guid.TryParse(userIdClaim, out var tokenId))
            tokenId = Guid.Empty;

        if (tokenId == Guid.Empty)
        {
            result.ResultTypeCode = 20;
            result.ResultMessageList.Add("کاربر گرامی لطفا مجدداً وارد شوید.");
            context.Result = new OkObjectResult(result);
            return;
        }

        // بررسی دسترسی
        var checkAccessModel = new CheckAccess_ParametersModel_ActionMethod
        {
            TokenId = tokenId,
            ControllerName = $"{controller}Controller",
            ActionName = action,
            MethodTitle = title,
            IsRefreshToken = false
        };

        // این خط رو در صورت نیاز دوباره فعال کن
        // result = new Authorization(_requestContext.JwtIssuer).haveAccessToMethodByTokenId(checkAccessModel);

        if (result.ResultTypeCode != 0)
        {
            context.Result = new OkObjectResult(result);
            return;
        }

        // تزریق اطلاعات کاربر به پارامتر ورودی اکشن
        var firstArg = context.ActionArguments.FirstOrDefault().Value;
        try
        {
            var argType = firstArg?.GetType();
            var userId = context.HttpContext.User.FindFirst("UserId")?.Value;
            if (Guid.TryParse(userId, out var guid))
            {
                argType?.GetProperty("CurrentUserRecordID")?.SetValue(firstArg, guid);
            }

            //argType?.GetProperty("CurrentUserRecordID")?.SetValue(firstArg, context.HttpContext.User.FindFirst("UserId")?.Value);
            argType?.GetProperty("ActionMethodNames")?.SetValue(firstArg, result.SelectedList.Select(a => a.ActionMethodName).ToList());
            argType?.GetProperty("IsAdmin")?.SetValue(firstArg, result.SelectedList.FirstOrDefault()?.IsAdmin ?? false);
        }
        catch { }

        var executedContext = await next();

        // ثبت لاگ
        try
        {
            var myResult = executedContext.Result as ObjectResult;
            dynamic response = myResult?.Value;

            if (((actionType != Enums_ActionType.GridSelect || response.ResultTypeCode != 0)
                 && (actionType != Enums_ActionType.ComboSelect || response.ResultTypeCode != 0))
                || isSaveLog)
            {
                var logService = new CallActionLogService(_requestContext);
                var logResult = await logService.InsertCallActionLogAsync(new Insert_ParametersModel_CallActionLog
                {
                    ActionMethodNames = new System.Collections.Generic.List<string> { "CallActionLogController_InsertCallActionLogAsync_Full" },
                    IsAdmin = true,
                    IsActive = true,
                    ActionType = actionType.ToString(),
                    TableEnName = controller,
                    CallActionLogEnName = action,
                    CallActionLogName = title,
                    CurrentUserRecordID = result.NewRowRecordID,
                    FinalResultTypeCode = response.ResultTypeCode,
                    RequestJson = Newtonsoft.Json.JsonConvert.SerializeObject(context.ActionArguments),
                    ResponseJson = Newtonsoft.Json.JsonConvert.SerializeObject(myResult?.Value)
                });

                if (response.ResultTypeCode != 0 && logResult.ResultTypeCode == 0)
                {
                    response.NewRowRecordID = logResult.NewRowRecordID;
                }

                if (response.ResultTypeCode != 0)
                {
                    response = new ReportTools(_requestContext).ConvertErrorToTechnicalAndPersian(response);
                    myResult.Value = response;
                }
            }
        }
        catch { }
    }
}
