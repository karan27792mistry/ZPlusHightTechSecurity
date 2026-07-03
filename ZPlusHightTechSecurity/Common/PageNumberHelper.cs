using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace ZPlusHightTechSecurity.Common
{
	public class PageNumberHelper : PdfPageEventHelper
    {
        private PdfContentByte cb;
        private BaseFont bf;
        private int pageNumber = 0;

        public override void OnOpenDocument(PdfWriter writer, Document document)
        {
            cb = writer.DirectContent;
            bf = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false);
        }

        public override void OnEndPage(PdfWriter writer, Document document)
        {
            pageNumber++;
            string text = $"Page {pageNumber}";
            float textSize = bf.GetWidthPoint(text, 9);
            float x = (document.Left + document.Right) / 2;
            float y = document.Bottom - 10;

            cb.BeginText();
            cb.SetFontAndSize(bf, 9);
            cb.SetTextMatrix(x - textSize / 2, y);
            cb.ShowText(text);
            cb.EndText();
        }
    }
}