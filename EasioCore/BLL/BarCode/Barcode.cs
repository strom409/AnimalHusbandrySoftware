using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.IO;
using SD = System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Data.SqlClient;
using System.Data;
using System.Drawing;
using ZXing.QrCode;
using ZXing;
//using ZXing;


/// <summary>
/// Summary description for Barcode
/// </summary>
public class Barcode
{
    public Barcode()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public string generateBarcode(string id)
    {
        // instantiate a writer object
        var barcodeWriter = new BarcodeWriter();
      

     

        // set the barcode format
        barcodeWriter.Format = BarcodeFormat.CODE_39;

        // write text and generate a 2-D barcode as a bitmap
        // string name = "bar_" + "100" +  id + ".jpg";
        string name = id+"_bar" + ".jpg";
        //var result = barcodeWriter.Write("100" + id);
        var result = barcodeWriter.Write(id);
        //barcodeWriter
        //    .Write(id.ToString())
        //    .Save(@"~\qrcode\"+name);

       // var barcodeBitmap = new Bitmap(result, 200, 110);
        var barcodeBitmap = new Bitmap(result);



        String path = HttpContext.Current.Server.MapPath("~/brcode/" + name);



        using (MemoryStream memory = new MemoryStream())

        {

            using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.ReadWrite))

            {

                barcodeBitmap.Save(memory, ImageFormat.Jpeg);

                byte[] bytes = memory.ToArray();;

                fs.Write(bytes, 0, bytes.Length);

            }

        }

        return name;
    }
    public string generateBarcodeOnName(string PName, string id)
    {
        // instantiate a writer object
        var barcodeWriter = new BarcodeWriter();




        // set the barcode format
        barcodeWriter.Format = BarcodeFormat.CODE_39;

        // write text and generate a 2-D barcode as a bitmap
        // string name = "bar_" + "100" +  id + ".jpg";
        string name = PName + "_"+id + ".jpg";
        //var result = barcodeWriter.Write("100" + id);
        var result = barcodeWriter.Write(PName);
        //barcodeWriter
        //    .Write(id.ToString())
        //    .Save(@"~\qrcode\"+name);

        // var barcodeBitmap = new Bitmap(result, 200, 110);
        var barcodeBitmap = new Bitmap(result);



        String path = HttpContext.Current.Server.MapPath("~/brcodename/" + name);



        using (MemoryStream memory = new MemoryStream())

        {

            using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.ReadWrite))

            {

                barcodeBitmap.Save(memory, ImageFormat.Jpeg);

                byte[] bytes = memory.ToArray(); 

                fs.Write(bytes, 0, bytes.Length);

            }

        }

        return name;
    }
}