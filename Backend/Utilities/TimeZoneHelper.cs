using System;

namespace Elpis_CRM.Utilities
{
    /// <summary>
    /// Helper class for consistent IST (Indian Standard Time) timezone handling across the application.
    /// </summary>
    public static class TimeZoneHelper
    {
        private static readonly TimeZoneInfo IstTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

        /// <summary>
        /// Converts a DateTime to IST timezone.
        /// </summary>
        public static DateTime ToIst(DateTime dateTime)
        {
            // If it's UTC, treat it as UTC and convert
            if (dateTime.Kind == DateTimeKind.Utc)
            {
                return TimeZoneInfo.ConvertTimeFromUtc(dateTime, IstTimeZone);
            }
            // If it's Unspecified or Local, assume it needs conversion
            return TimeZoneInfo.ConvertTime(dateTime, IstTimeZone);
        }

        /// <summary>
        /// Gets the current time in IST.
        /// </summary>
        public static DateTime GetCurrentIstTime()
        {
            return TimeZoneInfo.ConvertTime(DateTime.Now, IstTimeZone);
        }

        /// <summary>
        /// Gets the current UTC time (for database storage if needed).
        /// </summary>
        public static DateTime GetCurrentUtcTime()
        {
            return DateTime.UtcNow;
        }
    }
}
