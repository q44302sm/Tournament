using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using MySql.Data.MySqlClient;

namespace Form2
{
    public partial class Form5 : Form
    {
        public Form5(string[] arrForm4, string cup, string cupname)
        {
            
            InitializeComponent();
            label1.Text = arrForm4[0];
            label2.Text = arrForm4[1];
            label3.Text = arrForm4[2];
            label4.Text = arrForm4[3];
            label5.Text = arrForm4[4];
            label6.Text = arrForm4[5];
            label7.Text = arrForm4[6];
            label8.Text = arrForm4[7];
            label15.Text = cupname;
            label16.Text  = cup;
        }

        private void textBox5_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form5_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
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

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int[] scores = new int[8];
            string[] names2 = new string[4];
            int empty = 0;
           
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                empty = 1;
            }
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                empty = 1;
            }
            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                empty = 1;
            }
            if (string.IsNullOrWhiteSpace(textBox4.Text))
            {
                empty = 1;
            }
            if (string.IsNullOrWhiteSpace(textBox5.Text))
            {
                empty = 1;
            }
            if (string.IsNullOrWhiteSpace(textBox6.Text))
            {
                empty = 1;
            }
            if (string.IsNullOrWhiteSpace(textBox7.Text))
            {
                empty = 1;
            }
            if (string.IsNullOrWhiteSpace(textBox8.Text))
            {
                empty = 1;
            }
            int.TryParse(textBox1.Text, out scores[0]);
            int.TryParse(textBox2.Text, out scores[1]);
            int.TryParse(textBox3.Text, out scores[2]);
            int.TryParse(textBox4.Text, out scores[3]);
            int.TryParse(textBox5.Text, out scores[4]);
            int.TryParse(textBox6.Text, out scores[5]);
            int.TryParse(textBox7.Text, out scores[6]);
            int.TryParse(textBox8.Text, out scores[7]);
            if (scores[0] > scores[1])
            {
                names2[0] = label1.Text;
            }
            else if (scores[0] < scores[1])
            {
                names2[0] = label2.Text;
            }
            else
            {
                empty = 1;
            }
            if (scores[2] > scores[3])
            {
                names2[1] = label3.Text;
            }
            else if (scores[2] < scores[3])
            {
                names2[1] = label4.Text;
            }
            else
            {
                empty = 1;
            }
            if (scores[4] > scores[5])
            {
                names2[3] = label8.Text;
            }
            else if (scores[4] < scores[5])
            {
                names2[3] = label7.Text;
            }
            else
            {
                empty = 1;
            }
            if (scores[6] > scores[7])
            {
                names2[2] = label6.Text;
            }
            else if (scores[6] < scores[7])
            {
                names2[2] = label5.Text;
            }
            else
            {
                empty = 1;
            }
            string[] namesOG = new string[8];
            namesOG[0] = label1.Text;
            namesOG[1] = label2.Text;
            namesOG[2] = label3.Text;
            namesOG[3] = label4.Text;
            namesOG[4] = label5.Text;
            namesOG[5] = label6.Text;
            namesOG[6] = label7.Text;
            namesOG[7] = label8.Text;
            string Cupnames = label15.Text;
            string Cup = label16.Text;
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
                    int a = 0;
                    int b = 0;
                    int c = 0;
                    int[] ID1 = new int[4];
                    int[] ID2 = new int[4];
                    for (int i = 0; i < 8; i = i + 2)
                    {
                        connection.Open();
                        string query3 = "SELECT CompetitorID FROM competitor WHERE CompetitorName = @CompetitorName AND TournamentID = @TournamentID";
                        MySqlCommand command = new MySqlCommand(query3, connection);
                        command.Parameters.AddWithValue("@CompetitorName", namesOG[i]);
                        command.Parameters.AddWithValue("@TournamentID", ID);
                        MySqlDataReader reader2 = command.ExecuteReader();
                        reader2.Read();
                        b = i / 2;
                        ID1[b] = int.Parse(reader2.GetString(0));
                        reader2.Close();
                        connection.Close();
                    }
                    for (int j = 0; j < 8; j = j + 2)
                    {
                        connection.Open();
                        string query4 = "SELECT CompetitorID FROM competitor WHERE CompetitorName = @CompetitorName AND TournamentID = @TournamentID";
                        MySqlCommand command4 = new MySqlCommand(query4, connection);
                        command4.Parameters.AddWithValue("@CompetitorName", namesOG[j + 1]);
                        command4.Parameters.AddWithValue("@TournamentID", ID);
                        MySqlDataReader reader4 = command4.ExecuteReader();
                        reader4.Read();
                        c = j / 2;
                        ID2[c] = int.Parse(reader4.GetString(0));
                        reader4.Close();
                        connection.Close();
                    }
                    for (int k = 0; k < 8; k = k + 2)
                    {
                        a = k / 2;
                        connection.Open();
                        string query = "INSERT INTO `match` (TournamentID, RoundNo, CompetitorID1, CompetitorID2, Score1, Score2) Values " +
                            "( '" + ID + "','" + 1 + "','" + ID1[a] + "','" + ID2[a] + "','" + scores[k] + "','" + scores[k + 1] + "')";
                        MySqlCommand command2 = new MySqlCommand(query, connection);
                        command2.ExecuteNonQuery();
                        connection.Close();
                    }
                }
                Form6 form6 = new Form6(names2, namesOG, Cup, Cupnames);
                form6.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Make sure all boxes have been filled and\nmake sure there are no draws.");
            }

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }
    }
}
