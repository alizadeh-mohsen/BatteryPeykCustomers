using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Globalization;

namespace BatteryPeykCustomers.Pages.TEST;

public class IndexModel : PageModel
{
    private const string DateFormat = "yyyy-MM-dd HH:mm:ss";
    private static readonly PersianCalendar Pc = new();

    // Gregorian value posted from the hidden input
    [BindProperty]
    public string? SelectedDate { get; set; }

    public DateTime? ParsedDate { get; private set; }
    public string? PersianText { get; private set; }

    public void OnGet()
    {
        // Show today's date on first load
        var now = DateTime.Now;
        SelectedDate = now.ToString(DateFormat, CultureInfo.InvariantCulture);
        PersianText = ToPersian(now);
    }

    public void OnPost()
    {
        if (DateTime.TryParseExact(SelectedDate, DateFormat, CultureInfo.InvariantCulture,
                                   DateTimeStyles.None, out var date))
        {
            ParsedDate = date;          // <- the value selected by the user
            PersianText = ToPersian(date);
        }
    }

    private static string ToPersian(DateTime d) =>
        $"{Pc.GetYear(d):0000}/{Pc.GetMonth(d):00}/{Pc.GetDayOfMonth(d):00} {d:HH:mm}";
}
