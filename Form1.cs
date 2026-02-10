using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;
using System.Drawing;


namespace IPhoneShopSystem
{
    public partial class Form1 : Form//inherit
    {
        public Form1()
        {
            InitializeComponent();//constuctor
        
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();//removes extra spaces.

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))//empty or not
            {
                MessageBox.Show("Please enter both username and password!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connString = "server=localhost;database=iphone_shop_db;uid=root;pwd=;";

            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                try
                {
                    conn.Open();

                  //cheack from db
                    string query = "SELECT role FROM users WHERE username=@user AND password=@pass";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@user", username);
                    cmd.Parameters.AddWithValue("@pass", password);

                 
                    object result = cmd.ExecuteScalar();//return single value

                    if (result != null)
                    {
                       
                        string role = result.ToString().Trim().ToLower();

                        if (role == "admin")
                        {
                            AdminForm admin = new AdminForm();
                            admin.Show();
                            this.Hide();
                        }
                        else if (role == "manager")
                        {
                            ManagerForm manager = new ManagerForm();
                            manager.Show();
                            this.Hide();
                        }
                        else if (role == "cashier")
                        {
                            CashierForm cashier = new CashierForm();
                            cashier.Show();
                            this.Hide();
                        }
                        else
                        {
                           
                            MessageBox.Show("User role not recognized: " + role, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Invalid username or password!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database Connection Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

     
    }
}
