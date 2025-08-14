using System;
using System.Collections.Generic;
using System.Data;
using DATA;
using BLL;

namespace DAL
{
    public static class EmployeeDAL
    {
        public static Employee GetByID(int eid)
        {
            DbContext db = new DbContext();
            string Sql = "SELECT * FROM T_Employee WHERE Eid = " + eid;
            DataTable dt = db.Execute(Sql);
            if (dt.Rows.Count == 0)
                return null;
            return Map(dt.Rows[0]);
        }

        public static List<Employee> GetAll(string q)
        {
            DbContext db = new DbContext();
            string Sql = "SELECT * FROM T_Employee";
            if (!string.IsNullOrEmpty(q))
            {
                string safeQ = q.Replace("'", "''");
                Sql += $" WHERE FullName LIKE N'%{safeQ}%' OR Phone LIKE N'%{safeQ}%'";
            }
            Sql += " ORDER BY FullName";

            DataTable dt = db.Execute(Sql);
            var list = new List<Employee>();
            foreach (DataRow r in dt.Rows)
                list.Add(Map(r));
            return list;
        }

        public static int Insert(Employee e)
        {
            DbContext db = new DbContext();
            string FullName = e.FullName.Replace("'", "''");
            string Phone = string.IsNullOrEmpty(e.Phone) ? "" : e.Phone.Replace("'", "''");
            string Address = string.IsNullOrEmpty(e.Address) ? "" : e.Address.Replace("'", "''");
            string Role = string.IsNullOrEmpty(e.Role) ? "" : e.Role.Replace("'", "''");
            string Birth = e.BirthDate.ToString("yyyy-MM-dd");
            string BaseSalary = e.BaseSalary != null ? e.BaseSalary.Value.ToString(System.Globalization.CultureInfo.InvariantCulture) : "NULL";
            string WorkStandard = e.WorkStandard != null ? e.WorkStandard.Value.ToString() : "NULL";
            string IsActive = e.IsActive ? "1" : "0";

            string Sql = $@"
                        INSERT INTO T_Employee
                        (FullName,Phone,Address,[Role],BirthDate,BaseSalary,WorkStandard,IsActive)
                        VALUES(N'{FullName}',N'{Phone}',N'{Address}',N'{Role}','{Birth}',{BaseSalary},{WorkStandard},{IsActive});
                        SELECT SCOPE_IDENTITY() AS NewID;";

            DataTable dt = db.Execute(Sql);
            return Convert.ToInt32(dt.Rows[0]["NewID"]);
        }

        public static void Update(Employee e)
        {
            DbContext db = new DbContext();
            string FullName = e.FullName.Replace("'", "''");
            string Phone = string.IsNullOrEmpty(e.Phone) ? "" : e.Phone.Replace("'", "''");
            string Address = string.IsNullOrEmpty(e.Address) ? "" : e.Address.Replace("'", "''");
            string Role = string.IsNullOrEmpty(e.Role) ? "" : e.Role.Replace("'", "''");
            string Birth = e.BirthDate.ToString("yyyy-MM-dd");
            string BaseSalary = e.BaseSalary != null ? e.BaseSalary.Value.ToString(System.Globalization.CultureInfo.InvariantCulture) : "NULL";
            string WorkStandard = e.WorkStandard != null ? e.WorkStandard.Value.ToString() : "NULL";
            string IsActive = e.IsActive ? "1" : "0";

            string Sql = $@"
                        UPDATE T_Employee SET
                          FullName = N'{FullName}',
                          Phone = N'{Phone}',
                          Address = N'{Address}',
                          [Role] = N'{Role}',
                          BirthDate = '{Birth}',
                          BaseSalary = {BaseSalary},
                          WorkStandard = {WorkStandard},
                          IsActive = {IsActive}
                        WHERE Eid = {e.Eid}";

            db.Execute(Sql);
        }

        public static void Delete(int eid)
        {
            var db = new DbContext();

            string sql = @"
        DELETE FROM dbo.T_WorkHour   WHERE Eid = " + eid + @";
        DELETE FROM dbo.T_Greetings  WHERE RecipientEid = " + eid + @";
        DELETE FROM dbo.T_Employee   WHERE Eid = " + eid + @";
    ";

            db.ExecuteNonQuery(sql);
        }

        public static List<Employee> BirthdaysToday()
        {
            DbContext db = new DbContext();
            string Sql = @"
                        SELECT * FROM T_Employee
                        WHERE MONTH(BirthDate) = MONTH(GETDATE())
                          AND DAY(BirthDate) = DAY(GETDATE())
                          AND IsActive = 1";
            DataTable dt = db.Execute(Sql);
            var list = new List<Employee>();
            foreach (DataRow r in dt.Rows)
                list.Add(Map(r));
            return list;
        }
        public static string GetPicUrl(int eid)
        {
            string sql = "SELECT PicUrl FROM dbo.T_Employee WHERE Eid = " + eid;
            DataTable dt = new DbContext().Execute(sql);
            if (dt != null && dt.Rows.Count > 0)
            {
                object v = dt.Rows[0]["PicUrl"];
                if (v != null && v != System.DBNull.Value)
                {
                    return v.ToString();
                }
            }
            return "";
        }
        private static Employee Map(DataRow r)
        {
            var emp = new Employee();
            emp.Eid = Convert.ToInt32(r["Eid"]);
            emp.FullName = r["FullName"].ToString();
            emp.Phone = r["Phone"].ToString();
            emp.Address = r["Address"].ToString();
            emp.Role = r["Role"].ToString();
            emp.BirthDate = Convert.ToDateTime(r["BirthDate"]);

            if (r["BaseSalary"] != DBNull.Value)
                emp.BaseSalary = Convert.ToDouble(r["BaseSalary"]);
            if (r["WorkStandard"] != DBNull.Value)
                emp.WorkStandard = Convert.ToInt32(r["WorkStandard"]);

            emp.IsActive = Convert.ToBoolean(r["IsActive"]);
            emp.SalaryType = r["SalaryType"].ToString();
            emp.PicUrl = r["PicUrl"].ToString();

            return emp;
        }

        public static Employee GetByCredentials(int eid, string phone, DateTime birthDate)
        {
            DbContext db = new DbContext();

            if (phone == null) phone = "";
            string safePhone = phone.Replace("'", "''");
            string birth = birthDate.ToString("yyyy-MM-dd");

            string Sql =
                "SELECT * FROM dbo.T_Employee " +
                "WHERE Eid = " + eid +
                " AND Phone = N'" + safePhone + "'" +
                " AND BirthDate = '" + birth + "'" +
                " AND IsActive = 1";

            DataTable dt = db.Execute(Sql);
            if (dt == null) return null;
            if (dt.Rows.Count == 0) return null;

            return Map(dt.Rows[0]);
        }


        public static List<Employee> BirthdaysThisMonth()
        {
            var db = new DATA.DbContext();
            string Sql = @"
                        SELECT *
                        FROM T_Employee
                        WHERE IsActive = 1
                          AND MONTH(BirthDate) = MONTH(GETDATE())
                        ORDER BY DAY(BirthDate), FullName";

            DataTable dt = db.Execute(Sql);
            var list = new List<Employee>();
            foreach (DataRow r in dt.Rows) list.Add(Map(r));
            return list;
        }

        public static List<Employee> BirthdaysInMonth(int year, int month)
        {
            var db = new DATA.DbContext();
            string Sql = @"
                        SELECT *
                        FROM T_Employee
                        WHERE IsActive = 1
                          AND MONTH(BirthDate) = " + month + @"
                          AND (" + year + @" BETWEEN 1900 AND 2100)
                        ORDER BY DAY(BirthDate), FullName";

            DataTable dt = db.Execute(Sql);
            var list = new List<Employee>();
            foreach (DataRow r in dt.Rows) list.Add(Map(r));
            return list;
        }

        public static int FindIdByName(string q)
        {
            if (string.IsNullOrWhiteSpace(q)) return 0;
            string safe = q.Replace("'", "''");
            string sql =
                "SELECT TOP 1 Eid " +
                "FROM dbo.T_Employee " +
                "WHERE FullName LIKE N'%" + safe + "%' " +
                "ORDER BY IsActive DESC, FullName";
            DataTable dt = new DbContext().Execute(sql);
            if (dt == null || dt.Rows.Count == 0) return 0;
            return Convert.ToInt32(dt.Rows[0]["Eid"]);
        }

    }

}
