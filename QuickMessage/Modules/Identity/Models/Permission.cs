namespace QuickMessage.Modules.Identity.Models;

/// <summary>
/// 权限定义类
/// </summary>
public static class Permission
{
    /// <summary>
    /// 系统管理权限
    /// </summary>
    public static class System
    {
        public const string Admin = "system.admin";
        public const string UserManagement = "system.user.management";
        public const string RoleManagement = "system.role.management";
        public const string Settings = "system.settings";
        public const string Logs = "system.logs";
    }
}
