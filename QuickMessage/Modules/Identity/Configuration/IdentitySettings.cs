namespace QuickMessage.Modules.Identity.Configuration
{
    /// <summary>
    /// 身份认证模块配置设置
    /// </summary>
    public class IdentitySettings
    {
        /// <summary>
        /// 是否允许用户注册
        /// 默认值：true
        /// </summary>
        public bool AllowUserRegistration { get; set; } = true;
    }
}