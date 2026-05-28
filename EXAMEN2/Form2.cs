using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EXAMEN2
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            byte nt1 = byte.Parse(textnt1.Text);
            byte nt2 = byte.Parse(textnt2.Text);
            byte nt3 = byte.Parse(textnt3.Text);
            byte nt4 = byte.Parse(textnt4.Text);
            float promedio = ((nt1 + nt2 + nt3 + nt4) / 4);
            MessageBox.Show("el promedio total es" + promedio);
        }
    }
}
