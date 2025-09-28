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
    public partial class ViewKnockout : Form
    {
        public ViewKnockout(int tID)
        {
            InitializeComponent();
            label35.Text = tID.ToString();
            string connectionString = "server=ND-COMPSCI;user id=S2201834_S_Mehreteab;password=NeaNdcoll-34;database=s_mehreteab_db";
            
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                // Initialize arrays to store competitor names and scores for each round
                string[] competitorNamesRound1 = new string[8];
                int[] scoresRound1 = new int[8];
                string[] competitorNamesRound2 = new string[4];
                int[] scoresRound2 = new int[4];

                string query2 = "SELECT TournamentName FROM tournament WHERE TournamentID = @TournamentID";
                MySqlCommand command2 = new MySqlCommand(query2, connection);
                command2.Parameters.AddWithValue("@TournamentID", tID);
                string tname = command2.ExecuteScalar().ToString();
                label19.Text = tname;

                string query3 = "SELECT CompetitorID1 FROM results WHERE TournamentID = @TournamentID";
                MySqlCommand command3 = new MySqlCommand(query3, connection);
                command3.Parameters.AddWithValue("@TournamentID", tID);
                MySqlDataReader reader3 = command3.ExecuteReader();
                reader3.Read();
                int winnerID = int.Parse(reader3.GetString(0));
                reader3.Close();

                string query4 = "SELECT CompetitorName FROM competitor WHERE CompetitorID = @CompetitorID";
                MySqlCommand command4 = new MySqlCommand(query4, connection);
                command4.Parameters.AddWithValue("@CompetitorID", winnerID);
                string winner = command4.ExecuteScalar().ToString();
                label16.Text = winner;

                string query5 = "SELECT CompetitorID2 FROM results WHERE TournamentID = @TournamentID";
                MySqlCommand command5 = new MySqlCommand(query5, connection);
                command5.Parameters.AddWithValue("@TournamentID", tID);
                MySqlDataReader reader5 = command5.ExecuteReader();
                reader5.Read();
                int runnerID = int.Parse(reader5.GetString(0));
                reader5.Close();

                string query6 = "SELECT CompetitorName FROM competitor WHERE CompetitorID = @CompetitorID";
                MySqlCommand command6 = new MySqlCommand(query6, connection);
                command6.Parameters.AddWithValue("@CompetitorID", runnerID);
                string runner = command6.ExecuteScalar().ToString();
                label18.Text = runner;


                for (int round = 1; round <= 3; round++)
                {
                    // Fetch match details along with competitor names for the entered TournamentID and current Round
                    string query = "SELECT m.CompetitorID1, m.CompetitorID2, m.Score1, m.Score2, c1.CompetitorName" +
                        "AS CompetitorName1, c2.CompetitorName AS CompetitorName2 " +
                                    "FROM `match` m " +
                                    "INNER JOIN competitor c1 ON m.CompetitorID1 = c1.CompetitorID " +
                                    "INNER JOIN competitor c2 ON m.CompetitorID2 = c2.CompetitorID " +
                                    "WHERE m.TournamentID = @TournamentID AND m.RoundNo = @RoundNo";
                    MySqlCommand command = new MySqlCommand(query, connection);
                    command.Parameters.AddWithValue("@TournamentID", tID);
                    command.Parameters.AddWithValue("@RoundNo", round);
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        // Displaying competitor names and scores in labels based on round number
                        int index = 0;
                        while (reader.Read())
                        {
                            // Retrieve CompetitorID1, CompetitorID2, Score1, Score2, CompetitorName1, and CompetitorName2
                            int competitorID1 = reader.GetInt32("CompetitorID1");
                            int competitorID2 = reader.GetInt32("CompetitorID2");
                            int score1 = reader.GetInt32("Score1");
                            int score2 = reader.GetInt32("Score2");
                            string competitorName1 = reader.GetString("CompetitorName1");
                            string competitorName2 = reader.GetString("CompetitorName2");

                            if (round == 1)
                            {
                                competitorNamesRound1[index] = competitorName1;
                                competitorNamesRound1[index + 1] = competitorName2;
                                scoresRound1[index] = score1;
                                scoresRound1[index + 1] = score2;
                                index += 2;
                            }
                            else if (round == 2)
                            {
                                competitorNamesRound2[index] = competitorName1;
                                competitorNamesRound2[index + 1] = competitorName2;
                                scoresRound2[index] = score1;
                                scoresRound2[index+ 1] = score2;
                                index += 2;
                            }
                            else if (round == 3)
                            {
                                label13.Text = competitorName1;
                                label14.Text = competitorName2;
                                label33.Text = score1.ToString();
                                label34.Text = score2.ToString();
                            }
                        }
                    }
                }

                // Set label values for round 1 & 2
                SetLabelsForRound1(competitorNamesRound1, scoresRound1);
                SetLabelsForRound2(competitorNamesRound2, scoresRound2);

                connection.Close();
            }
        }

        private void SetLabelsForRound1(string[] competitorNames, int[] scores)
        {
            for (int i = 0; i < 8; i++)
            {
                Label competitorLabel = (Label)this.Controls.Find("label" + (i + 1), true)[0];
                Label scoreLabel = (Label)this.Controls.Find("label" + (i + 21), true)[0];
                competitorLabel.Text = competitorNames[i];
                scoreLabel.Text = scores[i].ToString();
            }
        }

        private void SetLabelsForRound2(string[] competitorNames, int[] scores)
        {
            for (int i = 0; i < 4; i++)
            {
                Label competitorLabel = (Label)this.Controls.Find("label" + (i + 9), true)[0];
                Label scoreLabel = (Label)this.Controls.Find("label" + (i + 29), true)[0];
                competitorLabel.Text = competitorNames[i];
                scoreLabel.Text = scores[i].ToString();
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            int tID = int.Parse(label35.Text);
            DeleteTournament DeleteTournament = new DeleteTournament(tID);
            DeleteTournament.Show();
        }

        private void ViewKnockout_Load(object sender, EventArgs e)
        {

        }
    }
}
