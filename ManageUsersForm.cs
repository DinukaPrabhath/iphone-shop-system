using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace IPhoneShopSystem
{
    public partial class ManageUsersForm : Form //inheritance
    {

        string connString = Db.ConnectionString;

        public ManageUsersForm()
        {
            InitializeComponent();
            Theme.Apply(this);
        }

        private void ManageUsersForm_Load(object sender, EventArgs e)
        {
            SetupGridView(); 
            LoadUserData();  
        }

        private void SetupGridView()
        {
            dgvUsers.EnableHeadersVisualStyles = false;
            dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = Color.RoyalBlue;
            dgvUsers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvUsers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        }

        public void LoadUserData()
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                try
                {
                    conn.Open();
                  
                    string query = "SELECT id as 'User ID', username as 'Username', role as 'User Role' FROM users";
                    MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvUsers.DataSource = dt; //Abstraction
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        // Save User //polymorphism
        private void btnSaveUser_Click(object sender, EventArgs e)//can be button,text box 
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrEmpty(txtPassword.Text) || cmbRole.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill all fields!");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    Db.EnsurePasswordColumn(conn);

                    MySqlCommand check = new MySqlCommand("SELECT COUNT(*) FROM users WHERE username = @user", conn);
                    check.Parameters.AddWithValue("@user", txtUsername.Text.Trim());
                    if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                    {
                        MessageBox.Show("That username already exists!");
                        return;
                    }

                    string query = "INSERT INTO users (username, password, role) VALUES (@user, @pass, @role)";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@user", txtUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@pass", Db.HashPassword(txtPassword.Text));
                    cmd.Parameters.AddWithValue("@role", cmbRole.SelectedItem.ToString());
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("User Saved Successfully! ✅");
                    ClearFields();
                    LoadUserData(); //  Refresh
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        //  Delete User 
        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count > 0)
            {
                string userId = dgvUsers.SelectedRows[0].Cells["User ID"].Value.ToString();

                if (MessageBox.Show("Delete this user?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    using (MySqlConnection conn = new MySqlConnection(connString))
                    {
                        try
                        {
                            conn.Open();

                            // never delete the last admin account
                            MySqlCommand guard = new MySqlCommand(
                                "SELECT COUNT(*) FROM users WHERE LOWER(role)='admin' AND id <> @id", conn);
                            guard.Parameters.AddWithValue("@id", userId);
                            string selectedRole = dgvUsers.SelectedRows[0].Cells["User Role"].Value.ToString().Trim().ToLower();
                            if (selectedRole == "admin" && Convert.ToInt32(guard.ExecuteScalar()) == 0)
                            {
                                MessageBox.Show("You cannot delete the last admin account!");
                                return;
                            }

                            MySqlCommand cmd = new MySqlCommand("DELETE FROM users WHERE id = @id", conn);
                            cmd.Parameters.AddWithValue("@id", userId);
                            cmd.ExecuteNonQuery();

                            MessageBox.Show("User Deleted!");
                            LoadUserData(); //refresh table
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error: " + ex.Message);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a user from the table!");
            }
        }

        private void ClearFields()//encapsulation
        {
            txtUsername.Clear();
            txtPassword.Clear();
            cmbRole.SelectedIndex = -1;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();//the Admin dashboard is still open behind this form
        }

       
    }
}