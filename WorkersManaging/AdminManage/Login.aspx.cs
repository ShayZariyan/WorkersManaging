using System;
using BLL;

namespace WorkersManaging
{
    public partial class Login : System.Web.UI.Page
    {
        protected void BtnLogin_Click(object sender, EventArgs e)
        {
            int id;
            try
            {
                id = int.Parse(txtID.Text.Trim());
            }
            catch
            {
                lblMsg.Text = "מספר עובד לא תקין";
                return;
            }

            string phone = "";
            if (txtPhone.Text != null)
                phone = txtPhone.Text.Trim();

            DateTime birth;
            try
            {
                birth = DateTime.Parse(txtBirth.Text.Trim());
            }
            catch
            {
                lblMsg.Text = "תאריך לידה לא תקין";
                return;
            }

            var emp = Employee.GetByID(id);
            if (emp == null)
            {
                lblMsg.Text = "פרטי ההתחברות שגויים";
                return;
            }

            string empPhone = "";
            if (emp.Phone != null)
                empPhone = emp.Phone.Trim();

            if (empPhone != phone || emp.BirthDate.Date != birth.Date)
            {
                lblMsg.Text = "פרטי ההתחברות שגויים";
                return;
            }

            if (!emp.IsActive)
            {
                lblMsg.Text = "המשתמש אינו פעיל. פנה למנהל מערכת.";
                return;
            }

            string role = "";
            if (emp.Role != null)
                role = emp.Role.Trim().ToLower();

            if (role == "admin" || role == "hr" || role == "manager")
            {
                Session["Manager"] = emp;
                Response.Redirect("~/AdminManage/ManageDashboard.aspx", true);
            }
            else
            {
                Session["Employee"] = emp;
                Response.Redirect("~/AdminManage/EmployeeDashboard.aspx", true);
            }
        }
    }
}
