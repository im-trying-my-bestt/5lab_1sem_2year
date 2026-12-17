using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _5lab_1sem_2year
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonCircle_Click(object sender, EventArgs e)
        {
            Figure f = new Circle(this, 40, 100, 30);      
            Task.Run(f.MoveRight);
        }

        private void buttonRhomb_Click(object sender, EventArgs e)
        {
            Figure f = new Rhomb(this, 50, 180, 100, 60);   
            Task.Run(f.MoveRight);
        }

        private void buttonSquare_Click(object sender, EventArgs e)
        {
            Figure f = new Square(this, 40, 260, 60);      
            Task.Run(f.MoveRight);
        }
    }
}
