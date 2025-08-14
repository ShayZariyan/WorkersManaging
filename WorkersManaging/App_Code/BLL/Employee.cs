using System;
using System.Collections.Generic;
using DAL;
using DATA;

namespace BLL
{
    public class Employee
    {
        public int Eid { get; set; } = -1;
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Role { get; set; }
        public DateTime BirthDate { get; set; }
        public double? BaseSalary { get; set; }
        public int? WorkStandard { get; set; }
        public bool IsActive { get; set; }
        public string SalaryType { get; set; }
        public string PicUrl { get; set; }
        private const string UploadRoot = "~/Uploads/Employees/";


        public static Employee GetByID(int eid) { return EmployeeDAL.GetByID(eid); }
        public static List<Employee> GetAll(string q) { return EmployeeDAL.GetAll(q); }
        public int Insert() { return EmployeeDAL.Insert(this); }
        public void Update() { EmployeeDAL.Update(this); }
        public static void Delete(int eid) { EmployeeDAL.Delete(eid); }
        public static List<Employee> BirthdaysToday() { return EmployeeDAL.BirthdaysToday(); }

        public static Employee GetByCredentials(int eid, string phone, DateTime birthDate)
        {
            return EmployeeDAL.GetByCredentials(eid, phone, birthDate);
        }

        public static List<Employee> BirthdaysThisMonth()
        {
            return EmployeeDAL.BirthdaysThisMonth();
        }

        public static List<Employee> BirthdaysInMonth(int year, int month)
        {
            return EmployeeDAL.BirthdaysInMonth(year, month);
        }
        public static int FindIdByName(string q)
        {
            return EmployeeDAL.FindIdByName(q);
        }
        public static string GetPicUrl(int eid)
        {
            string url = EmployeeDAL.GetPicUrl(eid);
            if (url == null) return "";
            return url;
        }

    }
}
