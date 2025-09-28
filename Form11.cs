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
    public partial class Form11 : Form
    {
        public Form11(string C)
        {
            InitializeComponent();
            label1.Text = C;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string[] names = new string[20];
            int[] total = new int[20];
            int[] wins = new int[20];
            int[] loss = new int[20];
            int[] draw = new int[20];
            int round = 1;
            for (int i = 0; i < 20; i++)
            {
                total[i] = 0;
                wins[i] = 0;
                loss[i] = 0;
                draw[i] = 0;
            }
            names[0] = textBox1.Text;
            names[1] = textBox2.Text;
            names[2] = textBox3.Text;
            names[3] = textBox4.Text;
            names[4] = textBox5.Text;
            names[5] = textBox6.Text;
            names[6] = textBox7.Text;
            names[7] = textBox8.Text;
            names[8] = textBox9.Text;
            names[9] = textBox10.Text;
            names[10] = textBox11.Text;
            names[11] = textBox12.Text;
            names[12] = textBox13.Text;
            names[13] = textBox14.Text;
            names[14] = textBox15.Text;
            names[15] = textBox16.Text;
            names[16] = textBox17.Text;
            names[17] = textBox18.Text;
            names[18] = textBox19.Text;
            names[19] = textBox20.Text;
            string Cupname = textBox21.Text;
            string Cup = label1.Text;
            int empty = 0;
            for (int i = 0; i < 20; i++)
            {
                if (string.IsNullOrWhiteSpace(names[i]))
                {
                    empty = empty + 1;
                }
            }
            if (string.IsNullOrWhiteSpace(Cupname))
            {
                empty = empty + 1;
            }
            else
            {
                string connectionString = "server=ND-COMPSCI;user id=S2201834_S_Mehreteab;password=NeaNdcoll-34;database=s_mehreteab_db";
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {

                    connection.Open();

                    string query = null;
                    query = "INSERT INTO tournament (TournamentName, TournamentType) Values" +
                            " ( '" + Cupname + "','" + Cup + "')";
                    MySqlCommand command = new MySqlCommand(query, connection);
                    MySqlDataReader reader = command.ExecuteReader();
                    reader.Close();
                    connection.Close();
                }
            }
            if (empty == 0)
            {
                string connectionString = "server=ND-COMPSCI;user id=S2201834_S_Mehreteab;password=NeaNdcoll-34;database=s_mehreteab_db";

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {

                    connection.Open();

                    string query = "SELECT TournamentID FROM tournament WHERE TournamentName = '" + Cupname + "'";
                    MySqlCommand command3 = new MySqlCommand(query, connection);
                    MySqlDataReader reader3 = command3.ExecuteReader();
                    reader3.Read();
                    int ID = int.Parse(reader3.GetString(0));
                    reader3.Close();
                    connection.Close();

                    connection.Open();
                    for (int i = 0; i < 20; i++)
                    {

                        string query2 = "INSERT INTO competitor (TournamentID, CompetitorName, `Total`, `Win`, `Draw`, `Loss`) Values" +
                            "( '" + ID + "','" + names[i] + "' , '" + 0 + "' , ' " + 0 + " ' , ' " + 0 + "', ' " + 0 + "')";
                        MySqlCommand command2 = new MySqlCommand(query2, connection);
                        int execute = command2.ExecuteNonQuery();
                    }
                    connection.Close();
                }
                LeagueVerse leagueVerse = new LeagueVerse(names, Cup, total, wins, loss, draw, round, Cupname);
                leagueVerse.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Make sure all boxes have been filled.");
            }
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

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox12_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox11_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox10_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox16_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox15_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox14_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox13_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox20_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox17_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox18_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox19_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
