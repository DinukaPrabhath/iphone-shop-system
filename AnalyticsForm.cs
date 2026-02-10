using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.IO;

namespace IPhoneShopSystem
{
    public partial class AnalyticsForm : Form
    {
        private string connString = "server=localhost;database=iphone_shop_db;uid=root;pwd=;";

        public AnalyticsForm()
        {
            InitializeComponent();//GUI elements initialize
        }

        private void AnalyticsForm_Load(object sender, EventArgs e)
        {
            LoadSalesData();
        }

        private void LoadSalesData()
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT model_name, total_price, customer_name, sale_date FROM sales ORDER BY sale_id DESC";
                    MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvRecentSales.DataSource = dt;

                  
                    decimal total = 0;
                    foreach (DataRow row in dt.Rows)
                    {
                       
                        if (row["total_price"] != DBNull.Value)
                        {
                            total += Convert.ToDecimal(row["total_price"]);
                        }
                    }
                    lable3.Text = "Total Revenue: $" + total.ToString("N2");
                    
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadSalesData();
            MessageBox.Show("Data Refreshed! ");
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       private void btnExport_Click(object sender, EventArgs e)
{
    
    SaveFileDialog saveFile = new SaveFileDialog();
    saveFile.Filter = "CSV file (*.csv)|*.csv"; //open to save
    saveFile.Title = "Save Sales Report";
    saveFile.FileName = "SalesReport.csv";

    if (saveFile.ShowDialog() == DialogResult.OK)//select location,ok
    {
        try
        {
           //create sw to write text
            using (StreamWriter sw = new StreamWriter(saveFile.FileName))
            {
               
                        //write col names
                sw.WriteLine("iPhone Model,Price,Sold By,Date");

          
                foreach (DataGridViewRow row in dgvRecentSales.Rows)
                {
                    if (!row.IsNewRow)//skip blank row
                    {
                        string model = row.Cells["model_name"].Value?.ToString();//get values
                        string price = row.Cells["total_price"].Value?.ToString();
                        string user = row.Cells["customer_name"].Value?.ToString();
                        string date = row.Cells["sale_date"].Value?.ToString();

                                sw.WriteLine($"\"{model}\",\"{price}\",\"{user}\",\"{date}\"");
                            }
                }
            }
            MessageBox.Show("File saved successfully! ✅", "Success");
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error: " + ex.Message); 
        }
    }
}

    }
}