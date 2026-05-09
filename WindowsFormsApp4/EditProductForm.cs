using System;
using System.Windows.Forms;
using Npgsql;

namespace WindowsFormsApp3
{
    public partial class EditProductForm : Form
    {
        private string _connectionString = "Host=80.250.189.52;Port=5432;Database=dbcourse;Username=gamidov_dv;Password=i$j3r%R#c1P";
        private int _productId;

        public EditProductForm(int productId, string article, string name, decimal price, int quantity, string characteristics)
        {
            InitializeComponent();
            _productId = productId;

            txtArticle.Text = article;
            txtName.Text = name;
            txtPrice.Text = price.ToString();
            txtQuantity.Text = quantity.ToString();
            txtCharacteristics.Text = string.IsNullOrEmpty(characteristics) ? "{}" : characteristics;

            // ПОДПИСКА НА СОБЫТИЯ
            this.btnSave.Click += BtnSave_Click;
            this.btnCancel.Click += BtnCancel_Click;
        }

        private void BtnSave_Click(object sender, EventArgs e)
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
                var cmd = new NpgsqlCommand(@"UPDATE gamidov_dv.products 
                                               SET article = @article, name = @name, 
                                                   price = @price, quantity = @quantity, 
                                                   characteristics = @char::jsonb 
                                               WHERE id = @id", conn);
                cmd.Parameters.AddWithValue("@id", _productId);
                cmd.Parameters.AddWithValue("@article", string.IsNullOrEmpty(txtArticle.Text) ? "" : txtArticle.Text);
                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@price", price);
                cmd.Parameters.AddWithValue("@quantity", quantity);
                cmd.Parameters.AddWithValue("@char", string.IsNullOrEmpty(txtCharacteristics.Text) ? "{}" : txtCharacteristics.Text);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Товар изменен!");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}