namespace QuickMessage.Modules.Identity.Models
{
    /// <summary>
    /// 审计日志操作类型常量
    /// </summary>
    public static class AuditLogActions
    {
        // 认证相关
        public const string Login = "Login";
        public const string Logout = "Logout";
        public const string LoginFailed = "LoginFailed";
        public const string PasswordChanged = "PasswordChanged";
        public const string PasswordReset = "PasswordReset";
        public const string TokenGenerated = "TokenGenerated";
        public const string TokenRefreshed = "TokenRefreshed";
        public const string TokenRevoked = "TokenRevoked";

        // 用户管理
        public const string CreateUser = "CreateUser";
        public const string UpdateUser = "UpdateUser";
        public const string DeleteUser = "DeleteUser";
        public const string EnableUser = "EnableUser";
        public const string DisableUser = "DisableUser";
        public const string ResetUserPassword = "ResetUserPassword";
        public const string AssignUserRole = "AssignUserRole";
        public const string RemoveUserRole = "RemoveUserRole";

        // 角色管理
        public const string CreateRole = "CreateRole";
        public const string UpdateRole = "UpdateRole";
        public const string DeleteRole = "DeleteRole";
        public const string EnableRole = "EnableRole";
        public const string DisableRole = "DisableRole";
        public const string AssignRolePermission = "AssignRolePermission";
        public const string RemoveRolePermission = "RemoveRolePermission";

        // 权限管理
        public const string AssignPermission = "AssignPermission";
        public const string RemovePermission = "RemovePermission";
        public const string CheckPermission = "CheckPermission";

        // 系统操作
        public const string SystemStartup = "SystemStartup";
        public const string SystemShutdown = "SystemShutdown";
        public const string ConfigurationChanged = "ConfigurationChanged";
        public const string CacheCleared = "CacheCleared";
        public const string BackupCreated = "BackupCreated";
        public const string BackupRestored = "BackupRestored";

        // 数据操作
        public const string DataExport = "DataExport";
        public const string DataImport = "DataImport";
        public const string DataDeleted = "DataDeleted";
        public const string DataModified = "DataModified";
    }
}