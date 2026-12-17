using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _5lab_1sem_2year
{
    abstract class Figure
    {
        protected int centerX, centerY;
        protected Form form;

        protected Figure(Form form, int centerX, int centerY)
        {
            this.form = form;
            this.centerX = centerX;
            this.centerY = centerY;
        }
        public abstract void DrawBlack();
        public abstract void HideDrawingBackGround();
        public void MoveRight()
        {
            while (centerX < form.ClientSize.Width)
            {
                try
                {
                    form.Invoke(new Action(DrawBlack));
                    System.Threading.Thread.Sleep(100);
                    form.Invoke(new Action(HideDrawingBackGround));
                }
                catch (ObjectDisposedException) { return; }   // форму закрили
                catch (InvalidOperationException) { return; } // форму закрили

                centerX++;
            }
        }
    }
}
