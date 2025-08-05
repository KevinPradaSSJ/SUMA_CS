using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SUMA_CS
{
    public partial class SUMADOR : Form
    {
        public SUMADOR()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                int numero1 = int.Parse(textBox1.Text);
                int numero2 = int.Parse(textBox2.Text);
                int resultado = numero1 + numero2;
                textBox3.Text = resultado.ToString();
            }
            catch (FormatException)
            {
                MessageBox.Show("Por favor ingrese solo números válidos.", "Error");
            }
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
