using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Npgsql;

namespace FurnitureStore
{
    public partial class ReportsForm : Form
    {
        private string connString = "Host=80.250.189.52;Port=5432;Database=dbcourse;Username=gamidov_dv;Password=i$j3r%R#c1P";
        private DataTable currentDataTable;

        public ReportsForm()
        {
            InitializeComponent(); // Этот метод теперь ТОЛЬКО из Designer.cs
            cmbReportType.SelectedIndex = 0;
            SubscribeEvents();
        }

        private void SubscribeEvents()
        {
            btnLoadReport.Click += BtnLoadReport_Click;
            btnExportHtml.Click += BtnExportHtml_Click;
            btnClose.Click += (s, e) => this.Close();
        }

        private void BtnLoadReport_Click(object sender, EventArgs e)
        {
            string reportType = cmbReportType.SelectedItem.ToString();

            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    string sql = "";

                    switch (reportType)
                    {
                        case "Клиенты":
                            sql = @"
                                SELECT c.id, c.name, c.phone, c.email, 
                                       COALESCE(ct.name, 'Не указан') as city, 
                                       c.created_at
                                FROM gamidov_dv.customers c
                                LEFT JOIN gamidov_dv.cities ct ON c.city_id = ct.id
                                ORDER BY c.id";
                            break;
                        case "Товары":
                            sql = @"
                                SELECT p.id, p.article, p.name, 
                                       CAST(p.price AS numeric(10,2)) as price, 
                                       p.quantity,
                                       LEFT(p.characteristics::text, 100) as characteristics,
                                       COALESCE(s.name, 'Не указан') as supplier_name,
                                       COALESCE(c.name, 'Не указан') as supplier_city
                                FROM gamidov_dv.products p
                                LEFT JOIN gamidov_dv.suppliers s ON p.supplier_id = s.id
                                LEFT JOIN gamidov_dv.cities c ON s.city_id = c.id
                                ORDER BY p.id";
                            break;
                        case "Заказы":
                            sql = @"
                                SELECT o.id, o.order_date::date as order_date, o.status, 
                                       COALESCE(c.name, 'Не указан') as customer_name, 
                                       CAST(o.total_amount AS numeric(10,2)) as total_amount
                                FROM gamidov_dv.orders o
                                LEFT JOIN gamidov_dv.customers c ON o.customer_id = c.id
                                ORDER BY o.id DESC";
                            break;
                        case "Статистика":
                            sql = @"
                                SELECT id, name, phone, email, 
                                       COALESCE(city, 'Не указан') as city, 
                                       orders_count, 
                                       CAST(total_spent AS numeric(10,2)) as total_spent
                                FROM gamidov_dv.customer_orders_count
                                ORDER BY total_spent DESC";
                            break;
                    }

                    using (var adapter = new NpgsqlDataAdapter(sql, conn))
                    {
                        currentDataTable = new DataTable();
                        adapter.Fill(currentDataTable);
                        dgvReport.DataSource = currentDataTable;
                        dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void BtnExportHtml_Click(object sender, EventArgs e)
        {
            if (currentDataTable == null || currentDataTable.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта! Сначала загрузите отчет.");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "HTML files (*.html)|*.html";
            sfd.FileName = $"{cmbReportType.SelectedItem}_{DateTime.Now:yyyyMMdd_HHmmss}.html";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                StringBuilder html = new StringBuilder();
                html.AppendLine("<!DOCTYPE html>");
                html.AppendLine("<html>");
                html.AppendLine("<head>");
                html.AppendLine("<meta charset='UTF-8'>");
                html.AppendLine($"<title>{cmbReportType.SelectedItem}</title>");
                html.AppendLine("<style>");
                html.AppendLine("body { font-family: 'Segoe UI', Arial, sans-serif; margin: 30px; background: #f5f5f5; }");
                html.AppendLine(".container { max-width: 1400px; margin: 0 auto; background: white; padding: 20px; border-radius: 10px; box-shadow: 0 0 10px rgba(0,0,0,0.1); }");
                html.AppendLine("h1 { color: #8B4513; border-bottom: 3px solid #8B4513; padding-bottom: 10px; }");
                html.AppendLine(".info { color: #666; margin-bottom: 20px; }");
                html.AppendLine("table { border-collapse: collapse; width: 100%; margin-top: 20px; }");
                html.AppendLine("th, td { border: 1px solid #ddd; padding: 10px; text-align: left; vertical-align: top; }");
                html.AppendLine("th { background-color: #8B4513; color: white; font-weight: bold; }");
                html.AppendLine("tr:nth-child(even) { background-color: #f9f9f9; }");
                html.AppendLine("tr:hover { background-color: #f5f5f5; }");
                html.AppendLine("td { word-wrap: break-word; max-width: 300px; }");
                html.AppendLine("</style>");
                html.AppendLine("</head>");
                html.AppendLine("<body>");
                html.AppendLine("<div class='container'>");
                html.AppendLine($"<h1>📊 {cmbReportType.SelectedItem}</h1>");
                html.AppendLine($"<div class='info'>Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm:ss}</div>");
                html.AppendLine($"<div class='info'>Всего записей: {currentDataTable.Rows.Count}</div>");

                html.AppendLine("<table>");
                html.AppendLine("<thead>");
                html.AppendLine("<tr>");

                foreach (DataColumn col in currentDataTable.Columns)
                {
                    string colName = col.ColumnName.Replace("_", " ").ToUpper();
                    html.AppendLine($"<th>{colName}</th>");
                }
                html.AppendLine("</tr>");
                html.AppendLine("</thead>");
                html.AppendLine("<tbody>");

                foreach (DataRow row in currentDataTable.Rows)
                {
                    html.AppendLine("<tr>");
                    foreach (DataColumn col in currentDataTable.Columns)
                    {
                        string value = row[col] != DBNull.Value ? row[col].ToString() : "";

                        if (value.Length > 150)
                        {
                            value = value.Substring(0, 150) + "...";
                        }

                        if (col.DataType == typeof(decimal) || col.DataType == typeof(double))
                        {
                            if (decimal.TryParse(value, out decimal num))
                            {
                                value = num.ToString("N2");
                            }
                        }

                        html.AppendLine($"<td>{System.Security.SecurityElement.Escape(value)}</td>");
                    }
                    html.AppendLine("</tr>");
                }

                html.AppendLine("</tbody>");
                html.AppendLine("</table>");
                html.AppendLine("</div>");
                html.AppendLine("</body>");
                html.AppendLine("</html>");

                File.WriteAllText(sfd.FileName, html.ToString());
                MessageBox.Show($"Отчет сохранен!\nФайл: {sfd.FileName}", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                System.Diagnostics.Process.Start(sfd.FileName);
            }
        }
    }
}