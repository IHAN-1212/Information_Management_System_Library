using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ValidateNum : System.Web.UI.Page
{
    string allChar = "0,1,2,3,4,5,6,7,8,9,A,B,C,D,E,F,G,H,I,J,K,L,M,N,O,P,Q,R,S,T,U,V,W,X,Y,Z";
    System.Drawing.Color colorhead = new System.Drawing.Color();
    System.Drawing.Color colortail = new System.Drawing.Color();

    protected void Page_Load(object sender, EventArgs e)
    {
        CreateRandomColor();
        string validateNum = CreateRandomNum(4);
        CreateImage(validateNum);
        Session["ValidateNum"] = validateNum;
    }

    private string CreateRandomNum(int NumCount)
    {
        string[] allCharArray = allChar.Split(',');
        string randomNum = "";
        int temp = -1;
        Random rand = new Random();
        for (int i = 0; i < NumCount; i++)
        {
            if (temp != -1)
            {
                rand = new Random(i * temp * ((int)DateTime.Now.Ticks));
            }
            int t = rand.Next(35);
            if (temp == t)
            {
                return CreateRandomNum(NumCount);
            }
            temp = t;
            randomNum += allCharArray[t];
        }
        return randomNum;
    }

    private void CreateRandomColor()
    {
        Random rand = new Random();
        int t = rand.Next(10);
        switch (t)
        {
            case 0:
                {
                    colorhead = System.Drawing.Color.Red;
                    colortail = System.Drawing.Color.Green;
                    break;
                }
            case 1:
                {
                    colorhead = System.Drawing.Color.Blue;
                    colortail = System.Drawing.Color.Green;
                    break;
                }
            case 2:
                {
                    colorhead = System.Drawing.Color.Brown;
                    colortail = System.Drawing.Color.Green;
                    break;
                }
            case 3:
                {
                    colorhead = System.Drawing.Color.Black;
                    colortail = System.Drawing.Color.Green;
                    break;
                }
            case 4:
                {
                    colorhead = System.Drawing.Color.Blue;
                    colortail = System.Drawing.Color.Red;
                    break;
                }
            case 5:
                {
                    colorhead = System.Drawing.Color.Red;
                    colortail = System.Drawing.Color.Yellow;
                    break;
                }
            case 6:
                {
                    colorhead = System.Drawing.Color.Gray;
                    colortail = System.Drawing.Color.Green;
                    break;
                }
            case 7:
                {
                    colorhead = System.Drawing.Color.Gray;
                    colortail = System.Drawing.Color.Orange;
                    break;
                }
            case 8:
                {
                    colorhead = System.Drawing.Color.Orange;
                    colortail = System.Drawing.Color.Green;
                    break;
                }
            case 9:
                {
                    colorhead = System.Drawing.Color.YellowGreen;
                    colortail = System.Drawing.Color.Orange;
                    break;
                }
        }
    }

    private void CreateImage(string validateNum)
    {
        if (validateNum == null || validateNum.Trim() == string.Empty) return;
        System.Drawing.Bitmap image = new System.Drawing.Bitmap(validateNum.Length * 15 + 20, 30);
        System.Drawing.Graphics graphics = System.Drawing.Graphics.FromImage(image);
        try
        {
            Random random = new Random();
            graphics.Clear(System.Drawing.Color.White);
            for (int i = 0; i < 50; i++)
            {
                int x1 = random.Next(image.Width);
                int x2 = random.Next(image.Width);
                int y1 = random.Next(image.Height);
                int y2 = random.Next(image.Height);
                graphics.DrawLine(new System.Drawing.Pen(System.Drawing.Color.Silver), x1, y1, x2, y2);
            }
            System.Drawing.Font font = new System.Drawing.Font("Arial", 16, (System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic));
            System.Drawing.Drawing2D.LinearGradientBrush brush = new System.Drawing.Drawing2D.LinearGradientBrush(new System.Drawing.Rectangle(0, 0, image.Width, image.Height), colorhead, colortail, 1.2f, true);
            graphics.DrawString(validateNum, font, brush, 2, 2);
            for (int i = 0; i < 200; i++)
            {
                int x = random.Next(image.Width);
                int y = random.Next(image.Height);
                image.SetPixel(x, y, System.Drawing.Color.FromArgb(random.Next()));
            }
            graphics.DrawRectangle(new System.Drawing.Pen(System.Drawing.Color.Silver), 0, 0, image.Width - 1, image.Height - 1);
            System.IO.MemoryStream ms = new System.IO.MemoryStream();
            image.Save(ms, System.Drawing.Imaging.ImageFormat.Gif);
            Response.ClearContent();
            Response.ContentType = "image/Gif";
            Response.BinaryWrite(ms.ToArray());
        }
        finally
        {
            graphics.Dispose();
            image.Dispose();
        }
    }
}