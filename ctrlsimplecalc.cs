using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace make_my_own_contril_test1
{
    public partial class ctrlsimplecalc : UserControl
    {
        public ctrlsimplecalc()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            lblResults.Text =  (Convert.ToDouble(textBox1.Text) + Convert.ToDouble(textBox2.Text)).ToString();

        }

        public double Result
        {
            get
            {
                return Convert.ToDouble(lblResults.Text);

            }
        }
    }
}
