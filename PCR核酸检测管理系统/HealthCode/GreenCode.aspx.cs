using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ThoughtWorks.QRCode.Codec;

public partial class HealthCode_GreenCode : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        QRCodeEncoder qrCodeEncoder = new QRCodeEncoder();
        qrCodeEncoder.QRCodeEncodeMode = QRCodeEncoder.ENCODE_MODE.BYTE;
        qrCodeEncoder.QRCodeScale = 8;
        qrCodeEncoder.QRCodeVersion = 0;
        qrCodeEncoder.QRCodeErrorCorrect = QRCodeEncoder.ERROR_CORRECTION.H;
        qrCodeEncoder.QRCodeBackgroundColor = System.Drawing.Color.White;
        qrCodeEncoder.QRCodeForegroundColor = System.Drawing.Color.FromArgb(74, 193, 113);
        var bmp = qrCodeEncoder.Encode("泉州医院PCR检测管理系统：健康码接口,仅用于项目开发" + DateTime.Now.ToString());
        System.IO.MemoryStream ms = new System.IO.MemoryStream();
        bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Gif);
        Response.ClearContent();
        Response.ContentType = "image/Gif";
        Response.BinaryWrite(ms.ToArray());
    }
}