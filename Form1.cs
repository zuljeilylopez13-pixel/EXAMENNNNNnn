using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EXAMENNNNNnn
{
    public partial class Textnota1 : Form
    {
        public Textnota1()
        {
            InitializeComponent();
        }

        private void textusr_TextChanged(object sender, EventArgs e)
        {
            if (textusr.Text == "Lopez" && txtcontra.Text == "17")
            { this.Hide();
            Form2 app = new Form2();
            app.Show();
        }
        else
        {
           
        MessageBox.Show("Datos Incorrectos");
       } 
      }
    }
}
