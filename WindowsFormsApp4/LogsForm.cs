using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace WindowsFormsApp3
{
    public partial class LogsForm : Form
    {
        private string _connectionString = "Host=80.250.189.52;Port=5432;Database=dbcourse;Username=gamidov_dv;Password=i$j3r%R#c1P";

        public LogsForm()
        {
            InitializeComponent();
            LoadLogs();

            btnRefresh.Click += (s, e) => LoadLogs();
            btnClear.Click += (s, e) => ClearLogs();
        }

        private void LoadLogs()
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new NpgsqlCommand(@"
                    SELECT id, order_id, action, 
                           changed_at, 
                           old_data::text, 
                           new_data::text 
                    FROM gamidov_dv.order_logs 
                    ORDER BY changed_at DESC", conn);
                var dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                dgvLogs.DataSource = dt;
                dgvLogs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dgvLogs.Columns["id"].HeaderText = "ID";
                dgvLogs.Columns["order_id"].HeaderText = "Заказ";
                dgvLogs.Columns["action"].HeaderText = "Действие";
                dgvLogs.Columns["changed_at"].HeaderText = "Дата изменения";
                dgvLogs.Columns["old_data"].HeaderText = "Старые данные";
                dgvLogs.Columns["new_data"].HeaderText = "Новые данные";
            }
        }

        private void ClearLogs()
        {
            if (MessageBox.Show("Очистить все логи? Это действие необратимо!",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                using (var conn = new NpgsqlConnection(_connectionString))
                {
                    conn.Open();
                    var cmd = new NpgsqlCommand("DELETE FROM gamidov_dv.order_logs", conn);
                    cmd.ExecuteNonQuery();
                }
                LoadLogs();
                MessageBox.Show("Логи очищены!");
            }
        }
    }
}