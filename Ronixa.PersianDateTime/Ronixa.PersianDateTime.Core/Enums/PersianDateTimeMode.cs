namespace Ronixa.PersianDateTime.Core.Enums;

/// <summary>
///PersianDateTime.Now. انواع مد نمایش تاریخ شمسی در  
/// </summary>
public enum PersianDateTimeMode
{
    /// <summary>
    /// استفاده از تایم زون جاری
    /// </summary>
    System,
    /// <summary>
    /// استفاده از تایم زون شمسی
    /// </summary>
    PersianTimeZoneInfo,
    /// <summary>
    ///استفاده از Utc
    /// </summary>
    UtcOffset
}