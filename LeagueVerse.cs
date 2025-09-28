using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using MySql.Data.MySqlClient;
namespace Form2
{
    public partial class LeagueVerse : Form
    {
        public LeagueVerse(string[] arrForm11, string cup, int[] total, int[] win, int[] Loss, int[] draw, int Round, string cupname)
        {
            InitializeComponent();
            label1.Text = arrForm11[0];
            label2.Text = arrForm11[1];
            label3.Text = arrForm11[2];
            label4.Text = arrForm11[3];
            label5.Text = arrForm11[4];
            label6.Text = arrForm11[5];
            label7.Text = arrForm11[6];
            label8.Text = arrForm11[7];
            label9.Text = arrForm11[8];
            label10.Text = arrForm11[9];
            label11.Text = arrForm11[10];
            label12.Text = arrForm11[11];
            label13.Text = arrForm11[12];
            label14.Text = arrForm11[13];
            label15.Text = arrForm11[14];
            label16.Text = arrForm11[15];
            label17.Text = arrForm11[16];
            label18.Text = arrForm11[17];
            label19.Text = arrForm11[18];
            label20.Text = arrForm11[19];
            label101.Text = cup;
            label102.Text = Round.ToString();
            label104.Text = cupname;
            label40.Text = win[0].ToString();
            label39.Text = win[1].ToString();
            label38.Text = win[2].ToString();
            label37.Text = win[3].ToString();
            label36.Text = win[4].ToString();
            label35.Text = win[5].ToString();
            label34.Text = win[6].ToString();
            label33.Text = win[7].ToString();
            label32.Text = win[8].ToString();
            label31.Text = win[9].ToString();
            label30.Text = win[10].ToString();
            label29.Text = win[11].ToString();
            label28.Text = win[12].ToString();
            label27.Text = win[13].ToString();
            label26.Text = win[14].ToString();
            label25.Text = win[15].ToString();
            label24.Text = win[16].ToString();
            label23.Text = win[17].ToString();
            label22.Text = win[18].ToString();
            label21.Text = win[19].ToString();
            label60.Text = draw[0].ToString();
            label59.Text = draw[1].ToString();
            label58.Text = draw[2].ToString();
            label57.Text = draw[3].ToString();
            label56.Text = draw[4].ToString();
            label55.Text = draw[5].ToString();
            label54.Text = draw[6].ToString();
            label53.Text = draw[7].ToString();
            label52.Text = draw[8].ToString();
            label51.Text = draw[9].ToString();
            label50.Text = draw[10].ToString();
            label49.Text = draw[11].ToString();
            label48.Text = draw[12].ToString();
            label47.Text = draw[13].ToString();
            label46.Text = draw[14].ToString();
            label45.Text = draw[15].ToString();
            label44.Text = draw[16].ToString();
            label43.Text = draw[17].ToString();
            label42.Text = draw[18].ToString();
            label41.Text = draw[19].ToString();
            label80.Text = Loss[0].ToString();
            label79.Text = Loss[1].ToString();
            label78.Text = Loss[2].ToString();
            label77.Text = Loss[3].ToString();
            label76.Text = Loss[4].ToString();
            label75.Text = Loss[5].ToString();
            label74.Text = Loss[6].ToString();
            label73.Text = Loss[7].ToString();
            label72.Text = Loss[8].ToString();
            label71.Text = Loss[9].ToString();
            label70.Text = Loss[10].ToString();
            label69.Text = Loss[11].ToString();
            label68.Text = Loss[12].ToString();
            label67.Text = Loss[13].ToString();
            label66.Text = Loss[14].ToString();
            label65.Text = Loss[15].ToString();
            label64.Text = Loss[16].ToString();
            label63.Text = Loss[17].ToString();
            label62.Text = Loss[18].ToString();
            label61.Text = Loss[19].ToString();
            label100.Text = total[0].ToString();
            label99.Text = total[1].ToString();
            label98.Text = total[2].ToString();
            label97.Text = total[3].ToString();
            label96.Text = total[4].ToString();
            label95.Text = total[5].ToString();
            label94.Text = total[6].ToString();
            label93.Text = total[7].ToString();
            label92.Text = total[8].ToString();
            label91.Text = total[9].ToString();
            label90.Text = total[10].ToString();
            label89.Text = total[11].ToString();
            label88.Text = total[12].ToString();
            label87.Text = total[13].ToString();
            label86.Text = total[14].ToString();
            label85.Text = total[15].ToString();
            label84.Text = total[16].ToString();
            label83.Text = total[17].ToString();
            label82.Text = total[18].ToString();
            label81.Text = total[19].ToString();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string[] Teams = new string[20];
            Teams[0] = label1.Text;
            Teams[1] = label2.Text;
            Teams[2] = label3.Text;
            Teams[3] = label4.Text;
            Teams[4] = label5.Text;
            Teams[5] = label6.Text;
            Teams[6] = label7.Text;
            Teams[7] = label8.Text;
            Teams[8] = label9.Text;
            Teams[9] = label10.Text;
            Teams[10] = label11.Text;
            Teams[11] = label12.Text;
            Teams[12] = label13.Text;
            Teams[13] = label14.Text;
            Teams[14] = label15.Text;
            Teams[15] = label16.Text;
            Teams[16] = label17.Text;
            Teams[17] = label18.Text;
            Teams[18] = label19.Text;
            Teams[19] = label20.Text;
            int[] Wins = new int[20];
            Wins[0] = int.Parse(label40.Text);
            Wins[1] = int.Parse(label39.Text);
            Wins[2] = int.Parse(label38.Text);
            Wins[3] = int.Parse(label37.Text);
            Wins[4] = int.Parse(label36.Text);
            Wins[5] = int.Parse(label35.Text);
            Wins[6] = int.Parse(label34.Text);
            Wins[7] = int.Parse(label33.Text);
            Wins[8] = int.Parse(label32.Text);
            Wins[9] = int.Parse(label31.Text);
            Wins[10] = int.Parse(label30.Text);
            Wins[11] = int.Parse(label29.Text);
            Wins[12] = int.Parse(label28.Text);
            Wins[13] = int.Parse(label27.Text);
            Wins[14] = int.Parse(label26.Text);
            Wins[15] = int.Parse(label25.Text);
            Wins[16] = int.Parse(label24.Text);
            Wins[17] = int.Parse(label23.Text);
            Wins[18] = int.Parse(label22.Text);
            Wins[19] = int.Parse(label21.Text);
            int[] Draw = new int[20];
            Draw[0] = int.Parse(label60.Text);
            Draw[1] = int.Parse(label59.Text);
            Draw[2] = int.Parse(label58.Text);
            Draw[3] = int.Parse(label57.Text);
            Draw[4] = int.Parse(label56.Text);
            Draw[5] = int.Parse(label55.Text);
            Draw[6] = int.Parse(label54.Text);
            Draw[7] = int.Parse(label53.Text);
            Draw[8] = int.Parse(label52.Text);
            Draw[9] = int.Parse(label51.Text);
            Draw[10] = int.Parse(label50.Text);
            Draw[11] = int.Parse(label49.Text);
            Draw[12] = int.Parse(label48.Text);
            Draw[13] = int.Parse(label47.Text);
            Draw[14] = int.Parse(label46.Text);
            Draw[15] = int.Parse(label45.Text);
            Draw[16] = int.Parse(label44.Text);
            Draw[17] = int.Parse(label43.Text);
            Draw[18] = int.Parse(label42.Text);
            Draw[19] = int.Parse(label41.Text);
            int[] loss = new int[20];
            loss[0] = int.Parse(label80.Text);
            loss[1] = int.Parse(label79.Text);
            loss[2] = int.Parse(label78.Text);
            loss[3] = int.Parse(label77.Text);
            loss[4] = int.Parse(label76.Text);
            loss[5] = int.Parse(label75.Text);
            loss[6] = int.Parse(label74.Text);
            loss[7] = int.Parse(label73.Text);
            loss[8] = int.Parse(label72.Text);
            loss[9] = int.Parse(label71.Text);
            loss[10] = int.Parse(label70.Text);
            loss[11] = int.Parse(label69.Text);
            loss[12] = int.Parse(label68.Text);
            loss[13] = int.Parse(label67.Text);
            loss[14] = int.Parse(label66.Text);
            loss[15] = int.Parse(label65.Text);
            loss[16] = int.Parse(label64.Text);
            loss[17] = int.Parse(label63.Text);
            loss[18] = int.Parse(label62.Text);
            loss[19] = int.Parse(label61.Text);
            int[] total = new int[20];
            total[0] = int.Parse(label100.Text);
            total[1] = int.Parse(label99.Text);
            total[2] = int.Parse(label98.Text);
            total[3] = int.Parse(label97.Text);
            total[4] = int.Parse(label96.Text);
            total[5] = int.Parse(label95.Text);
            total[6] = int.Parse(label94.Text);
            total[7] = int.Parse(label93.Text);
            total[8] = int.Parse(label92.Text);
            total[9] = int.Parse(label91.Text);
            total[10] = int.Parse(label90.Text);
            total[11] = int.Parse(label89.Text);
            total[12] = int.Parse(label88.Text);
            total[13] = int.Parse(label87.Text);
            total[14] = int.Parse(label86.Text);
            total[15] = int.Parse(label85.Text);
            total[16] = int.Parse(label84.Text);
            total[17] = int.Parse(label83.Text);
            total[18] = int.Parse(label82.Text);
            total[19] = int.Parse(label81.Text);
            int[] score = new int[10];
            int[] score2 = new int[10];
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
            if (string.IsNullOrWhiteSpace(textBox9.Text))
            {
                empty = 1;
            }
            if (string.IsNullOrWhiteSpace(textBox10.Text))
            {
                empty = 1;
            }
            if (string.IsNullOrWhiteSpace(textBox11.Text))
            {
                empty = 1;
            }
            if (string.IsNullOrWhiteSpace(textBox12.Text))
            {
                empty = 1;
            }
            if (string.IsNullOrWhiteSpace(textBox13.Text))
            {
                empty = 1;
            }
            if (string.IsNullOrWhiteSpace(textBox14.Text))
            {
                empty = 1;
            }
            if (string.IsNullOrWhiteSpace(textBox15.Text))
            {
                empty = 1;
            }
            if (string.IsNullOrWhiteSpace(textBox16.Text))
            {
                empty = 1;
            }
            if (string.IsNullOrWhiteSpace(textBox17.Text))
            {
                empty = 1;
            }
            if (string.IsNullOrWhiteSpace(textBox18.Text))
            {
                empty = 1;
            }
            if (string.IsNullOrWhiteSpace(textBox19.Text))
            {
                empty = 1;
            }
            if (string.IsNullOrWhiteSpace(textBox20.Text))
            {
                empty = 1;
            }
            int.TryParse(textBox1.Text, out score[0]);
            int.TryParse(textBox20.Text, out score2[0]);
            int.TryParse(textBox2.Text, out score[1]);
            int.TryParse(textBox19.Text, out score2[1]);
            int.TryParse(textBox3.Text, out score[2]);
            int.TryParse(textBox18.Text, out score2[2]);
            int.TryParse(textBox4.Text, out score[3]);
            int.TryParse(textBox17.Text, out score2[3]);
            int.TryParse(textBox5.Text, out score[4]);
            int.TryParse(textBox16.Text, out score2[4]);
            int.TryParse(textBox6.Text, out score[5]);
            int.TryParse(textBox15.Text, out score2[5]);
            int.TryParse(textBox7.Text, out score[6]);
            int.TryParse(textBox14.Text, out score2[6]);
            int.TryParse(textBox8.Text, out score[7]);
            int.TryParse(textBox13.Text, out score2[7]);
            int.TryParse(textBox9.Text, out score[8]);
            int.TryParse(textBox12.Text, out score2[8]);
            int.TryParse(textBox10.Text, out score[9]);
            int.TryParse(textBox11.Text, out score2[9]);
            int Temp = 0;
            int Round = int.Parse(label102.Text);
            string Cupname = label104.Text;
            if (empty == 0)
            {
                for (int i = 0; i < 10; i++)
                {
                    if (score[i] > score2[i])
                    {
                        total[i] += 3;
                        total[19 - i] += 0;
                        Wins[i] += 1;
                        loss[19 - i] += 1;
                    }
                    else if (score[i] < score2[i])
                    {
                        total[i] += 0;
                        total[19 - i] += 3;
                        Wins[19 - i] += 1;
                        loss[i] += 1;
                    }
                    else
                    {
                        total[i] += 1;
                        total[19 - i] += 1;
                        Draw[i] += 1;
                        Draw[19 - i] += 1;
                    }
                    Temp = Wins[i] * 3; //Logic Error with Draws and Losses, Total and Wins used to control it
                    Draw[i] = total[i] - Temp;
                    loss[i] = Round - Wins[i] - Draw[i];
                    Temp = Wins[19 - i] * 3;
                    Draw[19 - i] = total[19 - i] - Temp;
                    loss[19 - i] = Round - Wins[19 - i] - Draw[19 - i];
                }
                string connectionString = "server=ND-COMPSCI;user id=S2201834_S_Mehreteab;password=NeaNdcoll-34;database=s_mehreteab_db";
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    string query2 = "SELECT TournamentID FROM tournament WHERE TournamentName = '" + Cupname + "'";
                    MySqlCommand command3 = new MySqlCommand(query2, connection);
                    MySqlDataReader reader3 = command3.ExecuteReader();
                    reader3.Read();
                    int ID = int.Parse(reader3.GetString(0));
                    reader3.Close();
                    connection.Close();
                    int[] ID1 = new int[20];
                    for (int i = 0; i < 20; i++)
                    {
                        connection.Open();
                        string query = "SELECT CompetitorID FROM competitor WHERE CompetitorName = @TeamName AND TournamentID = @TournamentID";
                        using (MySqlCommand command = new MySqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@TeamName", Teams[i]);
                            command.Parameters.AddWithValue("@TournamentID", ID);
                            using (MySqlDataReader reader = command.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    ID1[i] = reader.GetInt32(0);
                                }
                            }
                        }
                        connection.Close();
                    }
                    for (int k = 0; k < 10; k++)
                    {
                        connection.Open();
                        string query = "INSERT INTO `match` (TournamentID, RoundNo, CompetitorID1, CompetitorID2, Score1, Score2) Values " +
                            "( '" + ID + "','" + Round + "','" + ID1[k] + "','" + ID1[19 - k] + "','" + score[k] + "','" + score2[k] + "')";
                        MySqlCommand command2 = new MySqlCommand(query, connection);
                        command2.ExecuteNonQuery();
                        connection.Close();
                    }
                }
                RotateTeams(Teams, total, Wins, loss, Draw);
                string Cup = label101.Text;
                Round = Round + 1;
                if (Round < 20)
                {
                    LeagueShow leagueShow = new LeagueShow(Teams, Cup, total, Wins, loss, Draw, Round, Cupname);
                    leagueShow.Show();
                    this.Hide();
                }
                else
                {
                    BubbleSortArrays(total, Teams, Wins, Draw, loss);
                    string[] namesOG = new string[20];
                    int[] totalOG = new int[20];
                    int[] WinsOG = new int[20];
                    int[] lossOG = new int[20];
                    int[] DrawOG = new int[20];
                    for (int i = 0; i < 20; i++)
                    {
                        totalOG[i] = 0;
                        WinsOG[i] = 0;
                        lossOG[i] = 0;
                        DrawOG[i] = 0;
                        namesOG[i] = null;
                    }
                    LeagueSort leagueSort = new LeagueSort(Teams, Cup, total, Wins, loss, Draw, Round, totalOG, WinsOG, DrawOG, lossOG, namesOG, Cupname);
                    leagueSort.Show();
                    this.Hide();
                }
            }
            else
            {
                MessageBox.Show("Make sure all boxes have been filled.");
            }
        }
        static void RotateTeams(string[] competitors, int[] total, int[] win, int[] loss, int[] draw)
        {
            // Rotate the teams in the list, excluding the first team
            string temp = competitors[1];
            int tempTotal = total[1];
            int tempWin = win[1];
            int tempLoss = loss[1];
            int tempDraw = draw[1];
            for (int i = 1; i < 19; i++)
            {
                competitors[i] = competitors[i + 1];
                total[i] = total[i + 1]; ;
                win[i] = win[i + 1];
                loss[i] = loss[i + 1];
                draw[i] = draw[i + 1];
            }
            competitors[20 - 1] = temp;
            total[20 - 1] = tempTotal;
            win[20 - 1] = tempWin;
            loss[20 - 1] = tempLoss;
            draw[20 - 1] = tempDraw;

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label100_Click(object sender, EventArgs e)
        {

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
    }
}
