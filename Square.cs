using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _5lab_1sem_2year
{
    internal class Square:Figure
    {
        protected int sideLen;

        public Square(Form form, int x, int y, int sideLen) : base(form, x, y)
        {
            this.sideLen = sideLen;
        }

        public override void DrawBlack()
        {
            using (Graphics g = form.CreateGraphics())
                g.DrawRectangle(Pens.Black, centerX - sideLen/2, centerY - sideLen/2, sideLen, sideLen);
        }

        public override void HideDrawingBackGround()
        {
            using (Graphics g = form.CreateGraphics())
            using (Pen p = new Pen(form.BackColor))
                g.DrawRectangle(p, centerX - sideLen/2, centerY - sideLen/2, sideLen, sideLen);
        }
    }
}
