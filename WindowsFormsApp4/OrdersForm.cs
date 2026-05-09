using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using Npgsql;

namespace WindowsFormsApp3
{
    public partial class OrdersForm : Form
    {
        private string connectionString = "Host=80.250.189.52;Port=5432;Database=dbcourse;Username=gamidov_dv;Password=i$j3r%R#c1P";
        private int userId;
        private string userRole;

        public OrdersForm(int userId, string role)
        {
            InitializeComponent();
            this.userId = userId;
            this.userRole = role;
            this.Size = new System.Drawing.Size(780, 550);
            this.MinimumSize = new System.Drawing.Size(1000, 550);
            LoadOrders();

            btnRefresh.Click += (s, e) => LoadOrders();
            btnHtmlReport.Click += (s, e) => GenerateHtmlReport();
            btnViewDetails.Click += (s, e) => ViewOrderDetails();
            btnUpdateStatus.Click += (s, e) => UpdateOrderStatus();

            if (role != "admin" && role != "manager")
            {
                cmbStatus.Enabled = false;
                btnUpdateStatus.Visible = false;
                lblStatus.Visible = false;
            }
        }

        private void LoadOrders()
        {
            try
            {
                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();
                    NpgsqlCommand cmd;

                    if (userRole == "user")
                    {
                        cmd = new NpgsqlCommand(@"SELECT o.id, o.order_date, o.status, o.total_amount 
                                                  FROM gamidov_dv.orders o
                                                  WHERE o.customer_id = @userId
                                                  ORDER BY o.order_date DESC", conn);
                        cmd.Parameters.AddWithValue("@userId", userId);
                    }
                    else
                    {
                        cmd = new NpgsqlCommand(@"SELECT o.id, o.order_date, o.status, o.total_amount, c.name as customer_name 
                                                  FROM gamidov_dv.orders o
                                                  JOIN gamidov_dv.customers c ON o.customer_id = c.id
                                                  ORDER BY o.order_date DESC", conn);
                    }

                    var dt = new DataTable();
                    dt.Load(cmd.ExecuteReader());
                    dgvOrders.DataSource = dt;
                    dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void UpdateOrderStatus()
        {
            if (dgvOrders.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите заказ");
                return;
            }

            int orderId = Convert.ToInt32(dgvOrders.SelectedRows[0].Cells["id"].Value);
            string newStatus = cmbStatus.SelectedItem.ToString();

            try
            {
                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();
                    var cmd = new NpgsqlCommand("CALL gamidov_dv.update_order_status(@orderId, @newStatus)", conn);
                    cmd.Parameters.AddWithValue("@orderId", orderId);
                    cmd.Parameters.AddWithValue("@newStatus", newStatus);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Статус обновлен!");
                LoadOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }







        private void ViewOrderDetails()
        {
            if (dgvOrders.SelectedRows.Count == 0) return;
            int orderId = Convert.ToInt32(dgvOrders.SelectedRows[0].Cells["id"].Value);

            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new NpgsqlCommand("SELECT * FROM gamidov_dv.order_details WHERE order_id = @orderId", conn);
                cmd.Parameters.AddWithValue("@orderId", orderId);
                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    string details = $"Заказ №{orderId}\n";
                    details += $"Дата: {reader["order_date"]}\n";
                    details += $"Статус: {reader["status"]}\n";
                    details += $"Клиент: {reader["customer_name"]}\n";
                    details += $"Телефон: {reader["customer_phone"]}\n";
                    details += $"Сумма: {reader["total_amount"]} руб.\n";
                    details += $"\nТовары:\n{reader["items"]}";

                    MessageBox.Show(details, "Детали заказа", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void GenerateHtmlReport()
        {
            string html = "<html><head><meta charset='UTF-8'><title>Отчет по заказам</title>";
            html += "<style>table {border-collapse: collapse; width: 100%;} th, td {border: 1px solid #ddd; padding: 8px;} th {background-color: #4CAF50; color: white;} .delivered {background-color: #d4edda;} .cancelled {background-color: #f8d7da;}</style>";
            html += "</head><body><h1>Список заказов</h1><table>";

            html += "<tr><th>ID</th><th>Дата</th><th>Статус</th><th>Сумма</th>";
            if (userRole != "user") html += "<th>Клиент</th>";
            html += "</tr>";

            foreach (DataGridViewRow row in dgvOrders.Rows)
            {
                if (row.IsNewRow) continue;
                string status = row.Cells["status"].Value.ToString();
                string rowClass = status == "доставлен" ? "delivered" : (status == "отменен" ? "cancelled" : "");

                html += $"<tr class='{rowClass}'>";
                html += $"<td>{row.Cells["id"].Value}</td>";
                html += $"<td>{row.Cells["order_date"].Value}</td>";
                html += $"<td>{status}</td>";
                html += $"<td>{row.Cells["total_amount"].Value}</td>";
                if (userRole != "user") html += $"<td>{row.Cells["customer_name"]?.Value}</td>";
                html += "</tr>";
            }
            html += "<table></body></html>";

            string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), $"Orders_{DateTime.Now:yyyyMMdd_HHmmss}.html");
            File.WriteAllText(path, html);
            System.Diagnostics.Process.Start(path);
        }

        private void OrdersForm_Load(object sender, EventArgs e)
        {

        }
    }
}