using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class UserControl_WebUserControl_InformationSheet : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        TextBox3.Text = GetAge().ToString("00");
    }

    protected void DropDownList2_Init(object sender, EventArgs e)
    {
        DropDownList2.Items.Clear();
        for (int i = DateTime.Now.Year; i >= DateTime.Now.Year-120; i--)
        {
            DropDownList2.Items.Add(i.ToString());
        }
    }

    protected void DropDownList3_Init(object sender, EventArgs e)
    {
        DropDownList3.Items.Clear();
        for (int i = 1; i <= 12; i++)
        {
            DropDownList3.Items.Add(i.ToString("00"));
        }
    }

    protected void DropDownList4_SelectedIndexChanged(object sender, EventArgs e)
    {
        TextBox3.Text = GetAge().ToString("00");
    }

    protected void DropDownList3_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList4_AddItem();
        TextBox3.Text = GetAge().ToString("00");
    }

    protected void DropDownList2_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList4_AddItem();
        TextBox3.Text = GetAge().ToString("00");
    }

    protected void DropDownList4_Init(object sender, EventArgs e)
    {
        DropDownList4_AddItem();
    }

    protected void DropDownList4_AddItem()
    {
        DropDownList4.Items.Clear();
        int[] day = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
        day[1] = (Convert.ToInt32(DropDownList2.SelectedItem.Text) % 4 == 0 && Convert.ToInt32(DropDownList2.SelectedItem.Text) % 100 != 0 || Convert.ToInt32(DropDownList2.SelectedItem.Text) % 400 == 0) ? 29 : 28;
        for (int i = 1; i <= day[Convert.ToInt32(DropDownList3.SelectedItem.Text) - 1]; i++)
        {
            DropDownList4.Items.Add(i.ToString("00"));
        }
    }

    protected int GetAge()
    {
        string birth = DropDownList2.SelectedValue + "-" + DropDownList3.SelectedValue + "-" + DropDownList4.SelectedValue;
        DateTime old = Convert.ToDateTime(birth);
        DateTime now = DateTime.Now;
        int age = now.Year - old.Year;
        if (now.Month < old.Month || (now.Month == old.Month && now.Day < old.Day))
        {
            age--;
        }
        return age < 0 ? 0 : age;
    }

    public string Ctrl_InformationSheet_Name
    {
        get
        {
            return TextBox1.Text;
        }
        set
        {
            TextBox1.Text = value;
        }
    }

    public string Ctrl_InformationSheet_TEL
    {
        get
        {
            return TextBox2.Text;
        }
        set
        {
            TextBox2.Text = value;
        }
    }

    public string Ctrl_InformationSheet_Sex
    {
        get
        {
            return DropDownList1.SelectedValue;
        }
        set
        {
            DropDownList1.SelectedIndex = int.Parse(value);
        }
    }

    public string Ctrl_InformationSheet_Birth
    {
        get
        {
            string birth = DropDownList2.SelectedValue + "-" + DropDownList3.SelectedValue + "-" + DropDownList4.SelectedValue;
            return birth;
        }
    }

    public void Ctrl_InformationSheet_Birth_set()
    {
        DropDownList2.SelectedIndex = 0;
        DropDownList3.SelectedIndex = 0;
        DropDownList4.SelectedIndex = 0;
    }

    public void Ctrl_InformationSheet_Birth_set(int y,int m,int d)
    {
        DropDownList2.SelectedIndex = Convert.ToInt32(DateTime.Now.Year) - y;
        DropDownList3.SelectedIndex = m - 1;
        DropDownList4.SelectedIndex = d - 1;
    }

    public string Ctrl_InformationSheet_Age
    {
        get
        {
            return TextBox3.Text;
        }
        set
        {
            TextBox3.Text = value;
        }
    }

    public void Ctrl_InformationSheet_Age_set()
    {
        TextBox3.Text = GetAge().ToString("00");
    }

    public string Ctrl_InformationSheet_Address
    {
        get
        {
            return TextBox4.Text;
        }
        set
        {
            TextBox4.Text = value;
        }
    }

    
}
