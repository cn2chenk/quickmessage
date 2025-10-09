namespace QuickMessage.Infrastructure.Common.Utils;

/// <summary>
/// ID 生成器，用于生成唯一标识符（基于 Snowflake 算法）。
/// </summary>
public class IdGenerator
{
    /// <summary>
    /// 起始时间戳（毫秒），用于生成ID的时间基准。2021-01-01 UTC。
    /// </summary>
    private static readonly long Twepoch = 1609459200000L;

    /// <summary>
    /// 数据中心ID占用的比特数（5位，支持0-31）。
    /// </summary>
    private static readonly int DataCenterIdBits = 5;

    /// <summary>
    /// 机器ID占用的比特数（5位，支持0-31）。
    /// </summary>
    private static readonly int MachineIdBits = 5;

    /// <summary>
    /// 序列号占用的比特数（12位，支持0-4095）。
    /// </summary>
    private static readonly int SequenceBits = 12;

    /// <summary>
    /// 数据中心ID的最大值。
    /// </summary>
    private static readonly long MaxDataCenterId = -1L ^ (-1L << DataCenterIdBits);

    /// <summary>
    /// 机器ID的最大值。
    /// </summary>
    private static readonly long MaxMachineId = -1L ^ (-1L << MachineIdBits);

    /// <summary>
    /// 序列号的最大值。
    /// </summary>
    private static readonly long MaxSequence = -1L ^ (-1L << SequenceBits);

    /// <summary>
    /// 时间戳左移位数（22位）。
    /// </summary>
    private static readonly int TimestampLeftShift = DataCenterIdBits + MachineIdBits + SequenceBits;

    /// <summary>
    /// 数据中心ID左移位数（17位）。
    /// </summary>
    private static readonly int DataCenterIdShift = MachineIdBits + SequenceBits;

    /// <summary>
    /// 机器ID左移位数（12位）。
    /// </summary>
    private static readonly int MachineIdShift = SequenceBits;

    /// <summary>
    /// 上一次生成ID的时间戳。
    /// </summary>
    private static long _lastTimestamp = -1L;

    /// <summary>
    /// 当前毫秒内的序列号。
    /// </summary>
    private static long _sequence = 0L;

    /// <summary>
    /// 线程锁，保证并发安全。
    /// </summary>
    private static readonly object _lock = new object();

    /// <summary>
    /// 当前实例的数据中心ID。
    /// </summary>
    private static readonly int DataCenterId = Configuration.SystemSettings.DataCenterId;

    /// <summary>
    /// 当前实例的机器ID。
    /// </summary>
    private static readonly int MachineId = Configuration.SystemSettings.MachineId;

    /// <summary>
    /// 静态构造函数，校验数据中心ID和机器ID的合法性。
    /// </summary>
    static IdGenerator()
    {
        if (DataCenterId > MaxDataCenterId || DataCenterId < 0)
        {
            throw new ArgumentException($"DataCenterId must be between 0 and {MaxDataCenterId}");
        }
        if (MachineId > MaxMachineId || MachineId < 0)
        {
            throw new ArgumentException($"MachineId must be between 0 and {MaxMachineId}");
        }
    }

    /// <summary>
    /// 生成一个新的唯一ID（基于Snowflake算法）。
    /// 结构：41位时间戳 + 5位数据中心ID + 5位机器ID + 12位序列号。
    /// </summary>
    /// <returns>唯一ID字符串</returns>
    public static string GenerateId()
    {
        lock (_lock)
        {
            long timestamp = GetCurrentTimestamp();

            // 如果系统时钟回拨，抛出异常
            if (timestamp < _lastTimestamp)
            {
                throw new Exception("Clock moved backwards. Refusing to generate id");
            }

            if (timestamp == _lastTimestamp)
            {
                // 同一毫秒内，序列号自增
                _sequence = (_sequence + 1) & MaxSequence;
                if (_sequence == 0)
                {
                    // 序列号溢出，等待下一毫秒
                    timestamp = WaitNextMillis(_lastTimestamp);
                }
            }
            else
            {
                // 新的毫秒，序列号重置
                _sequence = 0;
            }

            _lastTimestamp = timestamp;

            // 组装ID
            long id = ((timestamp - Twepoch) << TimestampLeftShift)
                      | ((long)DataCenterId << DataCenterIdShift)
                      | ((long)MachineId << MachineIdShift)
                      | _sequence;
            return id.ToString();
        }
    }

    /// <summary>
    /// 获取全局统一时区（东八区）当前时间的毫秒数。
    /// </summary>
    /// <returns>当前时间戳（毫秒，东八区）</returns>
    private static long GetCurrentTimestamp()
    {
        // 使用 DateTimeUtils.Now 保证全局统一时区
        return (long)(DateTimeUtils.Now - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddHours(DateTimeUtils.TimeZone)).TotalMilliseconds;
    }

    /// <summary>
    /// 等待直到下一个毫秒。
    /// </summary>
    /// <param name="lastTimestamp">上一次的时间戳</param>
    /// <returns>新的时间戳（大于lastTimestamp）</returns>
    private static long WaitNextMillis(long lastTimestamp)
    {
        long timestamp = GetCurrentTimestamp();
        while (timestamp <= lastTimestamp)
        {
            Thread.SpinWait(1); // 减少CPU占用
            timestamp = GetCurrentTimestamp();
        }
        return timestamp;
    }
}
