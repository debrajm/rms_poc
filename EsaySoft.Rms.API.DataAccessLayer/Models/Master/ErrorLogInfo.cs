using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master;

public class ErrorLogInfo : BaseEntity
{
    /// <summary>
    /// Id of Log
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Which type of log is it email,
    /// </summary>
    public string LogType { get; set; } = string.Empty;

    /// <summary>
    /// Get-set the application name
    /// </summary>
    public string ApplicationName { get; set; } = string.Empty;

    public long UserId { get; set; }

    /// <summary>
    /// Save information of the Process for which this log is for
    /// </summary>
    public string ProcessInfo { get; set; } = string.Empty;

    /// <summary>
    /// Message to be against a log entry
    /// </summary>
    public string LogMessage { get; set; } = string.Empty;

    /// <summary>
    /// Save error trace in the log
    /// </summary>
    public string LogTrace { get; set; } = string.Empty;

    public bool? IsArchived { get; set; }
    public string? PropertyName { get; set; }
}

