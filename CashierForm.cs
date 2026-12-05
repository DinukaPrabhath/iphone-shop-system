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
        private string connString = Db.ConnectionString;
        DataTable cartTable = new DataTable();//memoery table to store cart data

        public CashierForm()
        {
            InitializeComponent();
            Theme.Apply(this);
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
                cartTable.Columns.Add("ID", typeof(int));
                cartTable.Columns.Add("Model");
                cartTable.Columns.Add("Price", typeof(double));
                cartTable.Columns.Add("Qty", typeof(int));
                cartTable.Columns.Add("Colour");
                cartTable.Columns.Add("SubTotal", typeof(double));
            }
            dgvCart.DataSource = cartTable;//display
            if (dgvCart.Columns.Contains("ID"))
                dgvCart.Columns["ID"].Visible = false;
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
            if (string.IsNullOrWhiteSpace(txtCustName.Text) || string.IsNullOrWhiteSpace(txtCustMobile.Text))//cheack value fill or not
            {
                MessageBox.Show("Please enter Customer Name and Mobile Number!");
                return;
            }

            if (dgvStock.SelectedRows.Count == 0)//row is seleced or not
            {
                MessageBox.Show("Please select a phone from the stock table first!");
                return;
            }

            DataGridViewRow sel = dgvStock.SelectedRows[0];
            int id = Convert.ToInt32(sel.Cells["ID"].Value);
            string model = sel.Cells["Model"].Value.ToString();//get details
            string colour = sel.Cells["Colour"].Value == DBNull.Value ? "" : sel.Cells["Colour"].Value.ToString();
            double price = Convert.ToDouble(sel.Cells["Price"].Value);
            int availableQty = Convert.ToInt32(sel.Cells["Qty"].Value);

            // same phone already in the cart -> increase its quantity
            foreach (DataRow existing in cartTable.Rows)
            {
                if (Convert.ToInt32(existing["ID"]) == id)
                {
                    int newQty = Convert.ToInt32(existing["Qty"]) + 1;
                    if (newQty > availableQty)
                    {
                        MessageBox.Show("Only " + availableQty + " in stock!");
                        return;
                    }
                    existing["Qty"] = newQty;
                    existing["SubTotal"] = price * newQty;
                    CalculateTotal();
                    return;
                }
            }

            if (availableQty <= 0)
            {
                MessageBox.Show("Out of stock!");
                return;
            }

            DataRow row = cartTable.NewRow();//create new row
            row["ID"] = id;
            row["Model"] = model;
            row["Price"] = price;
            row["Qty"] = 1;
            row["Colour"] = colour;
            row["SubTotal"] = price;
            cartTable.Rows.Add(row);//add
            CalculateTotal();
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

            double total = 0;
            foreach (DataRow r in cartTable.Rows)
                total += Convert.ToDouble(r["SubTotal"]);

            using (MySqlConnection conn = new MySqlConnection(connString))//open db con
            {
                MySqlTransaction tx = null;
                try
                {
                    conn.Open();
                    tx = conn.BeginTransaction();//all or nothing

                    //loop carttable
                    foreach (DataRow row in cartTable.Rows)
                    {
                        int id = Convert.ToInt32(row["ID"]);
                        string modelName = row["Model"].ToString();
                        int soldQty = Convert.ToInt32(row["Qty"]);//get m,q

                        // only succeeds if enough stock is still there
                        MySqlCommand cmd = new MySqlCommand("UPDATE inventory SET quantity = quantity - @qty WHERE id = @id AND quantity >= @qty", conn, tx);
                        cmd.Parameters.AddWithValue("@qty", soldQty);
                        cmd.Parameters.AddWithValue("@id", id);
                        if (cmd.ExecuteNonQuery() == 0)
                            throw new InvalidOperationException("Not enough stock for " + modelName + ".");

                        MySqlCommand salesCmd = new MySqlCommand("INSERT INTO sales (customer_name, customer_mobile, model_name, qty, total_price) VALUES (@cust, @mobile, @model, @qty, @total)", conn, tx);
                        salesCmd.Parameters.AddWithValue("@cust", txtCustName.Text.Trim());
                        salesCmd.Parameters.AddWithValue("@mobile", txtCustMobile.Text.Trim());
                        salesCmd.Parameters.AddWithValue("@model", modelName);
                        salesCmd.Parameters.AddWithValue("@qty", soldQty);
                        salesCmd.Parameters.AddWithValue("@total", row["SubTotal"]);
                        salesCmd.ExecuteNonQuery();
                    }

                    tx.Commit();
                }
                catch (Exception ex)
                {
                    try { tx?.Rollback(); } catch { }
                    MessageBox.Show("Error processing transaction: " + ex.Message);
                    LoadStockData(txtSearch.Text);
                    return;
                }
            }

            //bill call
            GenerateBillFile(txtCustName.Text.Trim(), txtCustMobile.Text.Trim(), total);

            MessageBox.Show("Transaction Successful! Inventory Updated.");

            cartTable.Rows.Clear();
            lblTotalAmount.Text = "Total: Rs. 0.00";
            txtCustName.Clear();
            txtCustMobile.Clear();
            LoadStockData(txtSearch.Text); // Grid  refresh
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
                    sw.WriteLine(string.Format("{0,-18} {1,-10} {2,-5} {3,10}", "Model", "Colour", "Qty", "Total"));//line up headers
                    foreach (DataRow row in cartTable.Rows)
                    {
                        sw.WriteLine(string.Format("{0,-18} {1,-10} {2,-5} {3,10:N2}",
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