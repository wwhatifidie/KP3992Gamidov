using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace WindowsFormsApp3
{
    public partial class CartForm : Form
    {
        private string connectionString = "Host=80.250.189.52;Port=5432;Database=dbcourse;Username=gamidov_dv;Password=i$j3r%R#c1P";
        private int customerId;
        private int? currentOrderId = null;

        public CartForm(int custId)
        {
            InitializeComponent();
            customerId = custId;
            this.Size = new System.Drawing.Size(680, 550);
            this.MinimumSize = new System.Drawing.Size(600, 450);
            LoadProducts();
            LoadCart();

            btnRefresh.Click += (s, e) => LoadCart();
            btnRemove.Click += (s, e) => RemoveFromCart();
            btnAddToCart.Click += (s, e) => AddToCart();
            btnSubmitOrder.Click += (s, e) => SubmitOrder();
        }

        private void LoadProducts()
        {
            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new NpgsqlCommand("SELECT id, name, price FROM gamidov_dv.products WHERE quantity > 0", conn);
                var dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                cmbProducts.DataSource = dt;
                cmbProducts.DisplayMember = "name";
                cmbProducts.ValueMember = "id";
            }
        }

        private void LoadCart()
        {
            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                var cmdOrder = new NpgsqlCommand("SELECT id FROM gamidov_dv.orders WHERE customer_id = @custId AND status = 'новый' ORDER BY id DESC LIMIT 1", conn);
                cmdOrder.Parameters.AddWithValue("@custId", customerId);
                var result = cmdOrder.ExecuteScalar();
                currentOrderId = result != null ? Convert.ToInt32(result) : (int?)null;

                if (currentOrderId == null)
                {
                    dgvCart.DataSource = null;
                    lblTotal.Text = "Итого: 0 руб.";
                    return;
                }

                var cmd = new NpgsqlCommand(@"SELECT cart.id, p.name as product_name, p.article, cart.quantity, cart.price_at_order 
                                               FROM gamidov_dv.cart 
                                               JOIN gamidov_dv.products p ON cart.product_id = p.id 
                                               WHERE cart.order_id = @orderId", conn);
                cmd.Parameters.AddWithValue("@orderId", currentOrderId);
                var dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                dgvCart.DataSource = dt;
                dgvCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                decimal total = 0;
                foreach (DataRow row in dt.Rows)
                    total += Convert.ToDecimal(row["price_at_order"]) * Convert.ToInt32(row["quantity"]);
                lblTotal.Text = $"Итого: {total:F2} руб.";
            }
        }

        private void AddToCart()
        {
            if (cmbProducts.SelectedValue == null) return;
            int productId = (int)cmbProducts.SelectedValue;
            int quantity = (int)nudQuantity.Value;

            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();

                if (currentOrderId == null)
                {
                    var cmdCreate = new NpgsqlCommand("INSERT INTO gamidov_dv.orders (customer_id, status, total_amount) VALUES (@custId, 'новый', NULL) RETURNING id", conn);
                    cmdCreate.Parameters.AddWithValue("@custId", customerId);
                    currentOrderId = (int)cmdCreate.ExecuteScalar();
                }

                var cmdPrice = new NpgsqlCommand("SELECT price FROM gamidov_dv.products WHERE id = @id", conn);
                cmdPrice.Parameters.AddWithValue("@id", productId);
                decimal price = Convert.ToDecimal(cmdPrice.ExecuteScalar());

                var cmdCart = new NpgsqlCommand("INSERT INTO gamidov_dv.cart (order_id, product_id, quantity, price_at_order) VALUES (@orderId, @productId, @quantity, @price)", conn);
                cmdCart.Parameters.AddWithValue("@orderId", currentOrderId);
                cmdCart.Parameters.AddWithValue("@productId", productId);
                cmdCart.Parameters.AddWithValue("@quantity", quantity);
                cmdCart.Parameters.AddWithValue("@price", price);
                cmdCart.ExecuteNonQuery();
            }
            LoadCart();
        }

        private void RemoveFromCart()
        {
            if (dgvCart.SelectedRows.Count == 0) return;
            int cartId = Convert.ToInt32(dgvCart.SelectedRows[0].Cells["id"].Value);

            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new NpgsqlCommand("DELETE FROM gamidov_dv.cart WHERE id = @id", conn);
                cmd.Parameters.AddWithValue("@id", cartId);
                cmd.ExecuteNonQuery();
            }
            LoadCart();
        }

        private void SubmitOrder()
        {
            if (currentOrderId == null)
            {
                MessageBox.Show("Корзина пуста!");
                return;
            }

            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new NpgsqlCommand("UPDATE gamidov_dv.orders SET status = 'в обработке' WHERE id = @orderId", conn);
                cmd.Parameters.AddWithValue("@orderId", currentOrderId);
                cmd.ExecuteNonQuery();
            }
            MessageBox.Show($"Заказ #{currentOrderId} оформлен и отправлен менеджеру!");
            currentOrderId = null;
            LoadCart();
        }
    }
}