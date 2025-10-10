namespace QuickMessage.Modules.Identity.Permissions
{
    /// <summary>
    /// 身份认证模块权限常量定义
    /// 集中管理所有权限字符串，避免硬编码
    /// </summary>
    public static class IdentityPermissions
    {
        /// <summary>
        /// 用户管理相关权限
        /// </summary>
        public static class Users
        {
            private const string GroupName = "identity.users";

            /// <summary>
            /// 查看用户
            /// </summary>
            public const string View = GroupName + ".view";

            /// <summary>
            /// 创建用户
            /// </summary>
            public const string Create = GroupName + ".create";

            /// <summary>
            /// 编辑用户
            /// </summary>
            public const string Edit = GroupName + ".edit";

            /// <summary>
            /// 删除用户
            /// </summary>
            public const string Delete = GroupName + ".delete";

            /// <summary>
            /// 重置用户密码
            /// </summary>
            public const string ResetPassword = GroupName + ".reset_password";

            /// <summary>
            /// 禁用/启用用户
            /// </summary>
            public const string Disable = GroupName + ".disable";
        }

        /// <summary>
        /// 角色管理相关权限
        /// </summary>
        public static class Roles
        {
            private const string GroupName = "identity.roles";

            /// <summary>
            /// 查看角色
            /// </summary>
            public const string View = GroupName + ".view";

            /// <summary>
            /// 创建角色
            /// </summary>
            public const string Create = GroupName + ".create";

            /// <summary>
            /// 编辑角色
            /// </summary>
            public const string Edit = GroupName + ".edit";

            /// <summary>
            /// 删除角色
            /// </summary>
            public const string Delete = GroupName + ".delete";

            /// <summary>
            /// 为角色分配权限
            /// </summary>
            public const string AssignPermissions = GroupName + ".assign_permissions";
        }

        /// <summary>
        /// 权限管理相关权限
        /// </summary>
        public static class Permissions
        {
            private const string GroupName = "identity.permissions";

            /// <summary>
            /// 查看权限列表
            /// </summary>
            public const string View = GroupName + ".view";

            /// <summary>
            /// 分配权限
            /// </summary>
            public const string Assign = GroupName + ".assign";
        }

        /// <summary>
        /// 系统级权限
        /// </summary>
        public static class System
        {
            private const string GroupName = "identity.system";

            /// <summary>
            /// 系统管理员权限（拥有所有权限）
            /// </summary>
            public const string Admin = GroupName + ".admin";
        }

        /// <summary>
        /// 审计日志相关权限
        /// </summary>
        public static class AuditLogs
        {
            private const string GroupName = "identity.audit_logs";

            /// <summary>
            /// 查看审计日志
            /// </summary>
            public const string View = GroupName + ".view";

            /// <summary>
            /// 导出审计日志
            /// </summary>
            public const string Export = GroupName + ".export";
        }
    }
}