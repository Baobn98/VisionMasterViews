using System;

namespace VisionViewers.Services
{
    public static class DateTimeExtend
    {
        public static long ToUnixTime(this DateTime dateTime)
        {
            DateTime utc = dateTime.Kind == DateTimeKind.Utc ? dateTime : dateTime.ToUniversalTime();
            return new DateTimeOffset(utc).ToUnixTimeMilliseconds();
        }
    }

    public static class LongExtend
    {
        public static DateTime ToDateTime(this long unixTime)
        {
            return DateTimeOffset.FromUnixTimeMilliseconds(unixTime).UtcDateTime;
        }
    }
}
