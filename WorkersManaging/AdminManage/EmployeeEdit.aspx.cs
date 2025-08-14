using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using BLL;
using DATA;

namespace WorkersManaging.AdminManage
{
    public partial class EmployeeEdit : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Employee mgr = Session["Manager"] as Employee;
            if (mgr == null)
            {
                Response.Redirect("~/AdminManage/Login.aspx", true);
                return;
            }

            string role = "";
            if (mgr.Role != null) role = mgr.Role.Trim().ToLower();
            if (role != "admin" && role != "hr" && role != "manager")
            {
                Response.Redirect("~/AdminManage/Login.aspx", true);
                return;
            }

            if (IsPostBack) return;

            string q = "";
            string t = Request["q"];
            if (t != null) q = t.Trim();
            if (q != "")
            {
                int byName = Employee.FindIdByName(q);
                if (byName > 0)
                {
                    Response.Redirect("EmployeeEdit.aspx?eid=" + byName, true);
                    return;
                }
                lblMsg.CssClass = "text-danger";
                lblMsg.Text = "לא נמצא עובד בשם: " + q;
                return;
            }

            // טעינה לפי eid
            int eid = 0;
            string s = Request["eid"];
            if (s == null) s = "";
            s = s.Trim();
            int.TryParse(s, out eid);
            if (eid <= 0)
            {
                lblMsg.CssClass = "text-danger";
                lblMsg.Text = "חסר מזהה עובד.";
                return;
            }

            hfEid.Value = eid.ToString();
            LoadEmployee(eid);
            LoadHoursGrid(eid); // תואם לשם הגריד בעמוד
        }
        private const string UploadRoot = "~/Uploads/Employees/";

        private string Safe(string s)
        {
            if (s == null) return "";
            return s.Replace("'", "''");
        }
        private void DeleteFileIfExists(string url)
        {
            try
            {
                if (url == null) return;
                string u = url.Trim();
                if (u == "") return;
                if (u.StartsWith("http://") || u.StartsWith("https://")) return; // לא מוחק קבצים חיצוניים
                string p = Server.MapPath(u);
                if (File.Exists(p)) File.Delete(p);
            }
            catch { }
        }
        private void LoadEmployee(int eid)
        {
            DbContext db = new DbContext();
            string sql =
                "SELECT Eid, FullName, Phone, Address, Role, " +
                "       IsActive AS Active, BirthDate, PicUrl " +
                "FROM dbo.T_Employee WHERE Eid = " + eid;

            DataTable dt = db.Execute(sql);
            if (dt == null || dt.Rows.Count == 0)
            {
                lblMsg.CssClass = "text-danger";
                lblMsg.Text = "עובד לא נמצא.";
                return;
            }

            DataRow r = dt.Rows[0];

            txtFullName.Text = r["FullName"] == DBNull.Value ? "" : r["FullName"].ToString();
            txtPhone.Text = r["Phone"] == DBNull.Value ? "" : r["Phone"].ToString();
            txtAddress.Text = r["Address"] == DBNull.Value ? "" : r["Address"].ToString();
            txtRole.Text = r["Role"] == DBNull.Value ? "" : r["Role"].ToString();

            bool active = false;
            if (r["Active"] != DBNull.Value)
            {
                try { active = Convert.ToBoolean(r["Active"]); } catch { active = false; }
            }
            chkActive.Checked = active;

            txtBirthDate.Text = "";
            if (r["BirthDate"] != DBNull.Value)
            {
                try { txtBirthDate.Text = Convert.ToDateTime(r["BirthDate"]).ToString("yyyy-MM-dd"); } catch { }
            }

            string pic = "";
            if (r["PicUrl"] != DBNull.Value) pic = r["PicUrl"].ToString();
            hfPic.Value = pic;
            if (pic != null && pic.Trim() != "")
                imgEmp.ImageUrl = pic;
            else
                imgEmp.ImageUrl = ResolveUrl("~/assets/img/placeholder-user.png");
        }



        private void LoadHoursGrid(int eid)
        {
            DateTime now = DateTime.Today;
            int year = now.Year;
            int month = now.Month;

            var items = WorkHour.GetByEmployeeMonth(eid, year, month);
            EmpHoursGrid.DataSource = items;
            EmpHoursGrid.DataBind();

            lblHoursMsg.Text = "";
        }

        protected void BtnSave_Click(object sender, EventArgs e)
        {
            int eid = 0;
            string sEid = hfEid.Value;
            if (sEid == null) sEid = "";
            sEid = sEid.Trim();
            int.TryParse(sEid, out eid);

            if (eid <= 0)
            {
                lblMsg.CssClass = "text-danger";
                lblMsg.Text = "שמירה נכשלה: מזהה שגוי.";
                return;
            }

            string fullName = txtFullName.Text;
            if (fullName == null) fullName = "";
            fullName = fullName.Trim();

            string phone = txtPhone.Text;
            if (phone == null) phone = "";
            phone = phone.Trim();

            string address = txtAddress.Text;
            if (address == null) address = "";
            address = address.Trim();

            string role = txtRole.Text;
            if (role == null) role = "";
            role = role.Trim();

            bool active = chkActive.Checked;

            // תאריך לידה (חייב שדה תקין)
            string sBirth = txtBirthDate.Text;
            if (sBirth == null) sBirth = "";
            sBirth = sBirth.Trim();

            DateTime birth;
            bool okBirth = DateTime.TryParseExact(sBirth, "yyyy-MM-dd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out birth);
            if (!okBirth)
            {
                lblMsg.CssClass = "text-danger";
                lblMsg.Text = "שגיאה: תאריך לידה לא תקין";
                return;
            }

            // ---------------- תמונת עובד ----------------
            string currentPic = "";
            if (hfPic.Value != null) currentPic = hfPic.Value.Trim();
            string newPic = currentPic;

            // הסרה ללא העלאה חדשה
            if (chkRemovePic.Checked)
            {
                if (fuPic.HasFile == false)
                {
                    DeleteFileIfExists(currentPic);
                    newPic = "";
                }
            }

            // אם הועלה קובץ חדש – שומר ומחליף
            if (fuPic.HasFile)
            {
                string ext = Path.GetExtension(fuPic.FileName);
                if (ext == null) ext = "";
                ext = ext.ToLower();

                bool goodExt = false;
                if (ext == ".jpg") goodExt = true;
                if (ext == ".jpeg") goodExt = true;
                if (ext == ".png") goodExt = true;
                if (ext == ".gif") goodExt = true;
                if (ext == ".webp") goodExt = true;

                if (!goodExt)
                {
                    lblMsg.CssClass = "text-danger";
                    lblMsg.Text = "סוג קובץ לא נתמך.";
                    return;
                }

                // שומר תחת Uploads/Employees/{eid}/
                string sub = eid.ToString();
                string root = Server.MapPath(UploadRoot + sub);
                if (!Directory.Exists(root)) Directory.CreateDirectory(root);

                string fileName = Guid.NewGuid().ToString("N") + ext;
                string fullPath = Path.Combine(root, fileName);
                fuPic.SaveAs(fullPath);

                // מוחק הישן אם קיים
                DeleteFileIfExists(currentPic);

                // URL יחסי
                string app = Request.ApplicationPath;
                if (app == null) app = "";
                app = app.TrimEnd('/');
                newPic = app + UploadRoot.TrimStart('~') + sub + "/" + fileName;
            }
            // ------------------------------------------------

            string qFull = Safe(fullName);
            string qPhone = Safe(phone);
            string qAddress = Safe(address);
            string qRole = Safe(role);

            string picPart = "PicUrl = NULL";
            if (newPic != null)
            {
                string t = newPic.Trim();
                if (t != "")
                {
                    string qPic = Safe(t);
                    picPart = "PicUrl = N'" + qPic + "'";
                }
            }

            string sql =
                "UPDATE dbo.T_Employee SET " +
                "FullName = N'" + qFull + "', " +
                "Phone    = N'" + qPhone + "', " +
                "Address  = N'" + qAddress + "', " +
                "[Role]   = N'" + qRole + "', " +
                "IsActive = " + (active ? "1" : "0") + ", " +
                "BirthDate = '" + birth.ToString("yyyy-MM-dd") + "', " +
                 picPart + " " +
                "WHERE Eid = " + eid;

            try
            {
                new DbContext().ExecuteNonQuery(sql);

                // עדכון תצוגת תמונה ושדה חבוי
                hfPic.Value = newPic;
                if (newPic != null && newPic.Trim() != "")
                    imgEmp.ImageUrl = newPic;
                else
                    imgEmp.ImageUrl = ResolveUrl("~/assets/img/placeholder-user.png");

                lblMsg.CssClass = "text-success";
                lblMsg.Text = "נשמר.";
            }
            catch (Exception ex)
            {
                lblMsg.CssClass = "text-danger";
                lblMsg.Text = "שגיאה בשמירה: " + ex.Message;
            }
        }


        protected void BtnDelete_Click(object sender, EventArgs e)
        {
            int eid = 0;
            string s = hfEid.Value;
            if (s == null) s = "";
            s = s.Trim();
            int.TryParse(s, out eid);

            if (eid <= 0)
            {
                lblMsg.CssClass = "text-danger";
                lblMsg.Text = "מחיקה נכשלה: מזהה שגוי.";
                return;
            }

            try
            {
                // מוחק שעות וברכות קודם כדי לא להיתקע על FK
                DbContext db = new DbContext();
                db.ExecuteNonQuery("DELETE FROM dbo.T_WorkHour  WHERE Eid = " + eid);
                db.ExecuteNonQuery("DELETE FROM dbo.T_Greetings WHERE RecipientEid = " + eid);

                try
                {
                    string dir = Server.MapPath(UploadRoot + eid.ToString());
                    if (Directory.Exists(dir)) Directory.Delete(dir, true);
                }
                catch { }

                // מחיקת העובד
                Employee.Delete(eid);

                Response.Redirect("ManageEmployees.aspx", true);
            }
            catch (Exception ex)
            {
                lblMsg.CssClass = "text-danger";
                lblMsg.Text = "שגיאת מחיקה: " + ex.Message;
            }
        }


        protected void EmpHoursGrid_RowEditing(object sender, GridViewEditEventArgs e)
        {
            int eid = 0;
            string s = hfEid.Value;
            if (s == null) s = "";
            s = s.Trim();
            int.TryParse(s, out eid);
            if (eid <= 0) return;

            EmpHoursGrid.EditIndex = e.NewEditIndex;
            LoadHoursGrid(eid);
        }

        protected void EmpHoursGrid_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            int eid = 0;
            string s = hfEid.Value;
            if (s == null) s = "";
            s = s.Trim();
            int.TryParse(s, out eid);
            if (eid <= 0) return;

            EmpHoursGrid.EditIndex = -1;
            LoadHoursGrid(eid);
        }

        protected void EmpHoursGrid_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int eid = 0;
            string s = hfEid.Value;
            if (s == null) s = "";
            s = s.Trim();
            int.TryParse(s, out eid);
            if (eid <= 0) return;

            object key = EmpHoursGrid.DataKeys[e.RowIndex].Value;
            DateTime date = Convert.ToDateTime(key);

            GridViewRow row = EmpHoursGrid.Rows[e.RowIndex];
            string hoursStr = "";
            Control ctrl = row.FindControl("txtH");
            TextBox tb = ctrl as TextBox;
            if (tb != null)
            {
                if (tb.Text != null) hoursStr = tb.Text.Trim();
            }

            double h = 0;
            bool ok = double.TryParse(hoursStr, NumberStyles.Float, new CultureInfo("he-IL"), out h);
            if (!ok)
            {
                ok = double.TryParse(hoursStr, NumberStyles.Float, CultureInfo.InvariantCulture, out h);
            }
            if (!ok)
            {
                lblHoursMsg.CssClass = "text-danger";
                lblHoursMsg.Text = "שגיאה: שעות לא תקינות";
                return;
            }

            WorkHour w = new WorkHour();
            w.Eid = eid;
            w.Date = date;
            w.Hours = h;
            w.Upsert();

            EmpHoursGrid.EditIndex = -1;
            LoadHoursGrid(eid);

            lblHoursMsg.CssClass = "text-success";
            lblHoursMsg.Text = "נשמר";
        }

        protected void EmpHoursGrid_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int eid = 0;
            string s = hfEid.Value;
            if (s == null) s = "";
            s = s.Trim();
            int.TryParse(s, out eid);
            if (eid <= 0) return;

            object key = EmpHoursGrid.DataKeys[e.RowIndex].Value;
            DateTime date = Convert.ToDateTime(key);

            try
            {
                DbContext db = new DbContext();
                string sql = "DELETE FROM dbo.T_WorkHour " +
                             "WHERE Eid = " + eid +
                             " AND CONVERT(date, [Date]) = '" + date.ToString("yyyy-MM-dd") + "'";
                db.ExecuteNonQuery(sql);

                LoadHoursGrid(eid);

                lblHoursMsg.CssClass = "text-success";
                lblHoursMsg.Text = "נמחק";
            }
            catch (Exception ex)
            {
                lblHoursMsg.CssClass = "text-danger";
                lblHoursMsg.Text = "שגיאה במחיקה: " + ex.Message;
            }
        }
    }
}
