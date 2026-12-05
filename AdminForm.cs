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
    public partial class AdminForm : Form
    {
        private string connString = Db.ConnectionString;

        public AdminForm()
        {
            InitializeComponent();
            Theme.Apply(this);//constructor
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            
            UpdateDashboardData();
            this.Activated += (o, ev) => UpdateDashboardData();//refresh after child forms change data
        }

        private void UpdateDashboardData()//method
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                try
                {
                    conn.Open();

                    lblTotalItems.Text = new MySqlCommand("SELECT IFNULL(SUM(quantity), 0) FROM inventory", conn).ExecuteScalar().ToString();

                    lblTotalSales.Text = "Rs. " + Convert.ToDecimal(new MySqlCommand("SELECT IFNULL(SUM(total_price), 0) FROM sales WHERE DATE(sale_date) = CURDATE()", conn).ExecuteScalar()).ToString("N2");

                    lblLowStock.Text = new MySqlCommand("SELECT COUNT(*) FROM inventory WHERE quantity <= 5", conn).ExecuteScalar().ToString();

                    lblActiveUsers.Text = new MySqlCommand("SELECT COUNT(*) FROM users", conn).ExecuteScalar().ToString();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading dashboard data: " + ex.Message);
                }
            }
        }

       
       
        private void btnManageUsers_Click(object sender, EventArgs e)//abstraction
        {
            new ManageUsersForm().Show();
        }

        
        private void btnManageInventory_Click(object sender, EventArgs e)
        {
            ManageInventoryForm invForm = new ManageInventoryForm();
            invForm.Show();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            new Form1().Show();

            this.Close();
        }
    }
}