using P_Model.SfnSystemModels;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false)]
public class AuthorizationMetadataAttribute : Attribute
{
    public string Title { get; }
    public Enums_ActionType ActionType { get; }
    public bool IsSaveLog { get; }

    public AuthorizationMetadataAttribute(string title, Enums_ActionType actionType, bool isSaveLog = false)
    {
        Title = title;
        ActionType = actionType;
        IsSaveLog = isSaveLog;
    }
}
