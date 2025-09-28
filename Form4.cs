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
    public partial class Form4 : Form
    {
        public Form4(string cup)
        {
            InitializeComponent();
            label1.Text = cup;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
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

        private void button1_Click(object sender, EventArgs e)
        {
            string[] names = new string[8];
            names[0] = textBox1.Text;
            names[1] = textBox2.Text;
            names[2] = textBox3.Text;
            names[3] = textBox4.Text;
            names[4] = textBox5.Text;
            names[5] = textBox6.Text;
            names[6] = textBox7.Text;
            names[7] = textBox8.Text;
            string Cupname = textBox9.Text;
            string Cup = label1.Text;
            int empty = 0;

            for(int i = 0; i < 8; i++)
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
                    for (int i = 0; i < 8; i++)
                    {
                        
                        string query2 = "INSERT INTO competitor (TournamentID, CompetitorName, `Total`, `Win`, `Draw`, `Loss`) Values" +
                            "( '" + ID + "','" + names[i] + "' , '" + 0 + "' , ' " + 0 + " ' , ' " + 0 + "', ' " + 0 + "')";
                        MySqlCommand command2 = new MySqlCommand(query2, connection);
                        int execute = command2.ExecuteNonQuery();
                    }
                    connection.Close();
                }
                Form5 form5 = new Form5(names, Cup, Cupname);
                form5.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Make sure all boxes have been filled.");
            }

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
