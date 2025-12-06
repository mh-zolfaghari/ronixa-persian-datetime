namespace Ronixa.PersianDateTime.Core;

/// <summary>
/// کلاس مدیریت تاریخ شمسی
/// </summary>
public class PersianDateTime
{
    private readonly static PersianCalendar _persianCalendar = new();
    private readonly static string[] _dayNames = ["شنبه", "یکشنبه", "دوشنبه", "سه شنبه", "چهارشنبه", "پنج شنبه", "جمعه"];
    private readonly static string[] _monthNames = ["فروردین", "اردیبهشت", "خرداد", "تیر", "مرداد", "شهریور", "مهر", "آبان", "آذر", "دی", "بهمن", "اسفند"];

    private const string AM = "ق.ظ";
    private const string PM = "ب.ظ";

    private static readonly PersianDateTimeMode Mode = PersianDateTimeMode.UtcOffset;
    private static readonly TimeSpan DaylightSavingTimeStart = TimeSpan.FromDays(1);
    private static readonly TimeSpan DaylightSavingTimeEnd = TimeSpan.FromDays(185);
    private static readonly TimeSpan DaylightSavingTime = TimeSpan.FromHours(1);
    private static readonly TimeSpan OffsetFromUtc = new(3, 30, 0);

    /// <summary>
    /// System.TimeZoneInfo دریافت تایم زون ایران و قرار دادن آن در آبجکت
    /// </summary>
    public static readonly TimeZoneInfo PersianTimeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById("Iran Standard Time");

    /// <summary>
    /// کم کردن 2 عدد تاریخ شمسی از همدیگر
    /// </summary>
    /// <param name="d1">تاریخ شمسی اولی</param>
    /// <param name="d2">تاریخ شمسی دومی</param>
    /// <returns>میزان فاصله ی بین این 2 تاریخ</returns>
    public static TimeSpan operator -(PersianDateTime d1, PersianDateTime d2) => d1.ToDateTime() - d2.ToDateTime();

    /// <summary>
    /// مقایسه 2 تا تاریخ شمسی با یکدیگر
    /// </summary>
    /// <param name="d1">تاریخ شمسی اولی</param>
    /// <param name="d2">تاریخ شمسی دومی</param>
    /// <returns>False چنانچه مقدار اولی بزرگتر باشد در غیر این صورت True </returns>
    public static bool operator >(PersianDateTime d1, PersianDateTime d2) => d1.ToDateTime() > d2.ToDateTime();

    /// <summary>
    /// مقایسه 2 تا تاریخ شمسی با یکدیگر   /// </summary>
    /// <param name="d1">تاریخ شمسی اولی</param>
    /// <param name="d2">تاریخ شمسی دومی</param>
    /// <returns>False چنانچه مقدار اولی بزرگتر و یا مساوی باشد در غیر این صورت True </returns>
    public static bool operator >=(PersianDateTime d1, PersianDateTime d2) => d1.ToDateTime() >= d2.ToDateTime();

    /// <summary>
    /// مقایسه 2 تا تاریخ شمسی با یکدیگر   
    /// </summary>
    /// <param name="d1">تاریخ شمسی اولی</param>
    /// <param name="d2">تاریخ شمسی دومی</param>
    /// <returns>False چنانچه مقدار اولی کوچکتر و یا مساوی باشد در غیر این صورت True </returns>
    public static bool operator <=(PersianDateTime d1, PersianDateTime d2) => d1.ToDateTime() <= d2.ToDateTime();

    /// <summary>
    /// کم کردن زمانی از تاریخ شمسی
    /// </summary>
    /// <param name="d">تاریخ شمسی</param>
    /// <param name="t">زمان</param>
    /// <returns>تاریخ شمسی کسر شده</returns>
    public static PersianDateTime operator -(PersianDateTime d, TimeSpan t) => new(d.ToDateTime() - t);

    /// <summary>
    /// اضافه کردن زمانی به تاریخ شمسی
    /// </summary>
    /// <param name="d">تاریخ شمسی</param>
    /// <param name="t">زمان</param>
    /// <returns>تاریخ شمسی اضافه شده</returns>
    public static PersianDateTime operator +(PersianDateTime d, TimeSpan t) => new(d.ToDateTime() + t);

    /// <summary>
    /// مقایسه 2 تا تاریخ شمسی با یکدیگر   
    /// </summary>
    /// <param name="d1">تاریخ شمسی اولی</param>
    /// <param name="d2">تاریخ شمسی دومی</param>
    /// <returns>False چنانچه مقدار اولی کوچکتر باشد در غیر این صورت True </returns>
    public static bool operator <(PersianDateTime d1, PersianDateTime d2) => d1.ToDateTime() < d2.ToDateTime();

    /// <summary>
    /// مقایسه 2 تا تاریخ شمسی با یکدیگر   
    /// </summary>
    /// <param name="d1">تاریخ شمسی اولی</param>
    /// <param name="d2">تاریخ شمسی دومی</param>
    /// <returns>False چنانچه مقدار اولی دقیقابا مقدار دومی یکسان باشد(هم در تاریخ و هم در زمان ) در غیر این صورت True </returns>
    public static bool operator ==(PersianDateTime d1, PersianDateTime d2)
    {
#pragma warning disable IDE0041 // Use 'is null' check
        if (ReferenceEquals(d1, null))
            return ReferenceEquals(d2, null);
#pragma warning restore IDE0041 // Use 'is null' check

#pragma warning disable IDE0041 // Use 'is null' check
        if (ReferenceEquals(d2, null))
            return false;
#pragma warning restore IDE0041 // Use 'is null' check

        return d1.ToDateTime() == d2.ToDateTime();
    }

    /// <summary>
    /// مقایسه 2 تا تاریخ شمسی با یکدیگر   
    /// </summary>
    /// <param name="d1">تاریخ شمسی اولی</param>
    /// <param name="d2">تاریخ شمسی دومی</param>
    /// <returns>False چنانچه مقدار اولی مخالف مقدار دوم باشد در غیر این صورت True </returns>
    public static bool operator !=(PersianDateTime d1, PersianDateTime d2) => !(d1 == d2);

    /// <summary>
    /// دریافت نام ماه درخواستی
    /// </summary>
    /// <param name="month">عدد ماه بین 1 تا 12</param>
    /// <returns>نام ماه درخواستی</returns>
    public static string GetMonthName(int month) => _monthNames[month + 1];

    /// <summary>
    /// دریافت نام روز درخواستی
    /// </summary>
    /// <param name="day">عدد روز بین 0 تا 6</param>
    /// <returns>نام روز درخواستی</returns>
    public static string GetDayName(int day) => _dayNames[day];

    /// <summary>
    /// تشخیص اینکه آیا سال جاری سال کبیسه هست یا خییر
    /// </summary>
    /// <param name="year">عدد سال ورودی بین 1 تا 9378</param>
    /// <returns>بلی ، در صورتی که سال درخواستی سال کبیسه باشد</returns>
    public static bool IsLeapYear(int year) => _persianCalendar.IsLeapYear(year);

    /// <summary>
    /// دریافت تعداد روزهای یک سال مشخص
    /// </summary>
    /// <param name="year">عدد سال ورودی بین 1 تا 9378</param>
    /// <returns>چنانچه سال معمولی باشد عدد 365 بازگردانده می شود در غیر این صورت 366</returns>
    public static int GetDaysInYear(int year) => _persianCalendar.GetDaysInYear(year);

    /// <summary>
    /// Returns the number of days in the specified month of the specified year.
    /// </summary>
    /// <param name="year">An integer from 1 through 9378 that represents the year.</param>
    /// <param name="month">An integer that represents the month, and ranges from 1 through 12.</param>
    /// <returns>The number of days in the specified month of the specified year.</returns>
    public static int GetDaysInMonth(int year, int month) => _persianCalendar.GetDaysInMonth(year, month);

    /// <summary>
    /// Gets a PersianDateTime object that is set to the current date and time in the persian calendar on this computer.
    /// </summary>
    public static PersianDateTime Now
    {
        get
        {
            switch (Mode)
            {
                case PersianDateTimeMode.System:
                    return new PersianDateTime(DateTime.Now);
                case PersianDateTimeMode.PersianTimeZoneInfo:
                    return new PersianDateTime(TimeZoneInfo.ConvertTime(DateTime.Now, PersianTimeZoneInfo));
                case PersianDateTimeMode.UtcOffset:
                    PersianDateTime now = new(DateTime.UtcNow.Add(OffsetFromUtc));
                    return now.IsInDaylightSavingTime ? now.Add(DaylightSavingTime) : now;
                default:
                    throw new NotSupportedException(Mode.ToString());
            }
        }
    }

    /// <summary>
    ///تبدیل تاریخ میلادی به شمسی
    /// </summary>
    /// <param name="miladiDate">تاریخ میلادی</param>
    public static PersianDateTime Parse(DateTime miladiDate) => new(miladiDate);

    /// <summary>
    /// Converts the specified string representation of a date to its PersianDateTime equivalent.
    /// </summary>
    /// <param name="persianDate">A string containing a date to convert.</param>
    public static PersianDateTime Parse(string persianDate) => Parse(persianDate, "0");

    /// <summary>
    /// Converts the specified string representation of a date and time to its PersianDateTime equivalent.
    /// </summary>
    /// <param name="persianDate">A string containing a date to convert.</param>
    /// <param name="time">A string containing a time to convert.</param>
    public static PersianDateTime Parse(string persianDate, string time) => new(int.Parse(persianDate.Replace("/", "")), int.Parse(time.Replace(":", "")));

    private readonly DateTime _dateTime;

    /// <summary>
    /// Gets the year component of the date represented by this instance.
    /// </summary>
    public int Year => _persianCalendar.GetYear(_dateTime);

    /// <summary>
    /// Gets the month component of the date represented by this instance.
    /// </summary>
    public int Month => _persianCalendar.GetMonth(_dateTime);

    /// <summary>
    /// Gets the day of the month represented by this instance.
    /// </summary>
    public int Day => _persianCalendar.GetDayOfMonth(_dateTime);

    /// <summary>
    /// Gets the hour component of the date represented by this instance.
    /// </summary>
    public int Hour => _dateTime.Hour;

    /// <summary>
    /// Gets the minute component of the date represented by this instance.
    /// </summary>
    public int Minute => _dateTime.Minute;

    /// <summary>
    /// Gets the seconds component of the date represented by this instance.
    /// </summary>
    public int Second => _dateTime.Second;

    /// <summary>
    /// Gets the milliseconds component of the date represented by this instance.
    /// </summary>
    public int Millisecond => _dateTime.Millisecond;

    /// <summary>
    /// Gets the number of ticks that represent the date and time of this instance.
    /// </summary>
    public long Ticks => _dateTime.Ticks;

    private bool IsInDaylightSavingTime
    {
        get
        {
            TimeSpan timeOfYear = TimeOfYear;
            return timeOfYear > DaylightSavingTimeStart && timeOfYear < DaylightSavingTimeEnd;
        }
    }

    /// <summary>
    /// Gets the time of day for this instance.
    /// </summary>
    public TimeSpan TimeOfDay => _dateTime.TimeOfDay;

    /// <summary>
    /// Gets the time of year for this instance.
    /// </summary>
    public TimeSpan TimeOfYear => this - FirstDayOfYear;

    /// <summary>
    /// Gets the time of month for this instance.
    /// </summary>
    public TimeSpan TimeOfMonth => this - FirstDayOfMonth;

    /// <summary>
    /// Gets the time of week for this instance.
    /// </summary>
    public TimeSpan TimeOfWeek => this - FirstDayOfWeek;

    /// <summary>
    /// Initializes a new instance of the PersianDateTime class to a specified dateTime.
    /// </summary>
    /// <param name="dateTime">A date and time in the Gregorian calendar.</param>
    public PersianDateTime(DateTime dateTime) => _dateTime = dateTime;

    /// <summary>
    /// Initializes a new instance of the PersianDateTime class to the specified persian date.
    /// </summary>
    /// <param name="persianDate">The persian date</param>
    public PersianDateTime(int persianDate)
        : this(persianDate, 0)
    {
    }

    /// <summary>
    /// Initializes a new instance of the PersianDateTime class to the specified persian date and time.
    /// </summary>
    /// <param name="persianDate">The persian date.</param>
    /// <param name="time">The time.</param>
    public PersianDateTime(int persianDate, short time)
        : this(persianDate, time * 100)
    {
    }

    /// <summary>
    /// Initializes a new instance of the PersianDateTime class to the specified persian date and time.
    /// </summary>
    /// <param name="persianDate">The persian date.</param>
    /// <param name="time">The time.</param>
    public PersianDateTime(int persianDate, int time)
    {
        int year = persianDate / 10000;
        int month = (persianDate / 100) % 100;
        int day = persianDate % 100;

        int hour = time / 10000;
        int minute = (time / 100) % 100;
        int second = time % 100;

        _dateTime = _persianCalendar.ToDateTime(year, month, day, hour, minute, second, 0);
    }

    /// <summary>
    /// Initializes a new instance of the PersianDateTime class to the specified year, month, and day.
    /// </summary>
    /// <param name="year">The year (1 through 9999).</param>
    /// <param name="month">The month (1 through 12).</param>
    /// <param name="day">The day (1 through the number of days in month).</param>
    public PersianDateTime(int year, int month, int day)
        : this(year, month, day, 0, 0, 0)
    {
    }

    /// <summary>
    /// Initializes a new instance of the PersianDateTime class to the specified year, month, day, hour, minute, and second.
    /// </summary>
    /// <param name="year">The year (1 through 9999).</param>
    /// <param name="month">The month (1 through 12).</param>
    /// <param name="day">The day (1 through the number of days in month).</param>
    /// <param name="hour">The hours (0 through 23).</param>
    /// <param name="minute">The minutes (0 through 59).</param>
    /// <param name="second">The seconds (0 through 59).</param>
    public PersianDateTime(int year, int month, int day, int hour, int minute, int second)
    {
        _dateTime = _persianCalendar.ToDateTime(year, month, day, hour, minute, second, 0);
    }

    /// <summary>
    /// Determines whether the year represented by this instance is a leap year. The number of days is 366 in a leap year.
    /// </summary>
    /// <returns>true if the year represented by this instance is a leap year; otherwise, false.</returns>
    public bool IsLeapYear() => _persianCalendar.IsLeapYear(Year);

    /// <summary>
    /// Returns the number of days in the year represented by this instance.
    /// </summary>
    public int DaysInYear => _persianCalendar.GetDaysInYear(Year);

    /// <summary>
    /// Returns the number of days in the month represented by this instance.
    /// </summary>
    public int DaysInMonth => _persianCalendar.GetDaysInMonth(Year, Month);

    /// <summary>
    /// Returns the week of the year that includes the date represented by this instance.
    /// </summary>
    /// <param name="rule">An enumeration value that defines a calendar week.</param>
    /// <returns>A positive integer that represents the week of the year that includes the date represented by this instance.</returns>
    public int GetWeekOfYear(CalendarWeekRule rule) => _persianCalendar.GetWeekOfYear(_dateTime, rule, System.DayOfWeek.Saturday);

    /// <summary>
    /// Gets the day of the year represented by this instance.
    /// </summary>
    public int DayOfYear => _persianCalendar.GetDayOfYear(_dateTime);

    /// <summary>
    /// Gets the day of the week represented by this instance.
    /// </summary>
    public int DayOfWeek => ((int)_dateTime.DayOfWeek + 1) % 7;

    /// <summary>
    /// Gets the name of the day of the week represented by this instance.
    /// </summary>
    public string DayName => _dayNames[DayOfWeek];

    /// <summary>
    /// Gets the name of the month represented by this instance.
    /// </summary>
    public string MonthName => _monthNames[Month - 1];

    /// <summary>
    /// Gets the date component of this instance.
    /// </summary>
    public PersianDateTime Date => new(_dateTime.Date);

    /// <summary>
    /// Gets the first day of the year represented by this instance.
    /// </summary>
    public PersianDateTime FirstDayOfYear => AddDays(-DayOfYear + 1).Date;

    /// <summary>
    /// Gets the last day of the year represented by this instance.
    /// </summary>
    public PersianDateTime LastDayOfYear => AddDays(DaysInYear - DayOfYear).Date;

    /// <summary>
    /// Gets the first day of the month represented by this instance.
    /// </summary>
    public PersianDateTime FirstDayOfMonth => AddDays(-Day + 1).Date;

    /// <summary>
    /// Gets the last day of the month represented by this instance.
    /// </summary>
    public PersianDateTime LastDayOfMonth => AddDays(DaysInMonth - Day).Date;

    /// <summary>
    /// Gets the first day of the week represented by this instance.
    /// </summary>
    public PersianDateTime FirstDayOfWeek => AddDays(-DayOfWeek).Date;

    /// <summary>
    /// Gets the last day of the week represented by this instance.
    /// </summary>
    public PersianDateTime LastDayOfWeek => AddDays(6 - DayOfWeek).Date;

    /// <summary>
    /// Returns a new PersianDateTime that adds the specified number of seconds to the value of this instance.
    /// </summary>
    /// <param name="value">A number of whole and fractional seconds. The value parameter can be negative or positive.</param>
    /// <returns>An object whose value is the sum of the date and time represented by this instance and the number of seconds represented by value.</returns>
    public PersianDateTime AddSeconds(double value) => new(_dateTime.AddSeconds(value));

    /// <summary>
    /// Returns a new PersianDateTime that adds the specified number of minutes to the value of this instance.
    /// </summary>
    /// <param name="value">A number of whole and fractional minutes. The value parameter can be negative or positive.</param>
    /// <returns>An object whose value is the sum of the date and time represented by this instance and the number of minutes represented by value.</returns>
    public PersianDateTime AddMinutes(double value) => new(_dateTime.AddMinutes(value));

    /// <summary>
    /// Returns a new PersianDateTime that adds the specified number of hours to the value of this instance.
    /// </summary>
    /// <param name="value">A number of whole and fractional hours. The value parameter can be negative or positive.</param>
    /// <returns>An object whose value is the sum of the date and time represented by this instance and the number of hours represented by value.</returns>
    public PersianDateTime AddHours(double value) => new(_dateTime.AddHours(value));

    /// <summary>
    /// Returns a new PersianDateTime that adds the specified number of years to the value of this instance.
    /// </summary>
    /// <param name="value">A number of years. The value parameter can be negative or positive.</param>
    /// <returns>An object whose value is the sum of the date and time represented by this instance and the number of years represented by value.</returns>
    public PersianDateTime AddYears(int value) => new PersianDateTime(Year + value, Month, Day).Add(TimeOfDay);

    /// <summary>
    /// Returns a new PersianDateTime that adds the specified number of months to the value of this instance.
    /// </summary>
    /// <param name="value">A number of months. The months parameter can be negative or positive.</param>
    /// <returns>An object whose value is the sum of the date and time represented by this instance and months.</returns>
    public PersianDateTime AddMonths(int value)
    {
        var months = Month + value;
        var newYear = Year + (months > 0 ? (months - 1) / 12 : months / 12 - 1);
        var newMonth = months > 0 ? (months - 1) % 12 + 1 : months % 12 + 12;
        var daysInNewMonth = GetDaysInMonth(newYear, newMonth);
        var newDay = daysInNewMonth < Day ? daysInNewMonth : Day;

        return new PersianDateTime(newYear, newMonth, newDay).Add(TimeOfDay);
    }

    /// <summary>
    /// Returns a new PersianDateTime that adds the specified number of days to the value of this instance.
    /// </summary>
    /// <param name="value">A number of whole and fractional days. The value parameter can be negative or positive.</param>
    /// <returns>An object whose value is the sum of the date and time represented by this instance and the number of days represented by value.</returns>
    public PersianDateTime AddDays(double value) => new(_dateTime.AddDays(value));

    /// <summary>
    /// Returns a new PersianDateTime that adds the value of the specified System.TimeSpan to the value of this instance.
    /// </summary>
    /// <param name="value">A positive or negative time interval.</param>
    /// <returns>An object whose value is the sum of the date and time represented by this instance and the time interval represented by value.</returns>
    public PersianDateTime Add(TimeSpan value) => new(_dateTime.Add(value));

    /// <summary>
    /// Returns a System.DateTime object that is set to the date and time represented by this instance.
    /// </summary>
    /// <returns>A System.DateTime object that is set to the date and time represented by this instance</returns>
    public DateTime ToDateTime() => _dateTime;

    /// <summary>
    /// Converts the date represented by this instance to an equivalent 32-bit signed integer.
    /// </summary>
    /// <returns>n 32-bit signed integer equivalent to the date represented by this instance.</returns>
    public int ToInt() => int.Parse(Year.ToString() + Month.ToString().PadLeft(2, '0') + Day.ToString().PadLeft(2, '0'));

    /// <summary>
    /// Converts the value of the current PersianDateTime object to its equivalent string representation.
    /// </summary>
    /// <returns>A string representation of the value of the current PersianDateTime object.</returns>
    public override string ToString() => ToString(PersianDateTimeFormat.DateTime);

    /// <summary>
    /// Converts the value of the current PersianDateTime object to its equivalent string representation using the specified format.
    /// </summary>
    /// <param name="format">A custom date and time format string.</param>
    /// <returns>A string representation of value of the current PersianDateTime object as specified by format.</returns>
    public string ToString(string format)
    {
        string towDigitYear = (Year % 100).ToString();
        string month = Month.ToString();
        string day = Day.ToString();
        string fullHour = Hour.ToString();
        string hour = (Hour % 12 == 0 ? 12 : Hour % 12).ToString();
        string minute = Minute.ToString();
        string second = Second.ToString();
        string dayPart = Hour >= 12 ? PM : AM;

        return format.Replace("yyyy", Year.ToString())
                     .Replace("yy", towDigitYear.PadLeft(2, '0'))
                     .Replace("y", towDigitYear)
                     .Replace("MMMM", MonthName)
                     .Replace("MM", month.PadLeft(2, '0'))
                     .Replace("M", month)
                     .Replace("dddd", DayName)
                     .Replace("ddd", DayName[0].ToString())
                     .Replace("dd", day.PadLeft(2, '0'))
                     .Replace("d", day)
                     .Replace("HH", fullHour.PadLeft(2, '0'))
                     .Replace("H", fullHour.ToString())
                     .Replace("hh", hour.PadLeft(2, '0'))
                     .Replace("h", hour.ToString())
                     .Replace("mm", minute.PadLeft(2, '0'))
                     .Replace("m", minute.ToString())
                     .Replace("ss", second.PadLeft(2, '0'))
                     .Replace("s", second)
                     .Replace("tt", dayPart)
                     .Replace('t', dayPart[0]);
    }

    /// <summary>
    /// Converts the value of the current PersianDateTime object to its equivalent string representation using the specified format.
    /// </summary>
    /// <param name="format">A persian date and time format string.</param>
    /// <returns>A string representation of value of the current PersianDateTime object as specified by format.</returns>
    public string ToString(PersianDateTimeFormat format)
    {
        return format switch
        {
            PersianDateTimeFormat.Date => $"{Year}/{Month.ToString().PadLeft(2, '0')}/{Day.ToString().PadLeft(2, '0')}",
            PersianDateTimeFormat.DateTime => $"{ToString(PersianDateTimeFormat.Date)} {TimeOfDay.ToHHMMSS()}",
            PersianDateTimeFormat.DateShortTime => $"{ToString(PersianDateTimeFormat.Date)} {TimeOfDay.ToHHMM()}",
            PersianDateTimeFormat.LongDate => $"{DayName} {Day} {MonthName}",
            PersianDateTimeFormat.LongDateFullTime => $"{DayName} {Day} {MonthName} ساعت {TimeOfDay.ToHHMMSS()}",
            PersianDateTimeFormat.LongDateLongTime => $"{DayName} {Day} {MonthName} ساعت {TimeOfDay.ToHHMM()}",
            PersianDateTimeFormat.ShortDateShortTime => $"{Day} {MonthName} {TimeOfDay.ToHHMM()}",
            PersianDateTimeFormat.FullDate => $"{DayName} {Day} {MonthName} {Year}",
            PersianDateTimeFormat.FullDateLongTime => $"{DayName} {Day} {MonthName} {Year} ساعت {TimeOfDay.ToHHMM()}",
            PersianDateTimeFormat.FullDateFullTime => $"{DayName} {Day} {MonthName} {Year} ساعت {TimeOfDay.ToHHMMSS()}",
            _ => throw new NotImplementedException(format.ToString()),
        };
    }

    /// <summary>
    /// Returns the hash code for this instance.
    /// </summary>
    /// <returns>A 32-bit signed integer hash code.</returns>
    public override int GetHashCode() => _dateTime.GetHashCode();

    /// <summary>
    /// Returns a value indicating whether this instance is equal to a specified object.
    /// </summary>
    /// <param name="obj">An object to compare to this instance.</param>
    /// <returns>true if value is an instance of PersianDateTime and equals the value of this instance; otherwise, false.</returns>
#pragma warning disable CS8765 // Nullability of type of parameter doesn't match overridden member (possibly because of nullability attributes).
#pragma warning disable CS8604 // Possible null reference argument.
    public override bool Equals(object obj) => Equals(obj as PersianDateTime);
#pragma warning restore CS8604 // Possible null reference argument.
#pragma warning restore CS8765 // Nullability of type of parameter doesn't match overridden member (possibly because of nullability attributes).

    /// <summary>
    /// Returns a value indicating whether this instance is equal to the specified PersianDateTime instance.
    /// </summary>
    /// <param name="value">A PersianDateTime instance to compare to this instance.</param>
    /// <returns>true if the value parameter equals the value of this instance; otherwise, false.</returns>
    public bool Equals(PersianDateTime value)
    {
#pragma warning disable IDE0041 // Use 'is null' check
        if (ReferenceEquals(value, null))
        {
            return false;
        }
#pragma warning restore IDE0041 // Use 'is null' check
        return _dateTime.Equals(value._dateTime);
    }


    /// <summary>
    /// بازگرداندن میزان زمان گذشته از تاریخ ارسالی به فارسی
    /// </summary>
    /// <param name="dateTime">تاریخ ورودی به میلادی</param>
    /// <returns>بازگرداندن میزان زمان گذشته از تاریخ ارسالی به فارسی مانند یک دقیقه قبل</returns>
    public static string GetRelativeTime(DateTime dateTime)
    {
        const int SECOND = 1;
        const int MINUTE = 60 * SECOND;
        const int HOUR = 60 * MINUTE;
        const int DAY = 24 * HOUR;
        const int MONTH = 30 * DAY;

        var ts = new TimeSpan(DateTime.Now.Ticks - dateTime.Ticks);
        double delta = Math.Abs(ts.TotalSeconds);
        if (delta < 1 * MINUTE)
            return ts.Seconds == 1 ? "لحظه ای قبل" : ts.Seconds + " ثانیه قبل";

        if (delta < 2 * MINUTE)
            return "یک دقیقه قبل";

        if (delta < 45 * MINUTE)
            return ts.Minutes + " دقیقه قبل";

        if (delta < 90 * MINUTE)
            return "یک ساعت قبل";

        if (delta < 24 * HOUR)
            return ts.Hours + " ساعت قبل";

        if (delta < 48 * HOUR)
            return "دیروز";

        if (delta < 30 * DAY)
            return ts.Days + " روز قبل";

        if (delta < 12 * MONTH)
        {
            int months = Convert.ToInt32(Math.Floor((double)ts.Days / 30));
            return months <= 1 ? "یک ماه قبل" : months + " ماه قبل";
        }

        int years = Convert.ToInt32(Math.Floor((double)ts.Days / 365));
        return years <= 1 ? "یک سال قبل" : years + " سال قبل";
    }
}
