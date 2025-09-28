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
    public partial class ViewRound : Form
    {
        public ViewRound(int round, int tID)
        {
            InitializeComponent();
            label102.Text = round.ToString();

            string connectionString = "server=ND-COMPSCI;user id=S2201834_S_Mehreteab;password=NeaNdcoll-34;database=s_mehreteab_db";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                // Fetch CompetitorID1, CompetitorID2, Score1, and Score2 from matches table for the specified round
                string query = "SELECT CompetitorID1, CompetitorID2, Score1, Score2 FROM `match` WHERE RoundNo = @RoundNo AND TournamentID = @TournamentID";
                MySqlCommand command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@RoundNo", round);
                command.Parameters.AddWithValue("@TournamentID", tID);


                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    int labelIndex = 1; // Initial label index
                    while (reader.Read() && labelIndex <= 10)
                    {
                        int competitorID1 = reader.GetInt32("CompetitorID1");
                        int competitorID2 = reader.GetInt32("CompetitorID2");
                        int score1 = reader.GetInt32("Score1");
                        int score2 = reader.GetInt32("Score2");

                        // Set CompetitorID1, CompetitorID2, Score1, and Score2 to the appropriate labels
                        Label labelID1 = (Label)this.Controls.Find("label" + labelIndex, true)[0];
                        labelID1.Text = GetCompetitorName(competitorID1);

                        Label labelID2 = (Label)this.Controls.Find("label" + (21 - labelIndex), true)[0];
                        labelID2.Text = GetCompetitorName(competitorID2);

                        Label labelScore1 = (Label)this.Controls.Find("label" + (20 + labelIndex), true)[0];
                        labelScore1.Text = score1.ToString();

                        Label labelScore2 = (Label)this.Controls.Find("label" + (41 - labelIndex), true)[0];
                        labelScore2.Text = score2.ToString();

                        labelIndex++; // Move to the next set of labels
                    }
                }

                connection.Close();
            }
        }

        private string GetCompetitorName(int competitorID)
        {
            string name = "";
            string connectionString = "server=ND-COMPSCI;user id=S2201834_S_Mehreteab;password=NeaNdcoll-34;database=s_mehreteab_db";
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT CompetitorName FROM competitor WHERE CompetitorID = @CompetitorID";
                MySqlCommand command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@CompetitorID", competitorID);

                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        name = reader["CompetitorName"].ToString();
                    }
                }

                connection.Close();
            }
            return name;
        }



        private void ViewRound_Load(object sender, EventArgs e)
        {

        }

        private void label102_Click(object sender, EventArgs e)
        {

        }
    }
}
