using Google.Protobuf.WellKnownTypes;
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
    public partial class Form6 : Form
    {
        public Form6(string[] arrForm5, string[] arrForm42, string cup, string cupnames)
        {
            InitializeComponent();
            label1.Text = arrForm42[0];
            label2.Text = arrForm42[1];
            label3.Text = arrForm42[2];
            label4.Text = arrForm42[3];
            label5.Text = arrForm42[4];
            label6.Text = arrForm42[5];
            label7.Text = arrForm42[6];
            label8.Text = arrForm42[7];
            label9.Text = arrForm5[0];
            label10.Text = arrForm5[1];
            label11.Text = arrForm5[2];
            label12.Text = arrForm5[3];
            label15.Text = cupnames;
            label16.Text = cup;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int[] scores = new int[4];
            string[] names3 = new string[2];
            string[] bronze = new string[2];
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
            int.TryParse(textBox1.Text, out scores[0]);
            int.TryParse(textBox2.Text, out scores[1]);
            int.TryParse(textBox3.Text, out scores[2]);
            int.TryParse(textBox4.Text, out scores[3]);
            if (scores[0] > scores[1])
            {
                names3[0] = label9.Text;
                bronze[0] = label10.Text;
            }
            else if (scores[0] < scores[1])
            {
                names3[0] = label10.Text;
                bronze[0] = label9.Text;
            }
            else
            {
                empty = 1;
            }
            if (scores[2] < scores[3])
            {
                names3[1] = label11.Text;
                bronze[1] = label12.Text;
            }
            else if (scores[2] > scores[3])
            {
                names3[1] = label12.Text;
                bronze[1] = label11.Text;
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
            string[] namesOG2 = new string[4];
            namesOG2[0] = label9.Text;
            namesOG2[1] = label10.Text;
            namesOG2[2] = label11.Text;
            namesOG2[3] = label12.Text;
            string Cup = label16.Text;
            string Cupnames = label15.Text;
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
                    int[] ID1 = new int[2];
                    int[] ID2 = new int[2];
                    for (int i = 0; i < 4; i = i + 2)
                    {
                        connection.Open();
                        string query3 = "SELECT CompetitorID FROM competitor WHERE CompetitorName = @CompetitorName AND TournamentID = @TournamentID";
                        MySqlCommand command = new MySqlCommand(query3, connection);
                        command.Parameters.AddWithValue("@CompetitorName", namesOG2[i]);
                        command.Parameters.AddWithValue("@TournamentID", ID);
                        MySqlDataReader reader2 = command.ExecuteReader();
                        reader2.Read();
                        b = i / 2;
                        ID1[b] = int.Parse(reader2.GetString(0));
                        reader2.Close();
                        connection.Close();
                    }
                    for (int j = 0; j < 4; j = j + 2)
                    {
                        connection.Open();
                        string query4 = "SELECT CompetitorID FROM competitor WHERE CompetitorName = @CompetitorName AND TournamentID = @TournamentID";
                        MySqlCommand command4 = new MySqlCommand(query4, connection);
                        command4.Parameters.AddWithValue("@CompetitorName", namesOG2[j + 1]);
                        command4.Parameters.AddWithValue("@TournamentID", ID);
                        MySqlDataReader reader4 = command4.ExecuteReader();
                        reader4.Read();
                        c = j / 2;
                        ID2[c] = int.Parse(reader4.GetString(0));
                        reader4.Close();
                        connection.Close();
                    }
                    for (int k = 0; k < 4; k = k + 2)
                    {
                        a = k / 2;
                        connection.Open();
                        string query = "INSERT INTO `match` (TournamentID, RoundNo, CompetitorID1, CompetitorID2, Score1, Score2) Values " +
                            "( '" + ID + "','" + 2 + "','" + ID1[a] + "','" + ID2[a] + "','" + scores[k] + "','" + scores[k + 1] + "')";
                        MySqlCommand command2 = new MySqlCommand(query, connection);
                        command2.ExecuteNonQuery();
                        connection.Close();
                    }
                }
                if (Cup == "Knockout 3")
                {
                    Form9 form9 = new Form9(names3, namesOG2, namesOG, Cup, bronze, Cupnames);
                    form9.Show();
                }
                else if (Cup == "Knockout")
                {
                    Form7 form7 = new Form7(names3, namesOG2, namesOG, Cup, Cupnames);
                    form7.Show();
                }
                this.Hide();
            }
            else
            {
                MessageBox.Show("Make sure all boxes have been filled and\nmake sure there are no draws.");
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form6_Load(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
