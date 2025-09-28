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
    public partial class FindPastLeague : Form
    {
        public FindPastLeague()
        {
            InitializeComponent();
        }

        private void FindPastLeague_Load(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int enteredTournamentID;
            string Type = null;
            if (int.TryParse(textBox1.Text, out enteredTournamentID))
            {
                if (CheckTournamentID(enteredTournamentID, out Type))
                {
                    if (Type == "Division 1")
                    {
                        ViewLeague viewLeague = new ViewLeague(enteredTournamentID, Type);
                        viewLeague.Show();
                    }
                    else if (Type == "Division 2")
                    {
                        ViewLeague viewLeague = new ViewLeague(enteredTournamentID, Type);
                        viewLeague.Show();
                    }
                    else if (Type == "Knockout 3")
                    {
                        ViewKnockout2 viewKnockout2 = new ViewKnockout2(enteredTournamentID);
                        viewKnockout2.Show();
                    }
                    else if (Type == "Knockout")
                    {
                        ViewKnockout viewKnockout = new ViewKnockout(enteredTournamentID);
                        viewKnockout.Show();
                    }
                }
                else
                {
                    MessageBox.Show("Invalid TournamentID. Please enter a valid ID.");
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid TournamentID.");
            }
        }
        private bool CheckTournamentID(int tournamentID, out string type)
        {
            // Used to check if the entered TournamentID exists
            string connectionString = "server=ND-COMPSCI;user id=S2201834_S_Mehreteab;password=NeaNdcoll-34;database=s_mehreteab_db";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                // Check if the tournamentID exists
                string query = "SELECT COUNT(*) FROM tournament WHERE TournamentID = @TournamentID";
                MySqlCommand command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@TournamentID", tournamentID);
                int count = Convert.ToInt32(command.ExecuteScalar());

                // If the tournamentID exists, retrieve its type
                if (count > 0)
                {
                    string query2 = "SELECT TournamentType FROM tournament WHERE TournamentID = @TournamentID";
                    MySqlCommand command2 = new MySqlCommand(query2, connection);
                    command2.Parameters.AddWithValue("@TournamentID", tournamentID);
                    type = command2.ExecuteScalar().ToString();
                }
                else
                {
                    type = null; // Indicates tournamentID does not exist
                }

                connection.Close();
                return count > 0;
            }
        }

    }
}
