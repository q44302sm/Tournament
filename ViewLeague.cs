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
using Org.BouncyCastle.Utilities.IO;
using Org.BouncyCastle.Utilities.Collections;
using static Org.BouncyCastle.Asn1.Cmp.Challenge;

namespace Form2
{
    public partial class ViewLeague : Form
    {
        public ViewLeague(int tID, string type)
        {
            InitializeComponent();
            string connectionString = "server=ND-COMPSCI;user id=S2201834_S_Mehreteab;password=NeaNdcoll-34;database=s_mehreteab_db";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT CompetitorID, CompetitorName, Total, Win, Draw, Loss FROM competitor " +
                               "WHERE TournamentID = @TournamentID";
                MySqlCommand command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@TournamentID", tID);
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    // Initialize arrays to store data
                    int[] competitorIDs = new int[20];
                    string[] competitorNames = new string[20];
                    int[] totalScores = new int[20];
                    int[] wins = new int[20];
                    int[] draws = new int[20];
                    int[] losses = new int[20];

                    int index = 0;
                    while (reader.Read() && index < 20)
                    {
                        competitorIDs[index] = reader.GetInt32("CompetitorID");
                        competitorNames[index] = reader.GetString("CompetitorName");
                        totalScores[index] = reader.GetInt32("Total");
                        wins[index] = reader.GetInt32("Win");
                        draws[index] = reader.GetInt32("Draw");
                        losses[index] = reader.GetInt32("Loss");
                        index++;
                    }

                    // Sort arrays based on total scores
                    BubbleSortArrays(totalScores, competitorNames, wins, draws, losses);

                    // Assign sorted values to labels
                    for (int i = 0; i < index; i++)
                    {
                        Label competitorLabel = (Label)this.Controls.Find("label" + (i + 1), true)[0];
                        Label winLabel = (Label)this.Controls.Find("label" + (21 + i), true)[0];
                        Label drawLabel = (Label)this.Controls.Find("label" + (41 + i), true)[0];
                        Label lossLabel = (Label)this.Controls.Find("label" + (61 + i), true)[0];
                        Label totalLabel = (Label)this.Controls.Find("label" + (81 + i), true)[0];

                        competitorLabel.Text = competitorNames[i];
                        winLabel.Text = wins[i].ToString();
                        drawLabel.Text = draws[i].ToString();
                        lossLabel.Text = losses[i].ToString();
                        totalLabel.Text = totalScores[i].ToString();
                    }
                }
                connection.Close();
            }
            label108.Text = tID.ToString();
        }

        static void BubbleSortArrays(int[] total, string[] names, int[] wins, int[] draws, int[] loss)
        {
            int n = total.Length;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (total[j] > total[j + 1])
                    {
                        // Swap elements in all arrays
                        Swap(ref total[j], ref total[j + 1]);
                        Swap(ref names[j], ref names[j + 1]);
                        Swap(ref wins[j], ref wins[j + 1]);
                        Swap(ref draws[j], ref draws[j + 1]);
                        Swap(ref loss[j], ref loss[j + 1]);
                    }
                }
            }
        }

        // Method to swap two elements of any type
        static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int tID = int.Parse(label108.Text);
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Please Enter a Valid round");
            }
            else
            {
                int round = int.Parse(textBox1.Text);
                if (round < 20 && round > 0)
                {
                    ViewRound viewRound = new ViewRound(round, tID);
                    viewRound.Show();
                }
                else
                {
                    MessageBox.Show("Please Enter a Valid round");
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int tID = int.Parse(label108.Text);
            DeleteTournament DeleteTournament = new DeleteTournament(tID);
            DeleteTournament.Show();

        }
    }
}
