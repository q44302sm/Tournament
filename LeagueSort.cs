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
    public partial class LeagueSort : Form
    {
        public LeagueSort(string[] arrForm11, string cup, int[] total, int[] win, int[] Loss, int[] draw, int Round, int[] totalOG, int[] winOG, int[] LossOG, int[] drawOG, string[] arrForm11OG, string cupname)
        {
            InitializeComponent();
            // Draws and Loss values swap when opened a 2nd time, but swap back on the 3rd, then cycle repeats
            label101.Text = cup;
            label107.Text = Round.ToString();
            label209.Text = cupname;
            if (Round < 20)
            {

            }
            else
            {
                button1.Text = "Winners Page";
            }
            label1.Text = arrForm11[19];
            label2.Text = arrForm11[18];
            label3.Text = arrForm11[17];
            label4.Text = arrForm11[16];
            label5.Text = arrForm11[15];
            label6.Text = arrForm11[14];
            label7.Text = arrForm11[13];
            label8.Text = arrForm11[12];
            label9.Text = arrForm11[11];
            label10.Text = arrForm11[10];
            label11.Text = arrForm11[9];
            label12.Text = arrForm11[8];
            label13.Text = arrForm11[7];
            label14.Text = arrForm11[6];
            label15.Text = arrForm11[5];
            label16.Text = arrForm11[4];
            label17.Text = arrForm11[3];
            label18.Text = arrForm11[2];
            label19.Text = arrForm11[1];
            label20.Text = arrForm11[0];
            label40.Text = win[19].ToString();
            label39.Text = win[18].ToString();
            label38.Text = win[17].ToString();
            label37.Text = win[16].ToString();
            label36.Text = win[15].ToString();
            label35.Text = win[14].ToString();
            label34.Text = win[13].ToString();
            label33.Text = win[12].ToString();
            label32.Text = win[11].ToString();
            label31.Text = win[10].ToString();
            label30.Text = win[9].ToString();
            label29.Text = win[8].ToString();
            label28.Text = win[7].ToString();
            label27.Text = win[6].ToString();
            label26.Text = win[5].ToString();
            label25.Text = win[4].ToString();
            label24.Text = win[3].ToString();
            label23.Text = win[2].ToString();
            label22.Text = win[1].ToString();
            label21.Text = win[0].ToString();
            label60.Text = draw[19].ToString();
            label59.Text = draw[18].ToString();
            label58.Text = draw[17].ToString();
            label57.Text = draw[16].ToString();
            label56.Text = draw[15].ToString();
            label55.Text = draw[14].ToString();
            label54.Text = draw[13].ToString();
            label53.Text = draw[12].ToString();
            label52.Text = draw[11].ToString();
            label51.Text = draw[10].ToString();
            label50.Text = draw[9].ToString();
            label49.Text = draw[8].ToString();
            label48.Text = draw[7].ToString();
            label47.Text = draw[6].ToString();
            label46.Text = draw[5].ToString();
            label45.Text = draw[4].ToString();
            label44.Text = draw[3].ToString();
            label43.Text = draw[2].ToString();
            label42.Text = draw[1].ToString();
            label41.Text = draw[0].ToString();
            label80.Text = Loss[19].ToString();
            label79.Text = Loss[18].ToString();
            label78.Text = Loss[17].ToString();
            label77.Text = Loss[16].ToString();
            label76.Text = Loss[15].ToString();
            label75.Text = Loss[14].ToString();
            label74.Text = Loss[13].ToString();
            label73.Text = Loss[12].ToString();
            label72.Text = Loss[11].ToString();
            label71.Text = Loss[10].ToString();
            label70.Text = Loss[9].ToString();
            label69.Text = Loss[8].ToString();
            label68.Text = Loss[7].ToString();
            label67.Text = Loss[6].ToString();
            label66.Text = Loss[5].ToString();
            label65.Text = Loss[4].ToString();
            label64.Text = Loss[3].ToString();
            label63.Text = Loss[2].ToString();
            label62.Text = Loss[1].ToString();
            label61.Text = Loss[0].ToString();
            label100.Text = total[19].ToString();
            label99.Text = total[18].ToString();
            label98.Text = total[17].ToString();
            label97.Text = total[16].ToString();
            label96.Text = total[15].ToString();
            label95.Text = total[14].ToString();
            label94.Text = total[13].ToString();
            label93.Text = total[12].ToString();
            label92.Text = total[11].ToString();
            label91.Text = total[10].ToString();
            label90.Text = total[9].ToString();
            label89.Text = total[8].ToString();
            label88.Text = total[7].ToString();
            label87.Text = total[6].ToString();
            label86.Text = total[5].ToString();
            label85.Text = total[4].ToString();
            label84.Text = total[3].ToString();
            label83.Text = total[2].ToString();
            label82.Text = total[1].ToString();
            label81.Text = total[0].ToString();
            label109.Text = arrForm11OG[0];
            label110.Text = arrForm11OG[1];
            label111.Text = arrForm11OG[2];
            label112.Text = arrForm11OG[3];
            label113.Text = arrForm11OG[4];
            label114.Text = arrForm11OG[5];
            label115.Text = arrForm11OG[6];
            label116.Text = arrForm11OG[7];
            label117.Text = arrForm11OG[8];
            label118.Text = arrForm11OG[9];
            label119.Text = arrForm11OG[10];
            label120.Text = arrForm11OG[11];
            label121.Text = arrForm11OG[12];
            label122.Text = arrForm11OG[13];
            label123.Text = arrForm11OG[14];
            label124.Text = arrForm11OG[15];
            label125.Text = arrForm11OG[16];
            label126.Text = arrForm11OG[17];
            label127.Text = arrForm11OG[18];
            label128.Text = arrForm11OG[19];
            label148.Text = winOG[0].ToString();
            label147.Text = winOG[1].ToString();
            label146.Text = winOG[2].ToString();
            label145.Text = winOG[3].ToString();
            label144.Text = winOG[4].ToString();
            label143.Text = winOG[5].ToString();
            label142.Text = winOG[6].ToString();
            label141.Text = winOG[7].ToString();
            label140.Text = winOG[8].ToString();
            label139.Text = winOG[9].ToString();
            label138.Text = winOG[10].ToString();
            label137.Text = winOG[11].ToString();
            label136.Text = winOG[12].ToString();
            label135.Text = winOG[13].ToString();
            label134.Text = winOG[14].ToString();
            label133.Text = winOG[15].ToString();
            label132.Text = winOG[16].ToString();
            label131.Text = winOG[17].ToString();
            label130.Text = winOG[18].ToString();
            label129.Text = winOG[19].ToString();
            label168.Text = drawOG[0].ToString();
            label167.Text = drawOG[1].ToString();
            label166.Text = drawOG[2].ToString();
            label165.Text = drawOG[3].ToString();
            label164.Text = drawOG[4].ToString();
            label163.Text = drawOG[5].ToString();
            label162.Text = drawOG[6].ToString();
            label161.Text = drawOG[7].ToString();
            label160.Text = drawOG[8].ToString();
            label159.Text = drawOG[9].ToString();
            label158.Text = drawOG[10].ToString();
            label157.Text = drawOG[11].ToString();
            label156.Text = drawOG[12].ToString();
            label155.Text = drawOG[13].ToString();
            label154.Text = drawOG[14].ToString();
            label153.Text = drawOG[15].ToString();
            label152.Text = drawOG[16].ToString();
            label151.Text = drawOG[17].ToString();
            label150.Text = drawOG[18].ToString();
            label149.Text = drawOG[19].ToString();
            label188.Text = LossOG[0].ToString();
            label187.Text = LossOG[1].ToString();
            label186.Text = LossOG[2].ToString();
            label185.Text = LossOG[3].ToString();
            label184.Text = LossOG[4].ToString();
            label183.Text = LossOG[5].ToString();
            label182.Text = LossOG[6].ToString();
            label181.Text = LossOG[7].ToString();
            label180.Text = LossOG[8].ToString();
            label179.Text = LossOG[9].ToString();
            label178.Text = LossOG[10].ToString();
            label177.Text = LossOG[11].ToString();
            label176.Text = LossOG[12].ToString();
            label175.Text = LossOG[13].ToString();
            label174.Text = LossOG[14].ToString();
            label173.Text = LossOG[15].ToString();
            label172.Text = LossOG[16].ToString();
            label171.Text = LossOG[17].ToString();
            label170.Text = LossOG[18].ToString();
            label169.Text = LossOG[19].ToString();
            label208.Text = totalOG[0].ToString();
            label207.Text = totalOG[1].ToString();
            label206.Text = totalOG[2].ToString();
            label205.Text = totalOG[3].ToString();
            label204.Text = totalOG[4].ToString();
            label203.Text = totalOG[5].ToString();
            label202.Text = totalOG[6].ToString();
            label201.Text = totalOG[7].ToString();
            label200.Text = totalOG[8].ToString();
            label199.Text = totalOG[9].ToString();
            label198.Text = totalOG[10].ToString();
            label197.Text = totalOG[11].ToString();
            label196.Text = totalOG[12].ToString();
            label195.Text = totalOG[13].ToString();
            label194.Text = totalOG[14].ToString();
            label193.Text = totalOG[15].ToString();
            label192.Text = totalOG[16].ToString();
            label191.Text = totalOG[17].ToString();
            label190.Text = totalOG[18].ToString();
            label189.Text = totalOG[19].ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string[] names = new string[20];
            names[0] = label109.Text;
            names[1] = label110.Text;
            names[2] = label111.Text;
            names[3] = label112.Text;
            names[4] = label113.Text;
            names[5] = label114.Text;
            names[6] = label115.Text;
            names[7] = label116.Text;
            names[8] = label117.Text;
            names[9] = label118.Text;
            names[10] = label119.Text;
            names[11] = label120.Text;
            names[12] = label121.Text;
            names[13] = label122.Text;
            names[14] = label123.Text;
            names[15] = label124.Text;
            names[16] = label125.Text;
            names[17] = label126.Text;
            names[18] = label127.Text;
            names[19] = label128.Text;
            int[] Wins = new int[20];
            Wins[0] = int.Parse(label148.Text);
            Wins[1] = int.Parse(label147.Text);
            Wins[2] = int.Parse(label146.Text);
            Wins[3] = int.Parse(label145.Text);
            Wins[4] = int.Parse(label144.Text);
            Wins[5] = int.Parse(label143.Text);
            Wins[6] = int.Parse(label142.Text);
            Wins[7] = int.Parse(label141.Text);
            Wins[8] = int.Parse(label140.Text);
            Wins[9] = int.Parse(label139.Text);
            Wins[10] = int.Parse(label138.Text);
            Wins[11] = int.Parse(label137.Text);
            Wins[12] = int.Parse(label136.Text);
            Wins[13] = int.Parse(label135.Text);
            Wins[14] = int.Parse(label134.Text);
            Wins[15] = int.Parse(label133.Text);
            Wins[16] = int.Parse(label132.Text);
            Wins[17] = int.Parse(label131.Text);
            Wins[18] = int.Parse(label130.Text);
            Wins[19] = int.Parse(label129.Text);
            int[] Draw = new int[20];
            Draw[0] = int.Parse(label168.Text);
            Draw[1] = int.Parse(label167.Text);
            Draw[2] = int.Parse(label166.Text);
            Draw[3] = int.Parse(label165.Text);
            Draw[4] = int.Parse(label164.Text);
            Draw[5] = int.Parse(label163.Text);
            Draw[6] = int.Parse(label162.Text);
            Draw[7] = int.Parse(label161.Text);
            Draw[8] = int.Parse(label160.Text);
            Draw[9] = int.Parse(label159.Text);
            Draw[10] = int.Parse(label158.Text);
            Draw[11] = int.Parse(label157.Text);
            Draw[12] = int.Parse(label156.Text);
            Draw[13] = int.Parse(label155.Text);
            Draw[14] = int.Parse(label154.Text);
            Draw[15] = int.Parse(label153.Text);
            Draw[16] = int.Parse(label152.Text);
            Draw[17] = int.Parse(label151.Text);
            Draw[18] = int.Parse(label150.Text);
            Draw[19] = int.Parse(label149.Text);
            int[] loss = new int[20];
            loss[0] = int.Parse(label188.Text);
            loss[1] = int.Parse(label187.Text);
            loss[2] = int.Parse(label186.Text);
            loss[3] = int.Parse(label185.Text);
            loss[4] = int.Parse(label184.Text);
            loss[5] = int.Parse(label183.Text);
            loss[6] = int.Parse(label182.Text);
            loss[7] = int.Parse(label181.Text);
            loss[8] = int.Parse(label180.Text);
            loss[9] = int.Parse(label179.Text);
            loss[10] = int.Parse(label178.Text);
            loss[11] = int.Parse(label177.Text);
            loss[12] = int.Parse(label176.Text);
            loss[13] = int.Parse(label175.Text);
            loss[14] = int.Parse(label174.Text);
            loss[15] = int.Parse(label173.Text);
            loss[16] = int.Parse(label172.Text);
            loss[17] = int.Parse(label171.Text);
            loss[18] = int.Parse(label170.Text);
            loss[19] = int.Parse(label169.Text);
            int[] total = new int[20];
            total[0] = int.Parse(label208.Text);
            total[1] = int.Parse(label207.Text);
            total[2] = int.Parse(label206.Text);
            total[3] = int.Parse(label205.Text);
            total[4] = int.Parse(label204.Text);
            total[5] = int.Parse(label203.Text);
            total[6] = int.Parse(label202.Text);
            total[7] = int.Parse(label201.Text);
            total[8] = int.Parse(label200.Text);
            total[9] = int.Parse(label199.Text);
            total[10] = int.Parse(label198.Text);
            total[11] = int.Parse(label197.Text);
            total[12] = int.Parse(label196.Text);
            total[13] = int.Parse(label195.Text);
            total[14] = int.Parse(label194.Text);
            total[15] = int.Parse(label193.Text);
            total[16] = int.Parse(label192.Text);
            total[17] = int.Parse(label191.Text);
            total[18] = int.Parse(label190.Text);
            total[19] = int.Parse(label189.Text);
            string Cup = label101.Text;
            int round = int.Parse(label107.Text);
            string Cupname = label209.Text;
            if (round < 20)
            {
                LeagueShow leagueShow = new LeagueShow(names, Cup, total, Wins, loss, Draw, round, Cupname);
                leagueShow.Show();
            }
            else
            {
                string Winner = label1.Text;
                string Runnerup = label2.Text;
                string connectionString = "server=ND-COMPSCI;user id=S2201834_S_Mehreteab;password=NeaNdcoll-34;database=s_mehreteab_db";

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "SELECT TournamentID FROM tournament WHERE TournamentName = @Cupname";
                    MySqlCommand command3 = new MySqlCommand(query, connection);
                    command3.Parameters.AddWithValue("@Cupname", Cupname);
                    MySqlDataReader reader3 = command3.ExecuteReader();

                    if (reader3.Read())
                    {
                        int ID = reader3.GetInt32(0);
                        reader3.Close();

                        for (int i = 0; i < 20; i++)
                        {
                            string query2 = "UPDATE `competitor` SET `Total` = @Total, `Win` = @Wins, `Draw` = @Draw, `Loss` = @Loss " +
                                            "WHERE TournamentID = @TournamentID AND CompetitorName = @CompetitorName";
                            MySqlCommand command2 = new MySqlCommand(query2, connection);
                            command2.Parameters.AddWithValue("@Total", total[i]);
                            command2.Parameters.AddWithValue("@Wins", Wins[i]);
                            command2.Parameters.AddWithValue("@Draw", Draw[i]);
                            command2.Parameters.AddWithValue("@Loss", loss[i]);
                            command2.Parameters.AddWithValue("@TournamentID", ID);
                            command2.Parameters.AddWithValue("@CompetitorName", names[i]);
                            int execute = command2.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        Console.WriteLine("Tournament not found.");
                    }

                    connection.Close();
                }
                if (Cup == "Division 1")
                {
                    LeagueWinner leagueWinner = new LeagueWinner(Winner, Runnerup, Cupname);
                    leagueWinner.Show();
                }
                else
                {
                    LeagueWinner2 leagueWinner2 = new LeagueWinner2(Winner, Runnerup, Cupname);
                    leagueWinner2.Show();
                }
                
            }
            this.Hide();
        }

        private void label107_Click(object sender, EventArgs e)
        {

        }

        private void label169_Click(object sender, EventArgs e)
        {

        }
    }
}
