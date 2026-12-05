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
            InitializeComponent();
            Theme.Apply(this);//constuctor
            this.AcceptButton = btnLogin;//Enter key logs in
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

            string connString = Db.ConnectionString;

            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                try
                {
                    conn.Open();

                  //cheack from db
                    Db.EnsurePasswordColumn(conn);
                    string query = "SELECT id, password, role FROM users WHERE username=@user";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@user", username);

                    string storedPass = null, roleValue = null;
                    long userId = 0;
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            userId = Convert.ToInt64(dr["id"]);
                            storedPass = dr["password"].ToString();
                            roleValue = dr["role"].ToString();
                        }
                    }

                    if (storedPass != null && Db.VerifyPassword(password, storedPass))
                    {
                        // old plain-text password: upgrade it to a hash on first login
                        if (!Db.IsHashed(storedPass))
                        {
                            MySqlCommand up = new MySqlCommand("UPDATE users SET password=@p WHERE id=@id", conn);
                            up.Parameters.AddWithValue("@p", Db.HashPassword(password));
                            up.Parameters.AddWithValue("@id", userId);
                            up.ExecuteNonQuery();
                        }

                        string role = roleValue.Trim().ToLower();

                        if (role == "admin")
                        {
                            AdminForm admin = new AdminForm();
                            admin.FormClosed += (s, a) => this.Close();//closing the dashboard exits the app (or returns here after logout)
                            admin.Show();
                            this.Hide();
                        }
                        else if (role == "manager")
                        {
                            ManagerForm manager = new ManagerForm();
                            manager.FormClosed += (s, a) => this.Close();//closing the dashboard exits the app (or returns here after logout)
                            manager.Show();
                            this.Hide();
                        }
                        else if (role == "cashier")
                        {
                            CashierForm cashier = new CashierForm();
                            cashier.FormClosed += (s, a) => this.Close();//closing the dashboard exits the app (or returns here after logout)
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
