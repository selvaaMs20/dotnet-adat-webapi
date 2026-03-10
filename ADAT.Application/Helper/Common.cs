
namespace ADATAuditProcessApp.Helper
{
    public static class Common
    {
        public static string ConvertDateToString(DateTime? date)
        {

            return date?.ToString("dd MMM yyyy") ?? string.Empty;
            //date.HasValue?date.ToString("dd MMMM yyyy"):string.Empty;

        }

    }
}
