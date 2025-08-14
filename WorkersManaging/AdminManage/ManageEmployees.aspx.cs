using System;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLL;

namespace WorkersManaging.AdminManage
{
    public partial class ManageEmployees : System.Web.UI.Page
    {
        private const string UploadEmployeesVirtual = "~/Uploads/Employees/";

        protected void Page_Load(object sender, EventArgs e)
        {
            Employee me = null;
            if (Session["Manager"] != null) me = Session["Manager"] as Employee;
            if (me == null)
            {
                Response.Redirect("~/AdminManage/Login.aspx", true);
                return;
            }

            string role = "";
            if (me.Role != null) role = me.Role.Trim().ToLower();
            bool manager = role == "admin" || role == "manager" || role == "hr";
            if (!manager)
            {
                Response.Redirect("~/AdminManage/Login.aspx", true);
                return;
            }

            if (!IsPostBack)
            {
                imgEmpAdd.ImageUrl = "/assets/img/placeholder-user.png";
                LoadEmployees();
            }
        }

        private void LoadEmployees()
        {
            var list = Employee.GetAll("");
            EmployeesTable.DataSource = list;
            EmployeesTable.DataBind();
        }

        // החזרת src לתמונה לפי ה-BLL/DAL, בלי אופרטורים מקוצרים
        public string EmpPic(object ide)
        {
            int eid = 0;
            if (ide != null)
            {
                string t = ide.ToString().Trim();
                int.TryParse(t, out eid);
            }

            string s = "";
            if (eid > 0)
            {
                s = Employee.GetPicUrl(eid);
                if (s == null) s = "";
            }

            if (s.StartsWith("~/"))
            {
                s = ResolveClientUrl(s);
            }

            if (s == "")
            {
                s = "/assets/img/placeholder-user.png";
            }

            return s;
        }

        protected void AddBtn_Click(object sender, EventArgs e)
        {
            Employee x = new Employee();
            x.FullName = FullName.Text;
            x.Phone = Phone.Text;
            x.Address = Address.Text;
            x.Role = RoleTxt.Text;
            x.SalaryType = SalaryType.SelectedValue;
            x.IsActive = IsActiveAdd.Checked;

            if (BirthDate.Text != "") x.BirthDate = DateTime.Parse(BirthDate.Text);
            if (BaseSalary.Text != "") x.BaseSalary = double.Parse(BaseSalary.Text, CultureInfo.InvariantCulture);
            if (WorkStandard.Text != "") x.WorkStandard = int.Parse(WorkStandard.Text);

            int newId = x.Insert();

            if (newId > 0 && fuPicAdd.HasFile)
            {
                string physicalDir = Server.MapPath(UploadEmployeesVirtual + newId + "/");
                if (!Directory.Exists(physicalDir)) Directory.CreateDirectory(physicalDir);

                string file = fuPicAdd.FileName;
                fuPicAdd.SaveAs(Path.Combine(physicalDir, file));

                Employee y = Employee.GetByID(newId);
                if (y != null)
                {
                    // נשמור כנתיב אתר מוחלט-יחסי (ללא ~) כדי שיראה בדיוק כמו בדוגמה
                    y.PicUrl = "/Uploads/Employees/" + newId + "/" + file;
                    y.Update();
                }
            }

            Response.Redirect("ManageEmployees.aspx");
        }

        protected void EmployeesTable_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int eid = Convert.ToInt32(EmployeesTable.DataKeys[e.RowIndex].Values["Eid"]);
            Employee.Delete(eid);
            Response.Redirect("ManageEmployees.aspx");
        }
    }
}
