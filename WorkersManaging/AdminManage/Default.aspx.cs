using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WorkersManaging.AdminManage
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var u = Session["User"];
            if (u == null)
            {
                // לראות שזה באמת הבעיה
                Response.Write("<h3 style='color:red'>Session[\"User\"] is NULL on Default</h3>");
                Response.End();
                return;
            }

            // דוגמה: להציג שם משתמש כדי לוודא שיש סשן
            var emp = (BLL.Employee)u;
            // לדוגמה: Label כלשהו
            // lblHello.Text = "שלום " + emp.FullName;
        }
    }
    }