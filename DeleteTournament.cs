using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Form2
{
    public partial class DeleteTournament : Form
    {
        public DeleteTournament(int tID)
        {
            InitializeComponent();
            label4.Text = tID.ToString();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int tID = int.Parse(label4.Text);
            string connectionString = "server=ND-COMPSCI;user id=S2201834_S_Mehreteab;password=NeaNdcoll-34;database=s_mehreteab_db";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                string deleteResultsQuery = "DELETE FROM results WHERE TournamentID = @TournamentID";
                string deleteMatchQuery = "DELETE FROM `match` WHERE TournamentID = @TournamentID";
                string deleteCompetitorQuery = "DELETE FROM competitor WHERE TournamentID = @TournamentID";
                string deleteTournamentQuery = "DELETE FROM tournament WHERE TournamentID = @TournamentID";

                connection.Open();

                // Delete from results table
                MySqlCommand deleteResultsCommand = new MySqlCommand(deleteResultsQuery, connection);
                deleteResultsCommand.Parameters.AddWithValue("@TournamentID", tID);
                deleteResultsCommand.ExecuteNonQuery();

                // Delete from match table
                MySqlCommand deleteMatchCommand = new MySqlCommand(deleteMatchQuery, connection);
                deleteMatchCommand.Parameters.AddWithValue("@TournamentID", tID);
                deleteMatchCommand.ExecuteNonQuery();

                // Delete from competitor table
                MySqlCommand deleteCompetitorCommand = new MySqlCommand(deleteCompetitorQuery, connection);
                deleteCompetitorCommand.Parameters.AddWithValue("@TournamentID", tID);
                deleteCompetitorCommand.ExecuteNonQuery();

                // Delete from tournament table
                MySqlCommand deleteTournamentCommand = new MySqlCommand(deleteTournamentQuery, connection);
                deleteTournamentCommand.Parameters.AddWithValue("@TournamentID", tID);
                deleteTournamentCommand.ExecuteNonQuery();

                connection.Close();
            }
            MessageBox.Show("Tournament Deleted");
            FindPastLeague findPastLeague = new FindPastLeague();
            findPastLeague.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Tournament NOT Deleted");
            FindPastLeague findPastLeague = new FindPastLeague();
            findPastLeague.Show();
        }
    }
}
