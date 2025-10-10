using QuickMessage.Infrastructure.Common.Utils;

namespace QuickMessage.Infrastructure.Common.Models;

/// <summary>
/// API响应基类
/// </summary>
public class ApiResponse
{
    /// <summary>
    /// 响应ID
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// 是否成功
    /// </summary>
    public bool IsSuccess { get; set; }

    /// <summary>
    /// 消息
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// 时间戳
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTimeUtils.Now;

    /// <summary>
    /// 错误详情
    /// </summary>
    public object? Errors { get; set; }

    /// <summary>
    /// 创建成功响应
    /// </summary>
    public static ApiResponse Success(string message = "操作成功")
    {
        return new ApiResponse { IsSuccess = true, Message = message };
    }

    /// <summary>
    /// 创建失败响应
    /// </summary>
    public static ApiResponse Failed(string message = "操作失败", object? errors = null)
    {
        return new ApiResponse { IsSuccess = false, Message = message, Errors = errors };
    }
}

/// <summary>
/// API响应泛型类
/// </summary>
/// <typeparam name="T"></typeparam>
public class ApiResponse<T> : ApiResponse
{
    /// <summary>
    /// 数据
    /// </summary>
    public T? Data { get; set; }

    /// <summary>
    /// 创建成功响应
    /// </summary>
    public static ApiResponse<T> Success(T data, string message = "操作成功")
    {
        return new ApiResponse<T> { IsSuccess = true, Message = message, Data = data };
    }

    /// <summary>
    /// 创建失败响应
    /// </summary>
    public static new ApiResponse<T> Failed(string message = "操作失败", object? errors = null)
    {
        return new ApiResponse<T> { IsSuccess = false, Message = message, Errors = errors };
    }
}
