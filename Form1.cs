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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void ctrlsimplecalc1_Load(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int numOFcalcs = 0;

            if (int.TryParse(ctrlsimplecalc1.Result.ToString(), out  numOFcalcs))
            {
                Form frm = new Form2(numOFcalcs);
                frm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Please enter valid numbers in both calculators.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ctrlsimplecalc1.Focus();
            }

        }

      
    }
}
