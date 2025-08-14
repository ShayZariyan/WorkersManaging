using BLL;
using DATA;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WorkersManaging.AdminManage
{
    public partial class EmployeeDashboard : System.Web.UI.Page
    {
        private Employee Emp;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Employee"] == null)
            {
                Response.Redirect("~/AdminManage/Login.aspx", true);
                return;
            }

            Emp = (Employee)Session["Employee"];

            if (!IsPostBack)
            {
                txtDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                txtYear.Text = DateTime.Today.Year.ToString();
                txtMonth.Text = DateTime.Today.Month.ToString();

                ShowEmployeeInfo();
                LoadSummary();
                LoadBirthdays();
                LoadMyGreetings();
                LoadHoursCard();
            }
        }
        protected void BtnSaveGreeting_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;

            int eid = 0;
            string arg = btn.CommandArgument;
            int.TryParse(arg, out eid);
            if (eid <= 0) return;

            Control item = btn.NamingContainer;
            TextBox tb = null;
            if (item != null) tb = item.FindControl("txtGreeting") as TextBox;

            string html = "";
            if (tb != null && tb.Text != null) html = tb.Text.Trim();
            if (html == "") return;

            // שמירה דרך DbContext (ללא ConnectionStrings)
            DbContext db = new DbContext();
            string safe = html.Replace("'", "''"); // מניעת שבירת SQL ע"י גרש בודד
            string sql = "INSERT INTO dbo.T_Greetings (RecipientEid, Html, CreatedAt) " +
                         "VALUES (" + eid + ", N'" + safe + "', GETDATE())";
            db.ExecuteNonQuery(sql);

            // אופציונלי לנקות תיבה אחרי שמירה
            // tb.Text = "";
        }


        private void ShowEmployeeInfo()
        {
            string name = "עובד";
            if (Emp.FullName != null)
            {
                string n = Emp.FullName.Trim();
                if (n != "") name = n;
            }
            litEmployeeName.Text = name;

            CultureInfo he = new CultureInfo("he-IL");
            DateTime today = DateTime.Now;
            string formatted = today.ToString("dddd, dd MMMM yyyy", he);

            string first = "";
            string rest = "";
            if (formatted.Length > 0) first = formatted.Substring(0, 1).ToUpper(he);
            if (formatted.Length > 1) rest = formatted.Substring(1);
            litToday.Text = first + rest;
        }
        private void LoadSummary()
        {
            int year = int.Parse(txtYear.Text);
            int month = int.Parse(txtMonth.Text);

            double hours = WorkHour.SumMonthlyHours(Emp.Eid, year, month);
            int std = SalaryCalc.Std(Emp);
            double hourly = SalaryCalc.Hourly(Emp);
            double extra = hours > std ? hours - std : 0;
            double total = SalaryCalc.Total(Emp, year, month, 1.25);

            litHours.Text = hours.ToString("N2");
            litStd.Text = std.ToString();
            litHourly.Text = hourly.ToString("N2");
            litOver.Text = extra.ToString("N2");
            litTotal.Text = total.ToString("N2");
        }

        private void LoadBirthdays()
        {
            var list = Employee.BirthdaysThisMonth();
            int count = (list == null) ? 0 : list.Count;
            litBCount.Text = count.ToString();
            phNoBirthdays.Visible = count == 0;
            rptBirthdays.DataSource = list;
            rptBirthdays.DataBind();
        }

        protected void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string ds = txtDate.Text;
                if (ds == null) ds = "";
                ds = ds.Trim();

                DateTime d;
                bool parsedDate = DateTime.TryParse(ds, new CultureInfo("he-IL"), DateTimeStyles.None, out d);
                if (!parsedDate)
                {
                    parsedDate = DateTime.TryParse(ds, CultureInfo.InvariantCulture, DateTimeStyles.None, out d);
                }
                if (!parsedDate)
                {
                    lblSaveMsg.CssClass = "text-danger ml-2";
                    lblSaveMsg.Text = "שגיאה: תאריך לא תקין";
                    return;
                }

                double h = 0;

                string sStart = txtStart.Text;
                if (sStart == null) sStart = "";
                sStart = sStart.Trim();

                string sEnd = txtEnd.Text;
                if (sEnd == null) sEnd = "";
                sEnd = sEnd.Trim();

                bool bothTimes = false;
                if (sStart != "")
                {
                    if (sEnd != "")
                    {
                        bothTimes = true;
                    }
                }

                if (bothTimes)
                {
                    TimeSpan tStart;
                    TimeSpan tEnd;

                    bool okStart = TimeSpan.TryParse(sStart, out tStart);
                    if (!okStart)
                    {
                        lblSaveMsg.CssClass = "text-danger ml-2";
                        lblSaveMsg.Text = "שגיאה: שעה לא תקינה";
                        return;
                    }

                    bool okEnd = TimeSpan.TryParse(sEnd, out tEnd);
                    if (!okEnd)
                    {
                        lblSaveMsg.CssClass = "text-danger ml-2";
                        lblSaveMsg.Text = "שגיאה: שעה לא תקינה";
                        return;
                    }

                    DateTime dtStart = d.Date.Add(tStart);
                    DateTime dtEnd = d.Date.Add(tEnd);
                    if (dtEnd < dtStart) dtEnd = dtEnd.AddDays(1);

                    TimeSpan diff = dtEnd - dtStart;
                    h = diff.TotalHours;
                }
                else
                {
                    string hs = txtHours.Text;
                    if (hs == null) hs = "";
                    hs = hs.Trim();

                    bool okHours = double.TryParse(hs, NumberStyles.Float, new CultureInfo("he-IL"), out h);
                    if (!okHours)
                    {
                        okHours = double.TryParse(hs, NumberStyles.Float, CultureInfo.InvariantCulture, out h);
                    }
                    if (!okHours)
                    {
                        lblSaveMsg.CssClass = "text-danger ml-2";
                        lblSaveMsg.Text = "שגיאה: שעות לא תקינות";
                        return;
                    }
                }

                WorkHour w = new WorkHour();
                w.Eid = Emp.Eid;
                w.Date = d;
                w.Hours = h;
                w.Upsert();

                lblSaveMsg.CssClass = "ml-2 text-success";
                lblSaveMsg.Text = "נשמר";

                txtYear.Text = d.Year.ToString();
                txtMonth.Text = d.Month.ToString();
                txtStart.Text = "";
                txtEnd.Text = "";

                LoadSummary();
                LoadHoursCard();
            }
            catch (Exception ex)
            {
                lblSaveMsg.CssClass = "text-danger ml-2";
                lblSaveMsg.Text = "שגיאה: " + ex.Message;
            }
        }



        // סיכום שעות + קישור פירוט יומי לגריד
        private void LoadHoursCard()
        {
            int year = int.Parse(txtYear.Text);
            int month = int.Parse(txtMonth.Text);

            double totalHours = WorkHour.SumMonthlyHours(Emp.Eid, year, month);
            int standardHours = SalaryCalc.Std(Emp);

            string hoursText = "סה\"כ שעות בחודש " + month + "/" + year + ": " + totalHours.ToString("0.##");
            if (standardHours > 0)
            {
                hoursText += " (תקן: " + standardHours + ")";
            }
            HoursText.Text = hoursText;

            LoadHoursDetails(Emp.Eid, year, month);
        }

        // קישור רשימת השעות היומית לגריד (Date, Hours)
        private void LoadHoursDetails(int eid, int year, int month)
        {
            List<WorkHour> items = WorkHour.GetByEmployeeMonth(eid, year, month);
            HoursGrid.DataSource = items;
            HoursGrid.DataBind();
        }

        protected void BtnCalc_Click(object sender, EventArgs e)
        {
            LoadSummary();
            LoadHoursCard(); 
        }

        private void LoadMyGreetings()
        {
            int myEid = GetCurrentUserEid();
            if (myEid <= 0)
            {
                pnlMyGreetings.Visible = false;
                return;
            }

            DateTime now = DateTime.Today;

            bool birthdayThisMonth = false;
            try
            {
                if (Emp != null && Emp.BirthDate.Month == now.Month) birthdayThisMonth = true;

                // אם אתה רוצה להשאיר תמיכה גם כשהדף פתוח למנהל:
                Employee mgr = Session["Manager"] as Employee;
                if (mgr != null && mgr.BirthDate.Month == now.Month) birthdayThisMonth = true;
            }
            catch { }

            if (!birthdayThisMonth)
            {
                pnlMyGreetings.Visible = false;
                return;
            }

            DbContext db = new DbContext();
            string sql = "SELECT Html FROM dbo.T_Greetings " +
                         "WHERE RecipientEid = " + myEid +
                         " AND YEAR(CreatedAt) = " + now.Year +
                         " AND MONTH(CreatedAt) = " + now.Month +
                         " ORDER BY CreatedAt DESC";

            DataTable dt = db.Execute(sql);

            int count = 0;
            if (dt != null) count = dt.Rows.Count;
            if (count <= 0)
            {
                pnlMyGreetings.Visible = false;
                return;
            }

            pnlMyGreetings.Visible = true;
            litMyGreetCount.Text = count.ToString();
            phMyGreetList.Controls.Clear();

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string html = "";
                if (dt.Rows[i]["Html"] != DBNull.Value) html = dt.Rows[i]["Html"].ToString();

                Panel item = new Panel();
                item.CssClass = "list-group-item py-2 small";

                Literal lit = new Literal();
                lit.Mode = LiteralMode.PassThrough;
                lit.Text = html;

                item.Controls.Add(lit);
                phMyGreetList.Controls.Add(item);
            }
        }

        private int GetCurrentUserEid()
        {
            int id = 0;

            Employee emp = Session["Employee"] as Employee;
            if (emp != null) id = emp.Eid;

            if (id == 0)
            {
                Employee mgr = Session["Manager"] as Employee;
                if (mgr != null) id = mgr.Eid;
            }

            return id;
        }
    }
    
}
