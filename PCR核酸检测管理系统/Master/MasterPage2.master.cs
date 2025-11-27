using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MasterPage2 : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void A_ServerClick(object sender, EventArgs e)
    {
        Response.Cookies["LoginUser"].Expires = DateTime.Now.AddDays(-1);
        Response.Redirect("~/Index.aspx");
    }
}
