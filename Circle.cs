using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _5lab_1sem_2year
{
    internal class Circle:Figure
    {
        protected int radius;
        public Circle(Form form, int x, int y, int radius) : base(form, x, y)
        {
            this.radius = radius;
        }

        public override void DrawBlack()
        {
            Graphics g = form.CreateGraphics();
            g.DrawEllipse(Pens.Black, centerX - radius, centerY - radius, 2 * radius, 2 * radius);
        }
        public override void HideDrawingBackGround()
        {
            Graphics g = form.CreateGraphics();
            g.DrawEllipse(new Pen(form.BackColor), centerX - radius, centerY - radius, 2 * radius, 2 * radius);
        }
    }
}
