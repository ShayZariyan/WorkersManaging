using System;

namespace BLL
{
    public static class SalaryCalc
    {
        private const int DEFAULT_STANDARD = 186;

        public static int Std(Employee e)
        {
            if (e == null) return DEFAULT_STANDARD;
            int s = 0;
            if (e.WorkStandard.HasValue) s = e.WorkStandard.Value;
            if (s <= 0) s = DEFAULT_STANDARD;
            return s;
        }

        public static double Hourly(Employee e)
        {
            if (e == null) return 0;

            double baseSalary = 0;
            if (e.BaseSalary.HasValue) baseSalary = e.BaseSalary.Value;
            if (baseSalary <= 0) return 0;

            string t = "";
            if (e.SalaryType != null) t = e.SalaryType.Trim().ToLower();
            if (t == "monthly" || t == "global" || t == "גלובלי")
            {
                int std = Std(e);
                if (std <= 0) std = DEFAULT_STANDARD;
                return baseSalary / std;
            }

            return baseSalary;
        }

        public static double Total(Employee e, int year, int month, double overtimeMulti)
        {
            if (e == null) return 0;
            if (overtimeMulti <= 0) overtimeMulti = 1.25;

            double hours = WorkHour.SumMonthlyHours(e.Eid, year, month);
            int std = Std(e);
            double hr = Hourly(e);
            if (hr <= 0) return 0;

            string t = "";
            if (e.SalaryType != null) t = e.SalaryType.Trim().ToLower();

            // שכר חודשי/גלובלי: מקבל בסיס חודשי מלא + תשלום על שעות מעבר לתקן
            if (t == "monthly" || t == "global" || t == "גלובלי")
            {
                double baseMonthly = 0;
                if (e.BaseSalary.HasValue) baseMonthly = e.BaseSalary.Value;

                if (hours <= std) return baseMonthly;

                double overtime = hours - std;
                double extra = hr * overtimeMulti * overtime;
                return baseMonthly + extra;
            }

            // שכר שעתי: שעתי*שעות עד תקן + שעות נוספות
            if (hours <= std) return hr * hours;

            double over = hours - std;
            double basePay = hr * std;
            double overtimePay = hr * overtimeMulti * over;
            return basePay + overtimePay;
        }
    }
}
