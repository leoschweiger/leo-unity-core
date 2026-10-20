using System;
using UnityEngine;

namespace leoschweiger.Core.Extensions
{
    public static class TimeSpanExtensions
    {
        public static string GetTimeAgoString(this TimeSpan timeSpan)
        {
            double totalSeconds = timeSpan.TotalSeconds;

            if (totalSeconds < 60)
            {
                int seconds = Mathf.Max(1, Mathf.FloorToInt((float)totalSeconds));
                return FormatResult(seconds, "second");
            }

            if (timeSpan.TotalMinutes < 60)
            {
                int minutes = Mathf.FloorToInt((float)timeSpan.TotalMinutes);
                return FormatResult(minutes, "minute");
            }

            if (timeSpan.TotalHours < 24)
            {
                int hours = Mathf.FloorToInt((float)timeSpan.TotalHours);
                return FormatResult(hours, "hour");
            }

            double totalDays = timeSpan.TotalDays;

            if (totalDays < 7)
            {
                int days = Mathf.FloorToInt((float)totalDays);
                return FormatResult(days, "day");
            }

            if (totalDays < 30)
            {
                int weeks = Mathf.FloorToInt((float)(totalDays / 7.0));
                return FormatResult(weeks, "week");
            }

            if (totalDays < 365)
            {
                int months = Mathf.FloorToInt((float)(totalDays / 30.4375)); // Standard average days per month
                return FormatResult(months, "month");
            }

            int years = Mathf.FloorToInt((float)(totalDays / 365.25));
            return FormatResult(years, "year");
        }

        private static string FormatResult(int value, string unit)
        {
            string unitString = value == 1 ? unit : unit + "s";
            return $"{value} {unitString} ago";
        }
    }
}
