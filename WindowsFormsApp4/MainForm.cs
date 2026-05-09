using FurnitureStore;
using Npgsql;
using System;
using System.Data;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace WindowsFormsApp3
{
    public partial class MainForm : Form
    {
        private int currentUserId;
        private string currentUserName;
        private string currentUserRole;
        private string connectionString = "Host=80.250.189.52;Port=5432;Database=dbcourse;Username=gamidov_dv;Password=i$j3r%R#c1P";
        private LoginForm loginFormReference;

        public MainForm(int userId, string userName, string role, LoginForm loginForm = null)
        {
            InitializeComponent();
            currentUserId = userId;
            currentUserName = userName;
            currentUserRole = role;
            loginFormReference = loginForm;
            lblWelcome.Text = $"{userName}\n({GetRoleName(role)})";

            // НАСТРОЙКА ВИДИМОСТИ В ЗАВИСИМОСТИ ОТ РОЛИ
            if (currentUserRole == "admin")
            {
                btnSuppliers.Visible = true;
                btnOrders.Visible = true;
                btnReports.Visible = true;
                btnChart.Visible = true;
                btnCart.Visible = true;
                btnProducts.Visible = true;
                btnUsers.Visible = true;
                btnCustomers.Visible = false;
                btnLogs.Visible = true;
            }
            else if (currentUserRole == "manager")
            {
                btnSuppliers.Visible = false;
                btnOrders.Visible = true;
                btnReports.Visible = true;
                btnChart.Visible = true;
                btnCart.Visible = false;
                btnProducts.Visible = false;
                btnUsers.Visible = false;
                btnCustomers.Visible = false;
                btnLogs.Visible = false;
            }
            else
            {
                btnSuppliers.Visible = false;
                btnOrders.Visible = false;
                btnReports.Visible = false;
                btnChart.Visible = false;
                btnCart.Visible = true;
                btnProducts.Visible = true;
                btnUsers.Visible = false;
                btnCustomers.Visible = false;
                btnLogs.Visible = false;
            }

            btnProducts.Click += (s, e) => OpenForm(new ProductsForm(currentUserRole));
            btnCart.Click += (s, e) => OpenForm(new CartForm(currentUserId));
            btnOrders.Click += (s, e) => OpenForm(new OrdersForm(currentUserId, currentUserRole));
            btnSuppliers.Click += (s, e) => OpenForm(new SuppliersForm());
            btnReports.Click += (s, e) => OpenForm(new ReportsForm());
            btnChart.Click += (s, e) => ShowChart();
            btnUsers.Click += (s, e) => OpenForm(new UsersForm());
            btnCustomers.Click += (s, e) => OpenForm(new UsersForm());
            btnLogs.Click += (s, e) => OpenForm(new LogsForm());

            btnLogout.Click += (s, e) =>
            {
                this.Close();
                if (loginFormReference != null)
                {
                    loginFormReference.ClearFields();
                    loginFormReference.Show();
                }
            };

            if (currentUserRole == "admin" || currentUserRole == "manager")
            {
                ShowChart();
            }
        }

        private string GetRoleName(string role)
        {
            switch (role)
            {
                case "admin": return "Администратор";
                case "manager": return "Менеджер";
                case "user": return "Покупатель";
                default: return role;
            }
        }

        private void OpenForm(Form form)
        {
            panelContent.Controls.Clear();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            form.AutoScroll = true;
            panelContent.Controls.Add(form);
            form.Show();
        }

        private void ShowChart()
        {
            panelContent.Controls.Clear();
            panelContent.Controls.Add(chartSales);
            LoadChart();
        }

        private void LoadChart()
        {
            try
            {
                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();
                    var cmd = new NpgsqlCommand(@"
                        SELECT DATE(order_date) as day, COUNT(*) as count, COALESCE(SUM(total_amount), 0) as total
                        FROM gamidov_dv.orders 
                        GROUP BY DATE(order_date)
                        ORDER BY day DESC 
                        LIMIT 7", conn);

                    var dt = new DataTable();
                    dt.Load(cmd.ExecuteReader());

                    chartSales.Series.Clear();
                    Series series = new Series("Количество заказов");
                    series.ChartType = SeriesChartType.Column;
                    series.Color = System.Drawing.Color.FromArgb(52, 152, 219);

                    for (int i = dt.Rows.Count - 1; i >= 0; i--)
                    {
                        DataRow row = dt.Rows[i];
                        string day = Convert.ToDateTime(row["day"]).ToString("dd.MM");
                        int count = Convert.ToInt32(row["count"]);
                        series.Points.AddXY(day, count);
                    }

                    chartSales.Series.Add(series);
                    chartSales.ChartAreas[0].AxisX.Title = "Дата";
                    chartSales.ChartAreas[0].AxisY.Title = "Количество заказов";
                    chartSales.Titles.Clear();
                    chartSales.Titles.Add("Динамика заказов за последние 7 дней");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки графика: {ex.Message}");
            }
        }
    }
}