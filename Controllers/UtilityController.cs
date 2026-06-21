
    using Microsoft.AspNetCore.Mvc;
    using System.Globalization;

    namespace webApiSSO.Controllers
    {

        [ApiController]
        [Route("api/[controller]")]
        public class UtilityController : ControllerBase
        {
            [HttpGet("shamsidate")]
            public IActionResult ShamsiDate()
            {
                var now = DateTime.Now;

                var persianCalendar =
                    new PersianCalendar();

                string[] weekDays =
                {
                "یکشنبه",
                "دوشنبه",
                "سه شنبه",
                "چهارشنبه",
                "پنجشنبه",
                "جمعه",
                "شنبه"
            };

                var weekDay =
                    weekDays[(int)now.DayOfWeek];

                int year =
                    persianCalendar.GetYear(now);

                int month =
                    persianCalendar.GetMonth(now);

                int day =
                    persianCalendar.GetDayOfMonth(now);

                // سال

                string yearEn =
                    year.ToString();

                string yearFa =
                    ToPersianNumber(yearEn);

                string year2En =
                    (year % 100).ToString("00");

                string year2Fa =
                    ToPersianNumber(year2En);

                // ماه

                string monthEn =
                    month.ToString();

                string monthFa =
                    ToPersianNumber(monthEn);

                string monthEnZero =
                    month.ToString("00");

                string monthFaZero =
                    ToPersianNumber(monthEnZero);

                // روز

                string dayEn =
                    day.ToString();

                string dayFa =
                    ToPersianNumber(dayEn);

                string dayEnZero =
                    day.ToString("00");

                string dayFaZero =
                    ToPersianNumber(dayEnZero);

                // تاریخ کامل چهار رقمی

                string shamsiEnglish =
                    $"{year}/{monthEnZero}/{dayEnZero}";

                string shamsiPersian =
                    ToPersianNumber(shamsiEnglish);

                // تاریخ کامل بدون صفر

                string shamsiEnglishNoZero =
                    $"{year}/{month}/{day}";

                string shamsiPersianNoZero =
                    ToPersianNumber(
                        shamsiEnglishNoZero);

                // سال دو رقمی بدون صفر

                string shamsi2DigitYearNoZeroEn =
                    $"{year2En}/{month}/{day}";

                string shamsi2DigitYearNoZeroFa =
                    ToPersianNumber(
                        shamsi2DigitYearNoZeroEn);

                // سال دو رقمی با صفر

                string shamsi2DigitYearZeroEn =
                    $"{year2En}/{monthEnZero}/{dayEnZero}";

                string shamsi2DigitYearZeroFa =
                    ToPersianNumber(
                        shamsi2DigitYearZeroEn);

                // میلادی

                string miladiDate =
                    now.ToString("yyyy/MM/dd");

                return Ok(new
                {
                    weekDay,

                    shamsiEnglish,
                    shamsiPersian,

                    shamsiEnglishNoZero,
                    shamsiPersianNoZero,

                    shamsi2DigitYearNoZeroEn,
                    shamsi2DigitYearNoZeroFa,

                    shamsi2DigitYearZeroEn,
                    shamsi2DigitYearZeroFa,

                    yearEn,
                    yearFa,

                    year2En,
                    year2Fa,

                    monthEn,
                    monthFa,

                    monthEnZero,
                    monthFaZero,

                    dayEn,
                    dayFa,

                    dayEnZero,
                    dayFaZero,

                    miladiDate
                });
            }

            private string ToPersianNumber(
                string input)
            {
                return input
                    .Replace("0", "۰")
                    .Replace("1", "۱")
                    .Replace("2", "۲")
                    .Replace("3", "۳")
                    .Replace("4", "۴")
                    .Replace("5", "۵")
                    .Replace("6", "۶")
                    .Replace("7", "۷")
                    .Replace("8", "۸")
                    .Replace("9", "۹");
            }
        }
    }


