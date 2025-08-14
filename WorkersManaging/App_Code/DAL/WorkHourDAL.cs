using BLL;
using DATA;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public static class WorkHourDAL
    {
        public static void Upsert(WorkHour w)
        {
            DbContext db = new DbContext();
            string d = w.Date.ToString("yyyy-MM-dd");
            string hrs = w.Hours.ToString(System.Globalization.CultureInfo.InvariantCulture);

            string Sql = $@"
                        IF EXISTS(SELECT 1 FROM T_WorkHour WHERE Eid = {w.Eid} AND [Date] = '{d}')
                            UPDATE T_WorkHour SET Hours = {hrs} WHERE Eid = {w.Eid} AND [Date] = '{d}';
                        ELSE
                            INSERT INTO T_WorkHour(Eid,[Date],Hours) VALUES({w.Eid},'{d}',{hrs});";

            db.Execute(Sql);
        }

        public static double SumMonthlyHours(int eid, int year, int month)
        {
            DbContext db = new DbContext();
            string Sql = $@"
                        SELECT ISNULL(SUM(Hours),0) AS TotalHours
                        FROM T_WorkHour
                        WHERE Eid = {eid}
                          AND YEAR([Date]) = {year}
                          AND MONTH([Date]) = {month}";

            DataTable dt = db.Execute(Sql);
            return Convert.ToDouble(dt.Rows[0]["TotalHours"]);
        }

        public static List<WorkHour> GetByEmployeeMonth(int eid, int year, int month)
        {
            var list = new List<WorkHour>();
            DbContext db = new DbContext();

            string sql =
                "SELECT [Date],[Hours] " +
                "FROM dbo.T_WorkHour " +
                "WHERE Eid = " + eid +
                " AND YEAR([Date]) = " + year +
                " AND MONTH([Date]) = " + month +
                " ORDER BY [Date];";

            DataTable dt = db.Execute(sql);
            if (dt == null) return list;

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                WorkHour item = new WorkHour();
                item.Date = Convert.ToDateTime(dt.Rows[i]["Date"]);
                item.Hours = Convert.ToDouble(dt.Rows[i]["Hours"]);
                list.Add(item);
            }

            return list;
        }
        public static void DeleteDay(int eid, DateTime date)
        {
            var db = new DbContext();
            string d = date.ToString("yyyy-MM-dd");
            string sql = "DELETE FROM dbo.T_WorkHour WHERE Eid = " + eid +
                         " AND CONVERT(date,[Date]) = '" + d + "'";
            db.ExecuteNonQuery(sql);
        }

    }
}
