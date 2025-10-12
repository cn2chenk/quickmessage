using System;
using System.Collections.Generic;

namespace QuickMessage.Modules.Identity.DTOs.User
{
    /// <summary>
    /// 用户详细信息
    /// </summary>
    public class UserDetail : UserListItem
    {
        public DateTime? UpdatedAt { get; set; }
        public string Remark { get; set; } = string.Empty;
        public List<string> Roles { get; set; } = new List<string>();
        public List<string> Permissions { get; set; } = new List<string>();
    }
}