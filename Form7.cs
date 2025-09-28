using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Form2
{
    public partial class Form7 : Form
    {
        public Form7(string[] arrForm6, string[] arrForm52, string[] arrForm43, string cup, string cupnames)
        {
            InitializeComponent();
            label1.Text = arrForm43[0];
            label2.Text = arrForm43[1];
            label3.Text = arrForm43[2];
            label4.Text = arrForm43[3];
            label5.Text = arrForm43[4];
            label6.Text = arrForm43[5];
            label7.Text = arrForm43[6];
            label8.Text = arrForm43[7];
            label9.Text = arrForm52[0];
            label10.Text = arrForm52[1];
            label11.Text = arrForm52[2];
            label12.Text = arrForm52[3];
            label13.Text = arrForm6[0];
            label14.Text = arrForm6[1];
            label15.Text = cupnames;
            label16.Text = cup;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int[] scores = new int[2];
            string[] names4 = new string[2];
            string Cupnames = label15.Text;
            int empty = 0;
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                empty = 1;
            }
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                empty = 1;
            }
            int.TryParse(textBox1.Text, out scores[0]);
            int.TryParse(textBox2.Text, out scores[1]);
            if (scores[0] > scores[1])
            {
                names4[0] = label13.Text;
                names4[1] = label14.Text;
            }
            else if (scores[0] < scores[1])
            {
                names4[0] = label14.Text;
                names4[1] = label13.Text;
            }
            else
            {
                empty = 1;
            }
            if (empty == 0)
            {
                string connectionString = "server=ND-COMPSCI;user id=S2201834_S_Mehreteab;password=NeaNdcoll-34;database=s_mehreteab_db";
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {

                    connection.Open();

                    string query2 = "SELECT TournamentID FROM tournament WHERE TournamentName = '" + Cupnames + "'";
                    MySqlCommand command3 = new MySqlCommand(query2, connection);
                    MySqlDataReader reader3 = command3.ExecuteReader();
                    reader3.Read();
                    int ID = int.Parse(reader3.GetString(0));
                    reader3.Close();
                    connection.Close();

                    connection.Open();
                    string query3 = "SELECT CompetitorID FROM competitor WHERE CompetitorName = '" + names4[0] + "' AND TournamentID = " + ID + "'";
                    MySqlCommand command = new MySqlCommand(query3, connection);
                    MySqlDataReader reader2 = command.ExecuteReader();
                    reader2.Read();
                    int ID1 = int.Parse(reader2.GetString(0));
                    reader2.Close();
                    connection.Close();

                    connection.Open();
                    string query4 = "SELECT CompetitorID FROM competitor WHERE CompetitorName = '" + names4[1] + "' AND TournamentID = " + ID + "'";
                    MySqlCommand command4 = new MySqlCommand(query4, connection);
                    MySqlDataReader reader1 = command4.ExecuteReader();
                    reader1.Read();
                    int ID2 = int.Parse(reader1.GetString(0));
                    reader1.Close();
                    connection.Close();

                    connection.Open();
                    string query = "INSERT INTO `match` (TournamentID, RoundNo, CompetitorID1, CompetitorID2, Score1, Score2) Values" +
                        " ( '" + ID + "','" + 3 + "','" + ID1 + "','" + ID2 + "','" + scores[0] + "','" + scores[1] + "')";
                    MySqlCommand command2 = new MySqlCommand(query, connection);
                    int execute = command2.ExecuteNonQuery();
                    connection.Close();
                }
                Form8 form8 = new Form8(names4, Cupnames);
                form8.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Make sure all boxes have been filled and\nmake sure there are no draws.");
            }
        }

        private void Form7_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
