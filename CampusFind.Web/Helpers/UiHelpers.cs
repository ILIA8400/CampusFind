using CampusFind.Core.Entities;
using CampusFind.Core.Enums;
using System.Globalization;

namespace CampusFind.Web.Helpers;

/// <summary>
/// Presentation helpers shared across views: Jalali (Persian) dates in the
/// Iran time zone, Persian digits and Persian labels for enums.
/// Timestamps are stored in UTC and converted for display only.
/// </summary>
public static class UiHelpers
{
    private static readonly PersianCalendar Persian = new();

    /// <summary>Iran time zone (fixed UTC+03:30 since 2022).</summary>
    private static readonly TimeZoneInfo IranZone = ResolveIranTimeZone();

    private static readonly string[] PersianMonths =
    {
        "فروردین", "اردیبهشت", "خرداد", "تیر", "مرداد", "شهریور",
        "مهر", "آبان", "آذر", "دی", "بهمن", "اسفند"
    };

    private static readonly string[] PersianDigits = { "۰", "۱", "۲", "۳", "۴", "۵", "۶", "۷", "۸", "۹" };

    private static TimeZoneInfo ResolveIranTimeZone()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Iran Standard Time");
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Asia/Tehran");
        }
    }

    /// <summary>Converts Western digits to Persian digits.</summary>
    public static string Fa(this string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return text;
        }

        var chars = text.ToCharArray();
        for (var i = 0; i < chars.Length; i++)
        {
            if (char.IsAsciiDigit(chars[i]))
            {
                chars[i] = PersianDigits[chars[i] - '0'][0];
            }
        }

        return new string(chars);
    }

    /// <summary>Formats a number with Persian digits.</summary>
    public static string Fa(this int number) => number.ToString(CultureInfo.InvariantCulture).Fa();

    /// <summary>Formats a UTC timestamp as a Jalali date, e.g. «۱۲ آذر ۱۴۰۴».</summary>
    public static string FormatDate(DateTime utc)
    {
        var local = TimeZoneInfo.ConvertTimeFromUtc(EnsureUtc(utc), IranZone);
        return $"{Persian.GetDayOfMonth(local).Fa()} {PersianMonths[Persian.GetMonth(local) - 1]} {Persian.GetYear(local).Fa()}";
    }

    /// <summary>Formats a UTC timestamp as a Jalali date with time, e.g. «۱۲ آذر ۱۴۰۴، ۱۴:۳۰».</summary>
    public static string FormatDateTime(DateTime utc)
    {
        var local = TimeZoneInfo.ConvertTimeFromUtc(EnsureUtc(utc), IranZone);
        return $"{FormatDate(utc)}، {local.ToString("HH:mm", CultureInfo.InvariantCulture).Fa()}";
    }

    /// <summary>Long Jalali date including the weekday, e.g. «شنبه، ۱۲ آذر ۱۴۰۴».</summary>
    public static string FormatDateFull(DateTime utc)
    {
        var local = TimeZoneInfo.ConvertTimeFromUtc(EnsureUtc(utc), IranZone);
        var weekdays = new[] { "یکشنبه", "دوشنبه", "سه‌شنبه", "چهارشنبه", "پنجشنبه", "جمعه", "شنبه" };
        return $"{weekdays[(int)local.DayOfWeek]}، {FormatDate(utc)}";
    }

    /// <summary>Bootststrap icon for a category name (Persian, with legacy English fallbacks).</summary>
    public static string CategoryIcon(string? categoryName) => categoryName switch
    {
        "الکترونیک" => "bi-phone",
        "مدارک و کارت‌ها" => "bi-person-vcard",
        "کیف و کوله" => "bi-backpack",
        "پوشاک" => "bi-person-standing-dress",
        "لوازم جانبی" => "bi-smartwatch",
        "کتاب و لوازم‌تحریر" => "bi-book",
        "کلیدها" => "bi-key",
        "وسایل شخصی" => "bi-umbrella",
        "متفرقه" => "bi-inbox",
        "Electronics" => "bi-phone",
        "Documents" => "bi-file-text",
        "Bags" => "bi-backpack",
        "Clothing" => "bi-person-standing-dress",
        "Accessories" => "bi-smartwatch",
        "Books and Stationery" => "bi-book",
        "Keys" => "bi-key",
        "Personal Belongings" => "bi-umbrella",
        "Other" => "bi-inbox",
        _ => "bi-inbox"
    };

    /// <summary>CSS class for an item status badge.</summary>
    public static string ItemStatusClass(ItemStatus status) => status switch
    {
        ItemStatus.Pending => "badge-status-pending",
        ItemStatus.Published => "badge-status-published",
        ItemStatus.Rejected => "badge-status-rejected",
        ItemStatus.Claimed => "badge-status-claimed",
        ItemStatus.Returned => "badge-status-returned",
        ItemStatus.Closed => "badge-status-closed",
        _ => "badge-status-closed"
    };

    /// <summary>Persian label for an item status.</summary>
    public static string ItemStatusLabel(ItemStatus status) => status switch
    {
        ItemStatus.Pending => "در انتظار تأیید",
        ItemStatus.Published => "منتشرشده",
        ItemStatus.Rejected => "ردشده",
        ItemStatus.Claimed => "مطالبه‌شده",
        ItemStatus.Returned => "بازگردانده‌شده",
        ItemStatus.Closed => "بسته‌شده",
        _ => status.ToString()
    };

    /// <summary>CSS class for a claim status badge.</summary>
    public static string ClaimStatusClass(ClaimStatus status) => status switch
    {
        ClaimStatus.Pending => "badge-status-pending",
        ClaimStatus.Approved => "badge-status-published",
        ClaimStatus.Rejected => "badge-status-rejected",
        _ => "badge-status-closed"
    };

    /// <summary>Persian label for a claim status.</summary>
    public static string ClaimStatusLabel(ClaimStatus status) => status switch
    {
        ClaimStatus.Pending => "در انتظار بررسی",
        ClaimStatus.Approved => "تأییدشده",
        ClaimStatus.Rejected => "ردشده",
        _ => status.ToString()
    };

    /// <summary>Persian label for a Lost/Found type.</summary>
    public static string ItemTypeLabel(ItemType type) => type == ItemType.Lost ? "گمشده" : "یافته‌شده";

    /// <summary>CSS class for a Lost/Found type badge.</summary>
    public static string ItemTypeClass(ItemType type) => type == ItemType.Lost ? "badge-type-lost" : "badge-type-found";

    /// <summary>Persian label for a user role.</summary>
    public static string RoleLabel(string role) => role == "Admin" ? "مدیر" : "دانشجو";

    /// <summary>Initials used for the avatar circle of a user.</summary>
    public static string Initials(string? fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            return "؟";
        }

        var parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return parts.Length switch
        {
            0 => "؟",
            1 => parts[0][..1],
            _ => parts[0][0].ToString() + parts[^1][0].ToString()
        };
    }

    /// <summary>The notification link for a notification, if it has a related entity.</summary>
    public static string? NotificationLink(CampusFind.Core.Entities.Notification notification)
        => notification.RelatedClaimId is int claimId && claimId > 0
            ? $"/Claims/Details/{claimId}"
            : notification.RelatedItemId is int itemId && itemId > 0
                ? $"/Items/Details/{itemId}"
                : null;

    /// <summary>A short human-friendly Persian "time ago" label.</summary>
    public static string TimeAgo(DateTime utc)
    {
        var delta = DateTime.UtcNow - EnsureUtc(utc);
        return delta.TotalMinutes < 1 ? "چند لحظه پیش"
            : delta.TotalHours < 1 ? $"{((int)delta.TotalMinutes).Fa()} دقیقه پیش"
            : delta.TotalDays < 1 ? $"{((int)delta.TotalHours).Fa()} ساعت پیش"
            : delta.TotalDays < 1.5 ? "دیروز"
            : delta.TotalDays < 30 ? $"{((int)delta.TotalDays).Fa()} روز پیش"
            : FormatDate(utc);
    }

    private static DateTime EnsureUtc(DateTime value) =>
        value.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(value, DateTimeKind.Utc) : value;
}
