using DAL;
using System;
using System.Collections.Generic;

namespace BLL
{
    public class WorkHour
    {
        public int Whid { get; set; } = -1;
        public int Eid { get; set; }
        public DateTime Date { get; set; }
        public double Hours { get; set; }

        public void Upsert() { WorkHourDAL.Upsert(this); }
        public static double SumMonthlyHours(int eid, int year, int month)
        {
            return WorkHourDAL.SumMonthlyHours(eid, year, month);
        }
        public static List<WorkHour> GetByEmployeeMonth(int eid, int year, int month)
        {
            return WorkHourDAL.GetByEmployeeMonth(eid, year, month);
        }
        public static void DeleteDay(int eid, DateTime date)
        {
            WorkHourDAL.DeleteDay(eid, date);
        }
    }
}
