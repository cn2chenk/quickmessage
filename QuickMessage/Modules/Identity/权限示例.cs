// ==================== 第一步：定义权限常量 ====================
// 文件路径：QuickMessage.Modules.Message/Permissions/MessagePermissions.cs

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuickMessage.Modules.Identity.Attributes;
using QuickMessage.Modules.Identity.Extensions;
using QuickMessage.Modules.Identity.Models;
using QuickMessage.Modules.Identity.Permissions;
using QuickMessage.Modules.Message.Permissions;

namespace QuickMessage.Modules.Message.Permissions
{
    /// <summary>
    /// 消息模块权限常量定义
    /// </summary>
    public static class MessagePermissions
    {
        /// <summary>
        /// 消息发送相关权限
        /// </summary>
        public static class Send
        {
            private const string GroupName = "message.send";

            /// <summary>
            /// 发送文本消息
            /// </summary>
            public const string Text = GroupName + ".text";

            /// <summary>
            /// 发送图片消息
            /// </summary>
            public const string Image = GroupName + ".image";

            /// <summary>
            /// 发送文件消息
            /// </summary>
            public const string File = GroupName + ".file";

            /// <summary>
            /// 发送语音消息
            /// </summary>
            public const string Voice = GroupName + ".voice";

            /// <summary>
            /// 发送视频消息
            /// </summary>
            public const string Video = GroupName + ".video";

            /// <summary>
            /// 发送群发消息
            /// </summary>
            public const string Broadcast = GroupName + ".broadcast";
        }

        /// <summary>
        /// 消息接收相关权限
        /// </summary>
        public static class Receive
        {
            private const string GroupName = "message.receive";

            /// <summary>
            /// 接收消息
            /// </summary>
            public const string Basic = GroupName + ".basic";

            /// <summary>
            /// 接收离线消息
            /// </summary>
            public const string Offline = GroupName + ".offline";
        }

        /// <summary>
        /// 消息管理相关权限
        /// </summary>
        public static class Manage
        {
            private const string GroupName = "message.manage";

            /// <summary>
            /// 查看消息记录
            /// </summary>
            public const string View = GroupName + ".view";

            /// <summary>
            /// 撤回消息
            /// </summary>
            public const string Recall = GroupName + ".recall";

            /// <summary>
            /// 删除消息
            /// </summary>
            public const string Delete = GroupName + ".delete";

            /// <summary>
            /// 导出消息记录
            /// </summary>
            public const string Export = GroupName + ".export";

            /// <summary>
            /// 监控所有消息（管理员功能）
            /// </summary>
            public const string Monitor = GroupName + ".monitor";
        }

        /// <summary>
        /// 群组管理相关权限
        /// </summary>
        public static class Group
        {
            private const string GroupName = "message.group";

            /// <summary>
            /// 创建群组
            /// </summary>
            public const string Create = GroupName + ".create";

            /// <summary>
            /// 解散群组
            /// </summary>
            public const string Dismiss = GroupName + ".dismiss";

            /// <summary>
            /// 邀请成员
            /// </summary>
            public const string InviteMembers = GroupName + ".invite_members";

            /// <summary>
            /// 移除成员
            /// </summary>
            public const string RemoveMembers = GroupName + ".remove_members";

            /// <summary>
            /// 设置管理员
            /// </summary>
            public const string SetAdmin = GroupName + ".set_admin";
        }
    }
}

// ==================== 第二步：实现权限提供者 ====================
// 文件路径：QuickMessage.Modules.Message/Permissions/MessagePermissionProvider.cs


namespace QuickMessage.Modules.Message.Permissions
{
    /// <summary>
    /// 消息模块权限提供者
    /// 向系统注册消息模块的所有权限
    /// </summary>
    public class MessagePermissionProvider : IPermissionProvider
    {
        /// <summary>
        /// 权限分组标识
        /// </summary>
        public string Group => "Message";

        /// <summary>
        /// 分组显示名称
        /// </summary>
        public string GroupDisplayName => "消息管理";

        /// <summary>
        /// 优先级（普通业务模块）
        /// </summary>
        public int Priority => 50;

        /// <summary>
        /// 获取所有权限字符串
        /// </summary>
        public IEnumerable<string> GetPermissions()
        {
            return GetPermissionDescriptors().Select(p => p.Name);
        }

        /// <summary>
        /// 获取权限详细描述信息
        /// </summary>
        public IEnumerable<PermissionDescriptor> GetPermissionDescriptors()
        {
            return new List<PermissionDescriptor>
            {
                // 消息发送权限
                new PermissionDescriptor
                {
                    Name = MessagePermissions.Send.Text,
                    DisplayName = "发送文本消息",
                    Description = "允许用户发送文本消息",
                    Group = Group,
                    Order = 1
                },
                new PermissionDescriptor
                {
                    Name = MessagePermissions.Send.Image,
                    DisplayName = "发送图片消息",
                    Description = "允许用户发送图片消息",
                    Group = Group,
                    Order = 2
                },
                new PermissionDescriptor
                {
                    Name = MessagePermissions.Send.File,
                    DisplayName = "发送文件消息",
                    Description = "允许用户发送文件消息",
                    Group = Group,
                    Order = 3
                },
                new PermissionDescriptor
                {
                    Name = MessagePermissions.Send.Voice,
                    DisplayName = "发送语音消息",
                    Description = "允许用户发送语音消息",
                    Group = Group,
                    Order = 4
                },
                new PermissionDescriptor
                {
                    Name = MessagePermissions.Send.Video,
                    DisplayName = "发送视频消息",
                    Description = "允许用户发送视频消息",
                    Group = Group,
                    Order = 5
                },
                new PermissionDescriptor
                {
                    Name = MessagePermissions.Send.Broadcast,
                    DisplayName = "发送群发消息",
                    Description = "允许用户发送群发消息（批量发送）",
                    Group = Group,
                    Order = 6
                },

                // 消息接收权限
                new PermissionDescriptor
                {
                    Name = MessagePermissions.Receive.Basic,
                    DisplayName = "接收消息",
                    Description = "允许用户接收消息",
                    Group = Group,
                    Order = 10
                },
                new PermissionDescriptor
                {
                    Name = MessagePermissions.Receive.Offline,
                    DisplayName = "接收离线消息",
                    Description = "允许用户接收离线消息",
                    Group = Group,
                    Order = 11
                },

                // 消息管理权限
                new PermissionDescriptor
                {
                    Name = MessagePermissions.Manage.View,
                    DisplayName = "查看消息记录",
                    Description = "允许查看历史消息记录",
                    Group = Group,
                    Order = 20
                },
                new PermissionDescriptor
                {
                    Name = MessagePermissions.Manage.Recall,
                    DisplayName = "撤回消息",
                    Description = "允许撤回已发送的消息",
                    Group = Group,
                    Order = 21
                },
                new PermissionDescriptor
                {
                    Name = MessagePermissions.Manage.Delete,
                    DisplayName = "删除消息",
                    Description = "允许删除消息记录",
                    Group = Group,
                    Order = 22
                },
                new PermissionDescriptor
                {
                    Name = MessagePermissions.Manage.Export,
                    DisplayName = "导出消息记录",
                    Description = "允许导出消息记录数据",
                    Group = Group,
                    Order = 23
                },
                new PermissionDescriptor
                {
                    Name = MessagePermissions.Manage.Monitor,
                    DisplayName = "监控所有消息",
                    Description = "管理员权限：监控查看所有用户的消息",
                    Group = Group,
                    IsAssignable = false, // 敏感权限，不可通过界面分配
                    Order = 24
                },

                // 群组管理权限
                new PermissionDescriptor
                {
                    Name = MessagePermissions.Group.Create,
                    DisplayName = "创建群组",
                    Description = "允许创建消息群组",
                    Group = Group,
                    Order = 30
                },
                new PermissionDescriptor
                {
                    Name = MessagePermissions.Group.Dismiss,
                    DisplayName = "解散群组",
                    Description = "允许解散群组（群主权限）",
                    Group = Group,
                    Order = 31
                },
                new PermissionDescriptor
                {
                    Name = MessagePermissions.Group.InviteMembers,
                    DisplayName = "邀请群成员",
                    Description = "允许邀请新成员加入群组",
                    Group = Group,
                    Order = 32
                },
                new PermissionDescriptor
                {
                    Name = MessagePermissions.Group.RemoveMembers,
                    DisplayName = "移除群成员",
                    Description = "允许将成员移出群组",
                    Group = Group,
                    Order = 33
                },
                new PermissionDescriptor
                {
                    Name = MessagePermissions.Group.SetAdmin,
                    DisplayName = "设置群管理员",
                    Description = "允许设置或取消群管理员",
                    Group = Group,
                    Order = 34
                }
            };
        }
    }
}

// ==================== 第三步：在模块中注册权限 ====================
// 文件路径：QuickMessage.Modules.Message/Extensions/MessageModuleExtensions.cs


namespace QuickMessage.Modules.Message.Extensions
{
    /// <summary>
    /// 消息模块服务注册扩展
    /// </summary>
    public static class MessageModuleExtensions
    {
        /// <summary>
        /// 注册消息模块
        /// </summary>
        /// <param name="services">服务集合</param>
        /// <returns>服务集合</returns>
        public static IServiceCollection AddMessageModule(this IServiceCollection services)
        {
            // 1. 注册消息模块的权限提供者
            services.AddPermissionProvider<MessagePermissionProvider>();

            // 2. 注册消息模块的其他服务
            // services.AddScoped<IMessageService, MessageService>();
            // services.AddScoped<IGroupService, GroupService>();
            // ... 其他服务注册

            return services;
        }
    }
}

// ==================== 第四步：在控制器中使用权限验证 ====================
// 文件路径：QuickMessage.Modules.Message/Controllers/MessageController.cs


namespace QuickMessage.Modules.Message.Controllers
{
    /// <summary>
    /// 消息控制器
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // 需要登录
    public class MessageController : ControllerBase
    {
        /// <summary>
        /// 发送文本消息
        /// 需要权限：message.send.text
        /// </summary>
        [HttpPost("send/text")]
        [RequirePermission(MessagePermissions.Send.Text)]
        public async Task<IActionResult> SendTextMessage([FromBody] SendTextMessageRequest request)
        {
            // 实现发送文本消息逻辑
            return Ok(new { success = true, message = "消息发送成功" });
        }

        /// <summary>
        /// 发送图片消息
        /// 需要权限：message.send.image
        /// </summary>
        [HttpPost("send/image")]
        [RequirePermission(MessagePermissions.Send.Image)]
        public async Task<IActionResult> SendImageMessage([FromBody] SendImageMessageRequest request)
        {
            // 实现发送图片消息逻辑
            return Ok(new { success = true, message = "图片发送成功" });
        }

        /// <summary>
        /// 查看消息记录
        /// 需要权限：message.manage.view
        /// </summary>
        [HttpGet("history")]
        [RequirePermission(MessagePermissions.Manage.View)]
        public async Task<IActionResult> GetMessageHistory([FromQuery] string userId, [FromQuery] int page = 1)
        {
            // 实现查看消息记录逻辑
            return Ok(new { data = new { }, total = 0 });
        }

        /// <summary>
        /// 撤回消息
        /// 需要权限：message.manage.recall
        /// </summary>
        [HttpPost("recall/{messageId}")]
        [RequirePermission(MessagePermissions.Manage.Recall)]
        public async Task<IActionResult> RecallMessage(string messageId)
        {
            // 实现撤回消息逻辑
            return Ok(new { success = true, message = "消息已撤回" });
        }

        /// <summary>
        /// 导出消息记录
        /// 需要权限：message.manage.export
        /// </summary>
        [HttpGet("export")]
        [RequirePermission(MessagePermissions.Manage.Export)]
        public async Task<IActionResult> ExportMessages([FromQuery] ExportRequest request)
        {
            // 实现导出消息记录逻辑
            return File(new byte[0], "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "messages.xlsx");
        }

        /// <summary>
        /// 创建群组
        /// 需要权限：message.group.create
        /// </summary>
        [HttpPost("group/create")]
        [RequirePermission(MessagePermissions.Group.Create)]
        public async Task<IActionResult> CreateGroup([FromBody] CreateGroupRequest request)
        {
            // 实现创建群组逻辑
            return Ok(new { success = true, groupId = "group_123" });
        }

        /// <summary>
        /// 邀请成员加入群组
        /// 需要权限：message.group.invite_members
        /// </summary>
        [HttpPost("group/{groupId}/invite")]
        [RequirePermission(MessagePermissions.Group.InviteMembers)]
        public async Task<IActionResult> InviteMembers(string groupId, [FromBody] InviteMembersRequest request)
        {
            // 实现邀请成员逻辑
            return Ok(new { success = true, message = "邀请成功" });
        }

        /// <summary>
        /// 监控所有消息（管理员功能）
        /// 需要满足以下任一权限：
        /// 1. message.manage.monitor（消息监控权限）
        /// 2. identity.system.admin（系统管理员）
        /// </summary>
        [HttpGet("monitor")]
        [RequirePermission(MessagePermissions.Manage.Monitor,
            MatchMode = PermissionMatchMode.Any)]
        public async Task<IActionResult> MonitorAllMessages([FromQuery] int page = 1)
        {
            // 实现监控所有消息逻辑
            return Ok(new { data = new { }, total = 0 });
        }
    }

    // 请求模型定义
    public class SendTextMessageRequest { }
    public class SendImageMessageRequest { }
    public class ExportRequest { }
    public class CreateGroupRequest { }
    public class InviteMembersRequest { }
}