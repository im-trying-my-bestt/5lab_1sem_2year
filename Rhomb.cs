using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _5lab_1sem_2year
{
    internal class Rhomb : Figure
    {
        protected int horDiagLen;
        protected int vertDiagLen;
        public Rhomb(Form form, int x, int y, int horDiagLen, int vertDiagLen) : base(form, x, y)
        {
            this.horDiagLen = horDiagLen;
            this.vertDiagLen = vertDiagLen;
        }

        public override void DrawBlack()
        {
            using (Graphics g = form.CreateGraphics())
                g.DrawPolygon(Pens.Black, GetPoints());
        }

        public override void HideDrawingBackGround()
        {
            using (Graphics g = form.CreateGraphics())
            using (Pen p = new Pen(form.BackColor))
                g.DrawPolygon(p, GetPoints());
        }

        Point[] GetPoints()
        {
            return new Point[] {
                new Point(centerX - horDiagLen/2, centerY),
                new Point(centerX, centerY - vertDiagLen/2),
                new Point(centerX + horDiagLen/2, centerY),
                new Point(centerX, centerY + vertDiagLen/2)};
        }
    }
}
