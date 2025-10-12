using System;
using System.Collections.Generic;

namespace QuickMessage.Modules.Identity.DTOs.Role
{
    /// <summary>
    /// 角色详细信息
    /// </summary>
    public class RoleDetail : RoleListItem
    {
        public List<string> Permissions { get; set; } = new List<string>();
        public List<object> Users { get; set; } = new List<object>();
    }
}