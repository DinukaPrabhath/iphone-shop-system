using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace IPhoneShopSystem
{
    public partial class ManageInventoryForm : Form
    {
        string imageLocation = "";// store image path
        string connString = "server=localhost;database=iphone_shop_db;uid=root;pwd=;";//info to need connect with db

        public ManageInventoryForm()
        {
            InitializeComponent();
        }

        private void ManageInventoryForm_Load(object sender, EventArgs e)
        {

            {
                LoadInventoryData();//load data to grid


                dgvInventory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                dgvInventory.MultiSelect = false;

                dgvInventory.DefaultCellStyle.SelectionBackColor = Color.DodgerBlue;
                dgvInventory.DefaultCellStyle.SelectionForeColor = Color.White;

                dgvInventory.ColumnHeadersVisible = true;
            }
        }

        
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();//Opens file browser
            dialog.Filter = "Image Files(*.jpg; *.png; *.gif)|*.jpg; *.png; *.gif";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                imageLocation = dialog.FileName; // save path
                pbImage.ImageLocation = imageLocation; // show browse image
            }
        }




        private void btnSave_Click(object sender, EventArgs e)
        {
            byte[] imageArray = null;//Creates byte array
            if (!string.IsNullOrEmpty(imageLocation))
            {
                imageArray = File.ReadAllBytes(imageLocation); //image convert to byte array
            }
            //automatically closes the connection after use
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                try
                {
                    conn.Open();
              
                    string query = "INSERT INTO inventory (model_name, imei, colour, storage, price, quantity, phone_image) " +
                                   "VALUES (@model, @imei, @colour, @storage, @price, @qty, @img)";

                    MySqlCommand cmd = new MySqlCommand(query, conn);//avoid injection and pass data
                    cmd.Parameters.AddWithValue("@model", txtModel.Text);
                    cmd.Parameters.AddWithValue("@imei", txtIMEI.Text);
                    cmd.Parameters.AddWithValue("@colour", cmbColour.Text);
                    cmd.Parameters.AddWithValue("@storage", cmbStorage.Text);
                    cmd.Parameters.AddWithValue("@price", txtPrice.Text);
                    cmd.Parameters.AddWithValue("@qty", txtQty.Text);
                    cmd.Parameters.AddWithValue("@img", imageArray);

                    cmd.ExecuteNonQuery();//run
                    MessageBox.Show("iPhone Added to Stock! ");
                    LoadInventoryData(); // Table refresh 
                    ClearForm();
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            }
        }




        private void LoadInventoryData()
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    
                    string query = "SELECT id, model_name, imei, colour, storage, price, quantity FROM inventory";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);//fill data to table

                    dgvInventory.AutoGenerateColumns = false;
                    dgvInventory.DataSource = dt;//dispaly data
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            }
        }




        private void dgvInventory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    DataGridViewRow row = dgvInventory.Rows[e.RowIndex];//get click row

                    string id = row.Cells[0].Value?.ToString() ?? "";//t data fill form fields
                    txtModel.Text = row.Cells[1].Value?.ToString() ?? "";
                    txtIMEI.Text = row.Cells[2].Value?.ToString() ?? "";
                    cmbColour.Text = row.Cells[3].Value?.ToString() ?? "";
                    cmbStorage.Text = row.Cells[4].Value?.ToString() ?? "";
                    txtPrice.Text = row.Cells[5].Value?.ToString() ?? "";
                    txtQty.Text = row.Cells[6].Value?.ToString() ?? "";

                    if (!string.IsNullOrEmpty(id)) { LoadImageFromDB(id); }//load image in db
                }
                catch (Exception ex) { MessageBox.Show("Selection Error: " + ex.Message); }
            }
        }




        private void btnUpdate_Click(object sender, EventArgs e)
        {
            //cheak if seleced row
            if (dgvInventory.SelectedRows.Count > 0)
            {
                string id = dgvInventory.SelectedRows[0].Cells[0].Value.ToString();

                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    try
                    {
                        conn.Open();
                       
                        string query = "UPDATE inventory SET model_name=@model, imei=@imei, colour=@color, storage=@storage, price=@price, quantity=@qty WHERE id=@id";

                        MySqlCommand cmd = new MySqlCommand(query, conn);

                       //value add to parametes
                        cmd.Parameters.AddWithValue("@model", txtModel.Text);
                        cmd.Parameters.AddWithValue("@imei", txtIMEI.Text);
                        cmd.Parameters.AddWithValue("@color", cmbColour.Text);
                        cmd.Parameters.AddWithValue("@storage", cmbStorage.Text);
                        cmd.Parameters.AddWithValue("@price", txtPrice.Text);
                        cmd.Parameters.AddWithValue("@qty", txtQty.Text);
                        cmd.Parameters.AddWithValue("@id", id);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Stock Updated Successfully! 🔄✅");
                            LoadInventoryData(); 
                        }
                        else
                        {
                            MessageBox.Show("Update failed. Row not found.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Update Error: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a full row from the table to update!");
            }
        }





        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvInventory.SelectedRows.Count > 0)//cheack row is selected in the DataGridView
            {
                string id = dgvInventory.SelectedRows[0].Cells[0].Value.ToString();//get selected id value

                if (MessageBox.Show("Are you sure you want to delete this?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    using (MySqlConnection conn = new MySqlConnection(connString))
                    {
                        try
                        {
                            conn.Open();
                            string query = "DELETE FROM inventory WHERE id = @id";
                            MySqlCommand cmd = new MySqlCommand(query, conn);
                            cmd.Parameters.AddWithValue("@id", id);//Passes ID safely to query
                            cmd.ExecuteNonQuery();

                            MessageBox.Show("Deleted! ");
                            LoadInventoryData();//data refresh
                            ClearForm();
                        }
                        catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
                    }
                }
            }
        }




        private void LoadImageFromDB(string id)
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT phone_image FROM inventory WHERE id = @id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);

                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        byte[] imgBytes = (byte[])result;
                        using (MemoryStream ms = new MemoryStream(imgBytes))//Converts byte array into displayable image
                        {
                            pbPhoneImage.Image = Image.FromStream(ms);//Image display
                        }
                    }
                    else { pbPhoneImage.Image = null; }
                }
                catch { pbPhoneImage.Image = null; }
            }
        }



        private void btnClear_Click(object sender, EventArgs e) { ClearForm(); }

        private void ClearForm()
        {
            txtModel.Clear();
            txtIMEI.Clear();
            txtPrice.Clear();
            txtQty.Clear();
            cmbColour.SelectedIndex = -1;
            cmbStorage.SelectedIndex = -1;
            pbPhoneImage.Image = null;
            pbImage.Image = null;
            imageLocation = "";
        }



        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Hide(); 
            AdminForm admin = new AdminForm();
            admin.Show();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string connString = "server=localhost;database=iphone_shop_db;uid=root;pwd=;";
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT id, model_name, imei, colour, storage, price, quantity FROM inventory WHERE model_name LIKE @search";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");//Searches phones by model.

                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvInventory.DataSource = dt;//Displays search results.
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Search Error: " + ex.Message);
                }
            }
        }



        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {
            {
                if (dgvInventory.SelectedRows.Count > 0)
                {
                    string id = dgvInventory.SelectedRows[0].Cells[0].Value.ToString();

                    if (MessageBox.Show("Are you sure you want to delete this?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        using (MySqlConnection conn = new MySqlConnection(connString))
                        {
                            try
                            {
                                conn.Open();
                                string query = "DELETE FROM inventory WHERE id = @id";
                                MySqlCommand cmd = new MySqlCommand(query, conn);
                                cmd.Parameters.AddWithValue("@id", id);
                                cmd.ExecuteNonQuery();

                                MessageBox.Show("Deleted! 🗑️");
                                LoadInventoryData();
                                ClearForm();
                            }
                            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
                        }
                    }
                }
            }
        }

    }
}
