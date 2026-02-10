using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.IO;

namespace IPhoneShopSystem
{
    public partial class StockControlForm : Form
    {
        private string connString = "server=localhost;database=iphone_shop_db;uid=root;pwd=;";

        public StockControlForm()
        {
            InitializeComponent();
            LoadStockData();
            SetupGridHighlight(); 
        }

        private void SetupGridHighlight()
        {
            dgvStock.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStock.DefaultCellStyle.SelectionBackColor = Color.CornflowerBlue;
            dgvStock.DefaultCellStyle.SelectionForeColor = Color.White;
        }

        public void LoadStockData(string searchKeyword = "")
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT id as 'ID', model_name as 'Model',colour as 'Colour', quantity as 'Qty', price as 'Price' FROM inventory";
                    if (!string.IsNullOrEmpty(searchKeyword))
                    {
                        query += " WHERE id LIKE  OR model_name LIKE @search";//to prevent sql injection
                    }

                    MySqlDataAdapter da = new MySqlDataAdapter(query, conn);//Transfers data from database to DataTable.
                    da.SelectCommand.Parameters.AddWithValue("@search", "%" + searchKeyword + "%");

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvStock.DataSource = dt;//abs
                    dgvStock.AutoGenerateColumns = true;
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            }
        }
        //fill text box when click cell
        private void dgvStock_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvStock.Rows[e.RowIndex];
                txtID.Text = row.Cells["ID"].Value.ToString();//clicked row data into textboxe
                txtModel.Text = row.Cells["Model"].Value.ToString();
                txtQty.Text = row.Cells["Qty"].Value.ToString();
                txtPrice.Text = row.Cells["Price"].Value.ToString();
                txtColour.Text = row.Cells["Colour"].Value?.ToString();

            }
        }

      
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text))
            {
                MessageBox.Show("Please select an item from the table first!");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    string query = "UPDATE inventory SET model_name=@model, quantity=@qty, price=@price WHERE id=@id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@model", txtModel.Text);
                    cmd.Parameters.AddWithValue("@qty", txtQty.Text);
                    cmd.Parameters.AddWithValue("@price", txtPrice.Text);
                    cmd.Parameters.AddWithValue("@id", txtID.Text);

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show("Stock updated successfully! ✅");
                        LoadStockData(); //refresh table
                        ClearFields();
                    }
                }
                catch (Exception ex) { MessageBox.Show("Update Error: " + ex.Message); }
            }
        }

        private void ClearFields()
        {
            txtID.Clear();
            txtModel.Clear();
            txtQty.Clear();
            txtPrice.Clear();
        }

       
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvStock.SelectedRows.Count > 0)
            {
                string id = dgvStock.SelectedRows[0].Cells["ID"].Value.ToString();
                if (MessageBox.Show("Delete this item?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    DeleteData(id);
                }
            }
        }

        private void DeleteData(string id)
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand("DELETE FROM inventory WHERE id = @id", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                    LoadStockData();
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            }
        }

       

        private void txtSearch_TextChanged(object sender, EventArgs e) => LoadStockData(txtSearch.Text);//real-time search

        private void btnBack_Click(object sender, EventArgs e) => this.Close();


  
    }
}