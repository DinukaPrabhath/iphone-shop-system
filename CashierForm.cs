using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace IPhoneShopSystem
{
    public partial class CashierForm : Form
    {
        private string connString = "server=localhost;database=iphone_shop_db;uid=root;pwd=;";
        DataTable cartTable = new DataTable();//memoery table to store cart data

        public CashierForm()
        {
            InitializeComponent();
            SetupCart();
            LoadStockData();

        //grid settings
            dgvStock.ReadOnly = true;
            dgvCart.ReadOnly = true;
            dgvStock.AllowUserToAddRows = false;
            dgvStock.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Event Handlers
            this.txtSearch.TextChanged += new EventHandler(this.txtSearch_TextChanged);//automatically filter  when user types in search box.
            this.dgvStock.CellClick += new DataGridViewCellEventHandler(this.dgvStock_CellClick);//click roe show image
        }

        private void SetupCart()
        {
            if (cartTable.Columns.Count == 0)
            {
                cartTable.Columns.Add("Model");
                cartTable.Columns.Add("Price", typeof(double));
                cartTable.Columns.Add("Qty", typeof(int));
                cartTable.Columns.Add("Colour");
                cartTable.Columns.Add("SubTotal", typeof(double));
            }
            dgvCart.DataSource = cartTable;//display
        }

        public void LoadStockData(string searchKeyword = "")
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT id as 'ID', model_name as 'Model', colour as 'Colour', quantity as 'Qty', price as 'Price', phone_image FROM inventory";
                    if (!string.IsNullOrEmpty(searchKeyword))//cheack epmty or not

                    {
                        query += " WHERE id LIKE @search OR model_name LIKE @search";
                    }

                    MySqlDataAdapter da = new MySqlDataAdapter(query, conn);//create adaptor to fetch data
                    da.SelectCommand.Parameters.AddWithValue("@search", "%" + searchKeyword + "%");

                    DataTable dt = new DataTable();//create tem table
                    da.Fill(dt);
                    dgvStock.DataSource = dt;

                    if (dgvStock.Columns.Contains("phone_image"))
                        dgvStock.Columns["phone_image"].Visible = false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading inventory: " + ex.Message);
                }
            }
        }
        //image load to pic box
        private void dgvStock_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    var imageData = dgvStock.Rows[e.RowIndex].Cells["phone_image"].Value;

                    if (imageData != DBNull.Value && imageData != null)//cheack emply or not 
                    {
                        byte[] imgBytes = (byte[])imageData;
                        using (MemoryStream ms = new MemoryStream(imgBytes))//create easy to read
                        {
                            pbProductImage.Image = Image.FromStream(ms);
                            pbProductImage.SizeMode = PictureBoxSizeMode.Zoom;
                        }
                    }
                    else
                    {
                        pbProductImage.Image = null;
                    }
                }
                catch
                {
                    pbProductImage.Image = null;
                }
            }
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCustName.Text) || string.IsNullOrEmpty(txtCustMobile.Text))//cheack value fill or not
            {
                MessageBox.Show("Please enter Customer Name and Mobile Number!");
                return;
            }

            if (dgvStock.SelectedRows.Count > 0)//row is seleced or not
            {
                string model = dgvStock.SelectedRows[0].Cells["Model"].Value.ToString();//get details
                double price = Convert.ToDouble(dgvStock.SelectedRows[0].Cells["Price"].Value);
                int availableQty = Convert.ToInt32(dgvStock.SelectedRows[0].Cells["Qty"].Value);

                if (availableQty > 0)
                {
                    DataRow row = cartTable.NewRow();//create new row
                    row["Model"] = model;
                    row["Price"] = price;
                    row["Qty"] = 1;
                    row["Colour"] = "colour";
                    row["SubTotal"] = price;
                    cartTable.Rows.Add(row);//add
                    CalculateTotal();
                }
                else
                {
                    MessageBox.Show("Out of stock!");
                }
            }
        }

        private void CalculateTotal()
        {
            double total = 0;
            foreach (DataRow row in cartTable.Rows)
            {
                total += Convert.ToDouble(row["SubTotal"]);
            }
            lblTotalAmount.Text = "Total: Rs. " + total.ToString("N2");
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadStockData(txtSearch.Text);//automatically trigger
        }

       

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            // cheack cart
            if (cartTable.Rows.Count == 0)
            {
                MessageBox.Show("Cart is empty!");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connString))//open db con
            {
                try
                {
                    conn.Open();

                    //loop carttable
                    foreach (DataRow row in cartTable.Rows)
                    {
                        string modelName = row["Model"].ToString();
                        int soldQty = Convert.ToInt32(row["Qty"]);//get m,q

                        string updateQuery = "UPDATE inventory SET quantity = quantity - @qty WHERE model_name = @model";
                        MySqlCommand cmd = new MySqlCommand(updateQuery, conn);
                        cmd.Parameters.AddWithValue("@qty", soldQty);
                        cmd.Parameters.AddWithValue("@model", modelName);
                        cmd.ExecuteNonQuery();//update db

                        string salesQuery = "INSERT INTO sales (customer_name, customer_mobile, model_name, qty, total_price) VALUES (@cust, @mobile, @model, @qty, @total)";
                        MySqlCommand salesCmd = new MySqlCommand(salesQuery, conn);
                        salesCmd.Parameters.AddWithValue("@cust", txtCustName.Text);
                        salesCmd.Parameters.AddWithValue("@mobile", txtCustMobile.Text);
                        salesCmd.Parameters.AddWithValue("@model", modelName);
                        salesCmd.Parameters.AddWithValue("@qty", soldQty);
                        salesCmd.Parameters.AddWithValue("@total", row["SubTotal"]);
                        salesCmd.ExecuteNonQuery();
                    }

                  
                    double total = 0;
                    foreach (DataRow r in cartTable.Rows)
                        total += Convert.ToDouble(r["SubTotal"]);

                    //bill call
                    GenerateBillFile(txtCustName.Text, txtCustMobile.Text, total);

                    MessageBox.Show("Transaction Successful! Inventory Updated and Bill Saved.");

                   
                    cartTable.Rows.Clear();
                    lblTotalAmount.Text = "Total: Rs. 0.00";
                    LoadStockData(); // Grid  refresh 
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error processing transaction: " + ex.Message);
                }
            }
        }
        // bill genar
        private void GenerateBillFile(string customerName, string mobile, double totalAmount)
        {
            try
            {
                string docPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);//get doc path
                string folderPath = Path.Combine(docPath, "IPhone_Invoices");//create folder

             //ceack has or not
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string fileName = "Invoice_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt";
                string filePath = Path.Combine(folderPath, fileName);//use date ,time+get file path

                using (StreamWriter sw = new StreamWriter(filePath))//write text
                {
                    sw.WriteLine("========================================");
                    sw.WriteLine("          APPLE IPHONE SHOP             ");
                    sw.WriteLine("========================================");
                    sw.WriteLine("Date: " + DateTime.Now.ToString());
                    sw.WriteLine("Customer: " + customerName);
                    sw.WriteLine("Mobile: " + mobile);
                    sw.WriteLine("----------------------------------------");
                    sw.WriteLine(string.Format("{0,-15} {1,-10} {2,-5} {3,-10}", "Model", "Colour", "Qty", "Total"));//line up headers
                    foreach (DataRow row in cartTable.Rows)
                    {
                        sw.WriteLine(string.Format("{0,-20} {1,-10} {2,-10}",
                            row["Model"], row["Colour"], row["Qty"], row["SubTotal"]));
                    }

                    sw.WriteLine("----------------------------------------");
                    sw.WriteLine("Total Amount: Rs. " + totalAmount.ToString("N2"));
                    sw.WriteLine("========================================");
                    sw.WriteLine("        Thank You! Come Again.          ");
                }

                MessageBox.Show("Bill saved to: " + filePath, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);//show path
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving bill: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnLogout_Click(object sender, EventArgs e)
        {
            Form1 login = new Form1();
            login.Show();
            this.Close(); 
        }

       
    }
}