using BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WorkersManaging.AdminManage
{
    public partial class AdminMaster : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // ברירת מחדל: הסתרת תפריט ניהול
            SideNavAdmin.Visible = false;

            Employee me = Session["Manager"] as Employee;
            if (me == null) return;

            string role = "";
            if (me.Role != null) role = me.Role.Trim().ToLower();

            bool isManager = role == "admin" || role == "manager" || role == "hr";
            if (isManager) SideNavAdmin.Visible = true;
        }


    }
}