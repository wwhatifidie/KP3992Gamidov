using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using Npgsql;

namespace WindowsFormsApp3
{
    public partial class SuppliersForm : Form
    {
        private string connectionString = "Host=80.250.189.52;Port=5432;Database=dbcourse;Username=gamidov_dv;Password=i$j3r%R#c1P";

        public SuppliersForm()
        {
            InitializeComponent();
            this.Size = new System.Drawing.Size(850, 500);
            this.MinimumSize = new System.Drawing.Size(750, 400);
            LoadSuppliers();

            btnRefresh.Click += (s, e) => LoadSuppliers();
            btnAdd.Click += (s, e) => AddSupplier();
            btnEdit.Click += (s, e) => EditSupplier();
            btnDelete.Click += (s, e) => DeleteSupplier();
            btnHtmlReport.Click += (s, e) => GenerateHtmlReport();
        }

        private void LoadSuppliers()
        {
            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new NpgsqlCommand(@"SELECT s.id, s.name, c.name as city_name 
                                               FROM gamidov_dv.suppliers s
                                               LEFT JOIN gamidov_dv.cities c ON s.city_id = c.id", conn);
                var dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                dgvSuppliers.DataSource = dt;
                dgvSuppliers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            }
        }

        private void AddSupplier()
        {
            if (string.IsNullOrEmpty(txtName.Text))
            {
                MessageBox.Show("Введите название поставщика");
                return;
            }

            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();

                int? cityId = null;
                if (!string.IsNullOrEmpty(txtCity.Text))
                {
                    var cmdCity = new NpgsqlCommand("SELECT id FROM gamidov_dv.cities WHERE name = @name", conn);
                    cmdCity.Parameters.AddWithValue("@name", txtCity.Text);
                    var result = cmdCity.ExecuteScalar();

                    if (result == null)
                    {
                        var cmdInsertCity = new NpgsqlCommand("INSERT INTO gamidov_dv.cities (name) VALUES (@name) RETURNING id", conn);
                        cmdInsertCity.Parameters.AddWithValue("@name", txtCity.Text);
                        cityId = (int)cmdInsertCity.ExecuteScalar();
                    }
                    else
                    {
                        cityId = (int)result;
                    }
                }

                var cmd = new NpgsqlCommand("INSERT INTO gamidov_dv.suppliers (name, city_id) VALUES (@name, @cityId)", conn);
                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@cityId", (object)cityId ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
            LoadSuppliers();
            ClearFields();
        }

        private void EditSupplier()
        {
            if (dgvSuppliers.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dgvSuppliers.SelectedRows[0].Cells["id"].Value);

            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new NpgsqlCommand("UPDATE gamidov_dv.suppliers SET name = @name WHERE id = @id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.ExecuteNonQuery();
            }
            LoadSuppliers();
            ClearFields();
        }

        private void DeleteSupplier()
        {
            if (dgvSuppliers.SelectedRows.Count == 0) return;
            if (MessageBox.Show("Удалить поставщика?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                int id = Convert.ToInt32(dgvSuppliers.SelectedRows[0].Cells["id"].Value);
                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();
                    var cmd = new NpgsqlCommand("DELETE FROM gamidov_dv.suppliers WHERE id = @id", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                LoadSuppliers();
            }
        }

        private void GenerateHtmlReport()
        {
            string html = "<html><head><meta charset='UTF-8'><title>Поставщики</title>";
            html += "<style>table {border-collapse: collapse; width: 100%;} th, td {border: 1px solid #ddd; padding: 8px;} th {background-color: #f39c12; color: white;}</style>";
            html += "</head><body><h1>Список поставщиков</h1><tr>";
            html += " hilab<th>ID</th><th>Название</th><th>Город</th></tr>";

            foreach (DataGridViewRow row in dgvSuppliers.Rows)
            {
                if (row.IsNewRow) continue;
                html += $"<tr><td>{row.Cells["id"].Value}</td><td>{row.Cells["name"].Value}</td><td>{row.Cells["city_name"]?.Value}</td></tr>";
            }
            html += "</table></body></html>";

            string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), $"Suppliers_{DateTime.Now:yyyyMMdd_HHmmss}.html");
            File.WriteAllText(path, html);
            System.Diagnostics.Process.Start(path);
        }

        private void ClearFields()
        {
            txtName.Clear();
            txtCity.Clear();
        }
    }
}