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
    public partial class LeagueWinner2 : Form
    {
        public LeagueWinner2(string winner, string runnerup, string cupnames)
        {
            InitializeComponent();
            label3.Text = winner;
            label4.Text = runnerup;
            string connectionString = "server=ND-COMPSCI;user id=S2201834_S_Mehreteab;password=NeaNdcoll-34;database=s_mehreteab_db";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT TournamentID FROM tournament WHERE TournamentName = '" + cupnames + "'";
                MySqlCommand command3 = new MySqlCommand(query, connection);
                MySqlDataReader reader3 = command3.ExecuteReader();
                reader3.Read();
                int ID = int.Parse(reader3.GetString(0));
                reader3.Close();
                connection.Close();
                connection.Open();
                string query2 = "SELECT CompetitorID FROM competitor WHERE CompetitorName = '" + label3.Text + "'";
                MySqlCommand command2 = new MySqlCommand(query2, connection);
                MySqlDataReader reader2 = command2.ExecuteReader();
                reader2.Read();
                int ID1 = int.Parse(reader2.GetString(0));
                reader2.Close();
                connection.Close();
                connection.Open();
                string query4 = "SELECT CompetitorID FROM competitor WHERE CompetitorName = '" + label4.Text + "'";
                MySqlCommand command4 = new MySqlCommand(query4, connection);
                MySqlDataReader reader4 = command4.ExecuteReader();
                reader4.Read();
                int ID2 = int.Parse(reader4.GetString(0));
                reader4.Close();
                connection.Close();
                connection.Open();
                string query3 = "INSERT INTO Results (TournamentID, CompetitorID1, CompetitorID2) " +
                    "Values ( '" + ID + "' ,'" + ID1 + "' , '" + ID2 + "')";
                MySqlCommand command = new MySqlCommand(query3, connection);
                MySqlDataReader reader5 = command.ExecuteReader();
                reader5.Read();
                reader5.Close();
                connection.Close();
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
