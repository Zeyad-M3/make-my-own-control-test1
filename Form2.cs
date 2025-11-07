using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;

namespace make_my_own_contril_test1
{
    public partial class Form2 : Form
    {
        private int _num;
        private string _name;
        public Form2(int num)
        {
            InitializeComponent();
            _num = num;
        }

        public Form2(string name)
        {
            InitializeComponent();
            _name = name;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
          
                label1.Text = _name;
           
            label1.Text = _num.ToString();
             System.Media.SoundPlayer player = new SoundPlayer(@"C:\Users\A.S\Downloads\Lion Roar Sound Effect.wav");
            player.Play();

        }



        private void label1_Click(object sender, EventArgs e)
        {
            

        }
    }
}
