using PdfSharp.Drawing;
//using iTextSharp.text;
//using iTextSharp.text.html.simpleparser;
//using iTextSharp.text.pdf;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Web;
using System;
using iTextSharp.tool.xml;
using iTextSharp.tool.xml.pipeline.html;
using iTextSharp.tool.xml.pipeline.css;
using System.Collections.Generic;
using System.Globalization;
using PdfSharp.Pdf;

namespace Sample
{
    class Program
    {
        static void DrawImage(XGraphics gfx, string jpegSamplePath, int x, int y, int width, int height)
        {
            XImage image = XImage.FromFile(jpegSamplePath);
            gfx.DrawImage(image, x, y, width, height);
        }
        public static string ReadHtmlFile(string filePath)
        {
            string content = "";

            // Check if the file exists
            if (File.Exists(filePath))
            {
                // Read the file content as a string
                content = File.ReadAllText(filePath);
            }

            return content;
        }
        //public static void ConvertHtmlToPdf(string filePath, string pdfPath)
        //{
        //    // Read the HTML file into a string
        //    string html = File.ReadAllText(filePath);

        //    // Create a new PDF document and writer
        //    Document document = new Document();
        //    PdfWriter writer = PdfWriter.GetInstance(document, new FileStream(pdfPath, FileMode.Create));
        //    Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        //    // Open the document and parse the HTML
        //    document.Open();
        //    XMLWorkerHelper.GetInstance().ParseXHtml(writer, document, new StringReader(html));

        //    // Close the document and writer
        //    document.Close();
        //    writer.Close();
        //}
    static void Main(string[] args)
        {
            #region print PDF:
            //string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Template\\ServiceCertificate.html");

            //string pdfPath = @"D:\ServiceCertificate.pdf";
            //ConvertHtmlToPdf(filePath, pdfPath);
            #endregion



            #region do while loop
            //ConsoleColor[] color = { ConsoleColor.Green, ConsoleColor.Yellow, ConsoleColor.Red };
            //string[,] roleNumber =new string[4,3] { 
            //    { "hq15", ConsoleColor.Green.ToString(),"Pass" }, 
            //    { "hq24", ConsoleColor.Red.ToString(),"Fail" }, 
            //    { "hq35", ConsoleColor.Yellow.ToString(),"Average" }, 
            //    { "hq60", ConsoleColor.Green.ToString(),"Pass" } };
            //Console.WriteLine("User Report Card");
            //bool iswanttoCheckOtherResult = false;
            ////Take User Inputs
            //do
            //{
            //    Console.WriteLine("Please Enter User Role Number");
            //    string roleNumberuserInput = Console.ReadLine();
            //    for (int i = 0; i < roleNumber.GetLength(0); i++)
            //    {
            //        if (roleNumberuserInput.ToLower() == roleNumber[i, 0])
            //        {
            //            Enum.TryParse(roleNumber[i, 1], out ConsoleColor consolcolor);
            //            Console.BackgroundColor = consolcolor;
            //            Console.WriteLine($" Please find the Results of the User {roleNumber[i, 0]}");
            //            Console.BackgroundColor = ConsoleColor.Black;
            //        }
            //    }
            //    Console.WriteLine("Press 'Y' to exit press any other key to check the result again");
            //    var wanttoCheckOtherResult = Console.ReadLine();
            //    if(wanttoCheckOtherResult.ToLower() == "y")
            //    {
            //        iswanttoCheckOtherResult = true;
            //    }
            //} while (!iswanttoCheckOtherResult);
            #endregion
            #region Generate PDF
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

            var Month = "December";
            var year = 2025;
            var monthNumber = "1";
            var invoiceNumber = "";
            var RaisedMonth = "January";
            var Raisedyear = 2026;
            var workinghoursPerDay = 8;
            var InvoiceNumberseq = 1;
            var countryid = "USA";
            var costperhour = 22;
            var totalworkingDays = 23;
            double costperday = 120000.00 / 31;
            var workingDays = 22;

            //client info
            var clientName = "R3 Tax Solutions";
            var clientAddress = "Virginia corporation with offices at 5412 Luxford Way, Glen Allen";
            var clientcountrypostCode = "Virginia, USA - 23059";
            var isIndia = false;
            var GSTINUIN = "27AAKCB1514B1Z8";
            var GSTINUINStateCode = "Maharashtra, Code : 27";
            //var isIndia = true;
            //

         
     
            double discount = 0;
            double amount = 0;
            double totalAmount = 0;
            double IGST = 0;
            if (!isIndia)
            {
                invoiceNumber = "MARR3RC";
                totalAmount = amount = (costperhour * workingDays * workinghoursPerDay);
            }
            else
            {
                invoiceNumber = "MARBKA";
                countryid = "IND";
                amount = Math.Round(workingDays * costperday, 2);
                totalAmount = Math.Round((amount * 118) / 100);
                IGST = Math.Round(totalAmount - amount);
            }
            string currencySymbol = CultureInfo.GetCultures(CultureTypes.SpecificCultures)
.Select(t => new RegionInfo(t.LCID))
.Where(t => t.ThreeLetterISORegionName == countryid)
.FirstOrDefault().CurrencySymbol;



            //New Document
            PdfDocument pdfDocument = new PdfDocument();
            //New page
            PdfPage page = pdfDocument.AddPage();

            //This class will privide drawing related method fro specific page
            XGraphics gfx = XGraphics.FromPdfPage(page);

            //Choose font to be used
            XFont font = new XFont("Arial", 20);

            #region header with Marthand Office Address
            //Draw image
            DrawImage(gfx, @"C:\Users\Yeswanth\source\repos\Sample\Sample\Images\SunLogo5x5.jpg", 450, 10, 150, 150);

            //change
            gfx.DrawString($"invoice No: {invoiceNumber}{monthNumber}{Raisedyear}{InvoiceNumberseq}", new XFont("Arial", 10, XFontStyle.BoldItalic), XBrushes.OrangeRed, new XRect(450, 150, page.Width, page.Height), XStringFormats.TopLeft);
            //change
            gfx.DrawString($"Date: 1 {RaisedMonth},{Raisedyear}", new XFont("Arial", 10, XFontStyle.BoldItalic), XBrushes.Gray, new XRect(450, 160, page.Width, page.Height), XStringFormats.TopLeft);

            gfx.DrawString($"INVOICE ", new XFont("Arial", 60, XFontStyle.Bold), XBrushes.OrangeRed, new XRect(10, 10, page.Width, page.Height), XStringFormats.TopLeft);

            gfx.DrawString($"From: ", new XFont("Arial", 15, XFontStyle.BoldItalic), XBrushes.OrangeRed, new XRect(10, 90, page.Width, page.Height), XStringFormats.TopLeft);
            gfx.DrawString($"MARTHAND SOFTWARE PRIVATE LIMITED", new XFont("Arial", 10, XFontStyle.BoldItalic), XBrushes.Gray, new XRect(10, 105, page.Width, page.Height), XStringFormats.TopLeft);
            gfx.DrawString($"13-410/5/1, Sundrayya Nagar, Arilova", new XFont("Arial", 10, XFontStyle.Italic), XBrushes.Gray, new XRect(10, 115, page.Width, page.Height), XStringFormats.TopLeft);
            gfx.DrawString($"Vizag, A.P, India - 530040", new XFont("Arial", 10, XFontStyle.Italic), XBrushes.Gray, new XRect(10, 125, page.Width, page.Height), XStringFormats.TopLeft);
            gfx.DrawString($"GST: 37AA0CM9104C1ZG", new XFont("Arial", 10, XFontStyle.BoldItalic), XBrushes.Red, new XRect(10, 140, page.Width, page.Height), XStringFormats.TopLeft);
            gfx.DrawString($"ARN: AD371021001475O", new XFont("Arial", 10, XFontStyle.BoldItalic), XBrushes.Red, new XRect(10, 150, page.Width, page.Height), XStringFormats.TopLeft);

            gfx.DrawString($"Bank Details:", new XFont("Arial", 15, XFontStyle.BoldItalic), XBrushes.OrangeRed, new XRect(250, 90, page.Width, page.Height), XStringFormats.TopLeft);
            gfx.DrawString($"A/C No: 006005014521", new XFont("Arial", 10, XFontStyle.Italic), XBrushes.Gray, new XRect(250, 105, page.Width, page.Height), XStringFormats.TopLeft);
            gfx.DrawString($"Ifs Code: ICIC0000060", new XFont("Arial", 10, XFontStyle.Italic), XBrushes.Gray, new XRect(250, 115, page.Width, page.Height), XStringFormats.TopLeft);
            gfx.DrawString($"Swift Code: ICICINBBCTS", new XFont("Arial", 10, XFontStyle.Italic), XBrushes.Gray, new XRect(250, 125, page.Width, page.Height), XStringFormats.TopLeft);
            gfx.DrawString($"Branch: Visakhapatnam", new XFont("Arial", 10, XFontStyle.Italic), XBrushes.Gray, new XRect(250, 135, page.Width, page.Height), XStringFormats.TopLeft);

            //Draw a Line after header
            gfx.DrawLine(new XPen(XColor.FromArgb(50, 30, 200)), new XPoint(10, 190), new XPoint(550, 190));
            #endregion
            #region To Address And Innovice For Month of 
            //change
            gfx.DrawString($"invoice For the Month/Year of: {Month}/{year} ", new XFont("Arial", 15, XFontStyle.BoldItalic), XBrushes.OrangeRed, new XRect(100, 200, page.Width, page.Height), XStringFormats.TopLeft);

            gfx.DrawString($"To: ", new XFont("Arial", 15, XFontStyle.BoldItalic), XBrushes.OrangeRed, new XRect(20, 230, page.Width, page.Height), XStringFormats.TopLeft);
            gfx.DrawString($"{clientName}", new XFont("Arial", 10, XFontStyle.BoldItalic), XBrushes.Gray, new XRect(20, 250, page.Width, page.Height), XStringFormats.TopLeft);
            gfx.DrawString($"{clientAddress}", new XFont("Arial", 10, XFontStyle.Italic), XBrushes.Gray, new XRect(20, 260, page.Width, page.Height), XStringFormats.TopLeft);
            gfx.DrawString($"{clientcountrypostCode}", new XFont("Arial", 10, XFontStyle.Italic), XBrushes.Gray, new XRect(20, 270, page.Width, page.Height), XStringFormats.TopLeft);
            if (isIndia)
                gfx.DrawString($"GSTIN/UIN: {GSTINUIN} State Name : {GSTINUINStateCode}", new XFont("Arial", 10, XFontStyle.Italic), XBrushes.Gray, new XRect(20, 280, page.Width, page.Height), XStringFormats.TopLeft);
            #endregion
            #region Genarating Table
            XRect rect = new XRect(50, 290, 500, 400);
            gfx.DrawRectangle(XPens.DarkGray, rect);
            gfx.DrawLine(XPens.DarkGray, new XPoint(50, 330), new XPoint(550, 330));
            gfx.DrawLine(XPens.DarkGray, new XPoint(50, 650), new XPoint(550, 650));
            //Vertical Line
            gfx.DrawLine(XPens.DarkGray, 420, 290, 420, 690);
            gfx.DrawString($"Description", new XFont("Arial", 15, XFontStyle.Bold), XBrushes.OrangeRed, new XRect(70, 300, page.Width, page.Height), XStringFormats.TopLeft);
            gfx.DrawString($"Amount", new XFont("Arial", 15, XFontStyle.Bold), XBrushes.OrangeRed, new XRect(430, 300, page.Width, page.Height), XStringFormats.TopLeft);
            gfx.DrawString($"Grand Total", new XFont("Arial", 15, XFontStyle.Bold), XBrushes.OrangeRed, new XRect(70, 660, page.Width, page.Height), XStringFormats.TopLeft);
            gfx.DrawString($"Supply meant for export of service without payment of Integrated tax", new XFont("Arial", 10, XFontStyle.Bold), XBrushes.Gray, new XRect(60, 690, page.Width, page.Height), XStringFormats.TopLeft);

            #endregion
            #region Content
            if (isIndia)
            {
                gfx.DrawString($"Software Service Provided: {costperday}{currencySymbol} /Per Day", new XFont("Arial", 10, XFontStyle.Bold), XBrushes.Gray, new XRect(70, 400, page.Width, page.Height), XStringFormats.TopLeft);
                gfx.DrawString($"Total Working Days {totalworkingDays} No of Days attended:  {workingDays}", new XFont("Arial", 10, XFontStyle.Bold), XBrushes.Gray, new XRect(70, 410, page.Width, page.Height), XStringFormats.TopLeft);
                gfx.DrawString($"IGST @ 18%: ", new XFont("Arial", 10, XFontStyle.Bold), XBrushes.Gray, new XRect(70, 430, page.Width, page.Height), XStringFormats.TopLeft);

            }
            else
            {
                gfx.DrawString($"Software Service Provided: {costperhour}$/Per Hour", new XFont("Arial", 10, XFontStyle.Bold), XBrushes.Gray, new XRect(70, 400, page.Width, page.Height), XStringFormats.TopLeft);
                gfx.DrawString($"Working Days:{workingDays} * Hours per Day:{workinghoursPerDay}", new XFont("Arial", 10, XFontStyle.Bold), XBrushes.Gray, new XRect(70, 410, page.Width, page.Height), XStringFormats.TopLeft);
                //gfx.DrawString($"Credit for VPN Allowance", new XFont("Arial", 10, XFontStyle.Bold), XBrushes.Gray, new XRect(70, 420, page.Width, page.Height), XStringFormats.TopLeft);
            }
            //change
            amount = amount ;
            totalAmount = totalAmount - discount;
            //Amount Region
            //change
            gfx.DrawString($"{amount} {currencySymbol}", new XFont("Arial", 10, XFontStyle.Bold), XBrushes.Gray, new XRect(430, 410, page.Width, page.Height), XStringFormats.TopLeft);
            if (discount > 0)
            {
                gfx.DrawString($"- {discount} {currencySymbol}", new XFont("Arial", 10, XFontStyle.Bold), XBrushes.Gray, new XRect(430, 420, page.Width, page.Height), XStringFormats.TopLeft);
            }

            if (isIndia)
                gfx.DrawString($"{Math.Round(IGST, 2)} {currencySymbol}", new XFont("Arial", 10, XFontStyle.Bold), XBrushes.Gray, new XRect(430, 430, page.Width, page.Height), XStringFormats.TopLeft);
            //Total Amount
            //change
            gfx.DrawString($"{totalAmount} {currencySymbol}", new XFont("Arial", 10, XFontStyle.Bold), XBrushes.Gray, new XRect(430, 660, page.Width, page.Height), XStringFormats.TopLeft);

            #endregion
            #region Footer
            gfx.DrawLine(new XPen(XColor.FromArgb(50, 30, 200)), new XPoint(10, 750), new XPoint(550, 750));
            gfx.DrawString($"If you have any question about invoice, Please contact", new XFont("Arial", 10, XFontStyle.BoldItalic), XBrushes.OrangeRed, new XRect(150, 760, page.Width, page.Height), XStringFormats.TopLeft);
            gfx.DrawString($"E.V.Yeswanth, +91 9703114588, epuri.yeshu@gmail.com", new XFont("Arial", 10, XFontStyle.Italic), XBrushes.Gray, new XRect(150, 775, page.Width, page.Height), XStringFormats.TopLeft);
            #endregion
            var directory = @"C:\Users\Yeswanth\Desktop\Inovice\";
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
            pdfDocument.Save(@$"C:\Users\Yeswanth\Desktop\Inovice\{invoiceNumber}{Month}{year}{InvoiceNumberseq}.pdf");
            #endregion


        }
    }
}
