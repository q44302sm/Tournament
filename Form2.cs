using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
namespace Form2
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string Cup = "Knockout";
            Form4 form4 = new Form4(Cup);
            form4.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string Cup = "Knockout 3";
            Form4 form4 = new Form4(Cup);
            form4.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string Cup = "Division 1";
            Form11 form11 = new Form11(Cup);
            form11.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string Cup = "Division 2";
            Form11 form11 = new Form11(Cup);
            form11.Show();
        }
    }
}
