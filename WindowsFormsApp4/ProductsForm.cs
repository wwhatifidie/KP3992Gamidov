using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using Npgsql;

namespace WindowsFormsApp3
{
    public partial class ProductsForm : Form
    {
        private string _connectionString = "Host=80.250.189.52;Port=5432;Database=dbcourse;Username=gamidov_dv;Password=i$j3r%R#c1P";
        private string _userRole;

        public ProductsForm(string role)
        {
            InitializeComponent();
            _userRole = role;
            LoadProducts();

            if (role != "admin")
            {
                btnAdd.Visible = false;
                btnEdit.Visible = false;
                btnDelete.Visible = false;
                groupBox1.Visible = false;
                groupBox2.Visible = false;
            }

            btnRefresh.Click += (s, e) => LoadProducts();
            btnAdd.Click += (s, e) => AddProduct();
            btnEdit.Click += (s, e) => EditProduct();
            btnDelete.Click += (s, e) => DeleteProduct();
            btnHtmlReport.Click += (s, e) => GenerateHtmlReport();
        }

        private void LoadProducts()
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new NpgsqlCommand("SELECT * FROM gamidov_dv.product_supplier ORDER BY id", conn);
                var dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                dgvProducts.DataSource = dt;
                dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            }
        }

        private void AddProduct()
        {
            if (string.IsNullOrEmpty(txtName.Text))
            {
                MessageBox.Show("Введите название товара!");
                return;
            }

            decimal price = 0;
            if (!string.IsNullOrEmpty(txtPrice.Text))
            {
                decimal.TryParse(txtPrice.Text.Replace('.', ','), out price);
            }

            int quantity = 0;
            if (!string.IsNullOrEmpty(txtQuantity.Text))
            {
                int.TryParse(txtQuantity.Text, out quantity);
            }

            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new NpgsqlCommand("CALL gamidov_dv.add_product(@article, @name, NULL, @price, @quantity, @char::jsonb)", conn);
                cmd.Parameters.AddWithValue("@article", string.IsNullOrEmpty(txtArticle.Text) ? "" : txtArticle.Text);
                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@price", price);
                cmd.Parameters.AddWithValue("@quantity", quantity);
                cmd.Parameters.AddWithValue("@char", string.IsNullOrEmpty(txtCharacteristics.Text) ? "{}" : txtCharacteristics.Text);
                cmd.ExecuteNonQuery();
            }
            LoadProducts();
            ClearFields();
            MessageBox.Show("Товар добавлен!");
        }

        private void EditProduct()
        {
            if (dgvProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите товар для редактирования!");
                return;
            }

            int id = Convert.ToInt32(dgvProducts.SelectedRows[0].Cells["id"].Value);
            string article = dgvProducts.SelectedRows[0].Cells["article"].Value.ToString();
            string name = dgvProducts.SelectedRows[0].Cells["name"].Value.ToString();
            decimal price = Convert.ToDecimal(dgvProducts.SelectedRows[0].Cells["price"].Value);
            int quantity = Convert.ToInt32(dgvProducts.SelectedRows[0].Cells["quantity"].Value);
            string characteristics = dgvProducts.SelectedRows[0].Cells["characteristics"].Value.ToString();

            var editForm = new EditProductForm(id, article, name, price, quantity, characteristics);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadProducts();
            }
        }

        private void DeleteProduct()
        {
            if (dgvProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите товар для удаления!");
                return;
            }

            if (MessageBox.Show("Удалить товар?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                int id = Convert.ToInt32(dgvProducts.SelectedRows[0].Cells["id"].Value);
                using (var conn = new NpgsqlConnection(_connectionString))
                {
                    conn.Open();
                    var cmd = new NpgsqlCommand("DELETE FROM gamidov_dv.products WHERE id = @id", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                LoadProducts();
                MessageBox.Show("Товар удален!");
            }
        }

        private void GenerateHtmlReport()
        {
            DataTable dt = (DataTable)dgvProducts.DataSource;
            if (dt == null) return;

            string html = "<html><head><meta charset='UTF-8'><title>Отчет по товарам</title>";
            html += "<style>table {border-collapse: collapse; width: 100%;} th, td {border: 1px solid #ddd; padding: 8px;} th {background-color: #4CAF50; color: white;}</style>";
            html += "</head><body><h1>Каталог товаров</h1></table>";
            html += " hilab<th>ID</th><th>Артикул</th><th>Название</th><th>Цена</th><th>Кол-во</th><th>Поставщик</th></tr>";

            foreach (DataRow row in dt.Rows)
            {
                html += $"<tr><td>{row["id"]}</td><td>{row["article"]}</td><td>{row["name"]}</td><td>{row["price"]}</td><td>{row["quantity"]}</td><td>{row["supplier_name"]}</td></tr>";
            }
            html += "</table></body></html>";

            string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), $"Products_{DateTime.Now:yyyyMMdd_HHmmss}.html");
            File.WriteAllText(path, html);
            System.Diagnostics.Process.Start(path);
        }

        private void ClearFields()
        {
            txtArticle.Clear();
            txtName.Clear();
            txtPrice.Clear();
            txtQuantity.Clear();
            txtCharacteristics.Text = "{}";
        }
    }
}