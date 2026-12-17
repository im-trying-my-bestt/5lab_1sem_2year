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
        protected int hdiagX;
        protected int hdiagY;
        public Rhomb(Form form, int x, int y, int diagX, int diagY) : base(form, x, y)
        {
            this.hdiagX = diagX/2;
            this.hdiagY = diagY/2;
        }

        public override void DrawBlack()
        {
            Graphics g = form.CreateGraphics();
            g.DrawPolygon(Pens.Black, new Point[] { 
                new Point(centerX - hdiagX, centerY), 
                new Point(centerX, centerY - hdiagY),
                new Point(centerX + hdiagX, centerY),
                new Point(centerX, centerY + hdiagY)});
        }

        public override void HideDrawingBackGround()
        {
            Graphics g = form.CreateGraphics();
            g.DrawPolygon(new Pen(form.BackColor), new Point[] {
                new Point(centerX - hdiagX, centerY),
                new Point(centerX, centerY - hdiagY),
                new Point(centerX + hdiagX, centerY),
                new Point(centerX, centerY + hdiagY)});
        }

        Point[] GetPoints()
        {
            return new Point[] {
                new Point(this.centerX - hdiagX, centerY),
                new Point(centerX, centerY - hdiagY),
                new Point(centerX, centerY + hdiagY),
                new Point(centerX + hdiagX, centerY)};
        }
    }
}
