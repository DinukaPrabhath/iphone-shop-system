using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IPhoneShopSystem
{
    public partial class ManagerForm : Form//inher
    {
        private string connectionString = Db.ConnectionString;//enc
        public ManagerForm()
        {
            InitializeComponent();
            Theme.Apply(this);
            LoadQuickStats();
        }

        private void ManagerForm_Load(object sender, EventArgs e)
        {
            LoadDoughnutChart();
            LoadLineChart();
        }

        private void guna2GradientButton4_Click(object sender, EventArgs e)
        {
            new StockControlForm().Show();
        }
        private void LoadDoughnutChart()
        {
            // Chart Clear 
            chartDoughnut.Series[0].Points.Clear();

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    string query = "SELECT model_name, SUM(quantity) FROM inventory GROUP BY model_name";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    conn.Open();
                    using (MySqlDataReader dr = cmd.ExecuteReader())//create datareader
                    {
                        while (dr.Read())
                        {
                            chartDoughnut.Series[0].Points.AddXY(dr[0].ToString(), dr[1]);//input model,quntity
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Error loading chart: " + ex.Message); }

          
            chartDoughnut.Series[0].IsValueShownAsLabel = true;//show
        }

        private void LoadLineChart()
        {
            chartLine.Series[0].Points.Clear();

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    string query = "SELECT model_name, quantity FROM inventory ORDER BY id ASC";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    conn.Open();
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            chartLine.Series[0].Points.AddXY(dr[0].ToString(), dr[1]);
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Error loading chart: " + ex.Message); }
        }

        private void LoadQuickStats()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                
                    string qSales = "SELECT IFNULL(SUM(total_price), 0) FROM sales";
                    MySqlCommand cmdSales = new MySqlCommand(qSales, conn);
                    lblTotalSales.Text = "Rs. " + Convert.ToDecimal(cmdSales.ExecuteScalar()).ToString("N2");//set point 2,poly


                    string qItems = "SELECT IFNULL(SUM(quantity), 0) FROM inventory";
                    MySqlCommand cmdItems = new MySqlCommand(qItems, conn);
                    lblTotalItems.Text = cmdItems.ExecuteScalar().ToString();


                    string qLow = "SELECT COUNT(*) FROM inventory WHERE quantity <= 5";
                    MySqlCommand cmdLow = new MySqlCommand(qLow, conn);
                    lblLowStock.Text = cmdLow.ExecuteScalar().ToString();


                    string qUsers = "SELECT COUNT(*) FROM users";
                    MySqlCommand cmdUsers = new MySqlCommand(qUsers, conn);
                    lblActiveUsers.Text = cmdUsers.ExecuteScalar().ToString();

                    if (int.TryParse(lblLowStock.Text, out int low) && low > 0)
                    {
                        lblLowStock.BackColor = Color.DarkRed; 
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error Loading Stats: " + ex.Message);
                }
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Form1 login = new Form1();
            login.Show();
            this.Close();
        }

        private void btnAnalytics_Click(object sender, EventArgs e)
        {
            AnalyticsForm analytics = new AnalyticsForm();
            analytics.Show();
        }

        private void lblLowStock_Click(object sender, EventArgs e)
        {

        }
    }
}
