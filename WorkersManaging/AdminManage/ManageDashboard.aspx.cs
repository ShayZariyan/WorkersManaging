using BLL;
using DATA;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI.WebControls;

namespace WorkersManaging.AdminManage
{
    public partial class ManageDashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Employee manager = Session["Manager"] as Employee;
            if (manager == null)
            {
                Response.Redirect("~/AdminManage/Login.aspx", true);
                return;
            }

            string role = "";
            if (manager.Role != null) role = manager.Role.Trim().ToLower();
            if (role != "admin" && role != "hr" && role != "manager")
            {
                Response.Redirect("~/AdminManage/Login.aspx", true);
                return;
            }

            if (!IsPostBack)
            {
                txtDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                txtYear.Text = DateTime.Today.Year.ToString();
                txtMonth.Text = DateTime.Today.Month.ToString();

                ShowManagerInfo(manager);
                LoadSummary(manager);
                LoadHoursCard(manager.Eid);
                LoadMyGreetings();
                LoadBirthdays();
            }
        }

        private void ShowManagerInfo(Employee manager)
        {
            string name = "מנהל";
            if (manager.FullName != null)
            {
                string n = manager.FullName.Trim();
                if (n != "") name = n;
            }
            litManagerName.Text = name;

            CultureInfo he = new CultureInfo("he-IL");
            DateTime today = DateTime.Now;
            string formatted = today.ToString("dddd, dd MMMM yyyy", he);

            string first = "";
            string rest = "";
            if (formatted.Length > 0) first = formatted.Substring(0, 1).ToUpper(he);
            if (formatted.Length > 1) rest = formatted.Substring(1);
            litToday.Text = first + rest;
        }

        private void LoadSummary(Employee manager)
        {
            int year = int.Parse(txtYear.Text);
            int month = int.Parse(txtMonth.Text);

            double hours = WorkHour.SumMonthlyHours(manager.Eid, year, month);
            int std = SalaryCalc.Std(manager);
            double hourly = SalaryCalc.Hourly(manager);
            double extra = 0;
            if (hours > std) extra = hours - std;
            double total = SalaryCalc.Total(manager, year, month, 1.25);

            litHours.Text = hours.ToString("N2");
            litStd.Text = std.ToString();
            litHourly.Text = hourly.ToString("N2");
            litOver.Text = extra.ToString("N2");
            litTotal.Text = total.ToString("N2");
        }

        private void LoadHoursCard(int eid)
        {
            int year = int.Parse(txtYear.Text);
            int month = int.Parse(txtMonth.Text);

            double totalHours = WorkHour.SumMonthlyHours(eid, year, month);
            int standardHours = 0;
            Employee manager = Session["Manager"] as Employee;
            if (manager != null) standardHours = SalaryCalc.Std(manager);

            string hoursText = "סה\"כ שעות בחודש " + month + "/" + year + ": " + totalHours.ToString("0.##");
            if (standardHours > 0) hoursText += " (תקן: " + standardHours + ")";
            HoursText.Text = hoursText;

            LoadHoursDetails(eid, year, month);
        }

        private void LoadHoursDetails(int eid, int year, int month)
        {
            List<WorkHour> items = WorkHour.GetByEmployeeMonth(eid, year, month);
            HoursGrid.DataSource = items;
            HoursGrid.DataBind();
        }

        protected void BtnCalcM_Click(object sender, EventArgs e)
        {
            Employee manager = Session["Manager"] as Employee;
            if (manager == null) return;

            LoadSummary(manager);
            LoadHoursCard(manager.Eid);
        }

        protected void BtnSaveM_Click(object sender, EventArgs e)
        {
            Employee manager = Session["Manager"] as Employee;
            if (manager == null) return;

            try
            {
                string ds = txtDate.Text;
                if (ds == null) ds = "";
                ds = ds.Trim();

                DateTime d;
                if (!DateTime.TryParse(ds, new CultureInfo("he-IL"), DateTimeStyles.None, out d))
                {
                    if (!DateTime.TryParse(ds, CultureInfo.InvariantCulture, DateTimeStyles.None, out d))
                    {
                        lblSaveMsg.CssClass = "text-danger ml-2";
                        lblSaveMsg.Text = "שגיאה: תאריך לא תקין";
                        return;
                    }
                }

                string sStart = txtStart.Text;
                if (sStart == null) sStart = "";
                sStart = sStart.Trim();

                string sEnd = txtEnd.Text;
                if (sEnd == null) sEnd = "";
                sEnd = sEnd.Trim();

                double h = 0;

                if (sStart != "" && sEnd != "")
                {
                    TimeSpan tStart;
                    TimeSpan tEnd;
                    if (!TimeSpan.TryParse(sStart, out tStart) || !TimeSpan.TryParse(sEnd, out tEnd))
                    {
                        lblSaveMsg.CssClass = "text-danger ml-2";
                        lblSaveMsg.Text = "שגיאה: שעה לא תקינה";
                        return;
                    }

                    DateTime a = d.Date.Add(tStart);
                    DateTime b = d.Date.Add(tEnd);
                    if (b < a) b = b.AddDays(1);

                    h = (b - a).TotalHours;
                }
                else
                {
                    string hs = txtHours.Text;
                    if (hs == null) hs = "";
                    hs = hs.Trim();

                    if (!double.TryParse(hs, NumberStyles.Float, new CultureInfo("he-IL"), out h))
                    {
                        if (!double.TryParse(hs, NumberStyles.Float, CultureInfo.InvariantCulture, out h))
                        {
                            lblSaveMsg.CssClass = "text-danger ml-2";
                            lblSaveMsg.Text = "שגיאה: שעות לא תקינות";
                            return;
                        }
                    }
                }

                WorkHour x = new WorkHour();
                x.Eid = manager.Eid;
                x.Date = d;
                x.Hours = h;
                x.Upsert();

                lblSaveMsg.CssClass = "ml-2 text-success";
                lblSaveMsg.Text = "נשמר";

                txtYear.Text = d.Year.ToString();
                txtMonth.Text = d.Month.ToString();
                txtStart.Text = "";
                txtEnd.Text = "";

                LoadSummary(manager);
                LoadHoursCard(manager.Eid);
            }
            catch (Exception ex)
            {
                lblSaveMsg.CssClass = "text-danger ml-2";
                lblSaveMsg.Text = "שגיאה: " + ex.Message;
            }
        }

        private void LoadBirthdays()
        {
            List<Employee> list = Employee.BirthdaysThisMonth();
            int count = 0;
            if (list != null) count = list.Count;
            litBCount.Text = count.ToString();
            phNoBirthdays.Visible = count == 0;
            rptBirthdays.DataSource = list;
            rptBirthdays.DataBind();
        }


        protected void BtnSaveGreeting_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;

            RepeaterItem row = btn.NamingContainer as RepeaterItem;
            if (row == null) return;

            int eid = 0;
            string arg = btn.CommandArgument;
            int.TryParse(arg, out eid);
            if (eid <= 0) return;

            TextBox tb = row.FindControl("txtGreeting") as TextBox;
            string html = "";
            if (tb != null && tb.Text != null) html = tb.Text.Trim();
            if (html == "") return;

            DbContext db = new DbContext();
            string safe = html.Replace("'", "''"); // דבלים ל־' כדי שלא ישבור SQL
            string sql = "INSERT INTO dbo.T_Greetings (RecipientEid, Html, CreatedAt) " +
                         "VALUES (" + eid + ", N'" + safe + "', GETDATE())";

            db.ExecuteNonQuery(sql);

            tb.Text = "";
        }



        private void LoadMyGreetings()
        {
            Employee me = Session["Manager"] as Employee;
            if (me == null)
            {
                pnlMyGreetings.Visible = false;
                return;
            }

            DateTime now = DateTime.Today;

            bool birthdayThisMonth = false;
            try
            {
                if (me.BirthDate.Month == now.Month) birthdayThisMonth = true;
            }
            catch { }

            if (!birthdayThisMonth)
            {
                pnlMyGreetings.Visible = false;
                return;
            }

            DbContext db = new DbContext();
            string sql = "SELECT Html FROM dbo.T_Greetings " +
                         "WHERE RecipientEid = " + me.Eid +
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
            Employee mgr = Session["Manager"] as Employee;
            if (mgr != null) id = mgr.Eid;
            return id;
        }

    }
}
