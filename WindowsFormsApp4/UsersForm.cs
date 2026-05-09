using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace WindowsFormsApp3
{
    public partial class UsersForm : Form
    {
        private string _connectionString = "Host=80.250.189.52;Port=5432;Database=dbcourse;Username=gamidov_dv;Password=i$j3r%R#c1P";

        public UsersForm()
        {
            InitializeComponent();
            LoadUsers();

            btnRefresh.Click += (s, e) => LoadUsers();
            btnAdd.Click += (s, e) => AddUser();
            btnEdit.Click += (s, e) => EditUser();
            btnDelete.Click += (s, e) => DeleteUser();
            dgvUsers.DoubleClick += (s, e) => EditUser();
        }

        private void LoadUsers()
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new NpgsqlCommand("SELECT id, name, role::text, login, phone FROM gamidov_dv.customers ORDER BY id", conn);
                var dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                dgvUsers.DataSource = dt;
                dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dgvUsers.Columns["id"].HeaderText = "ID";
                dgvUsers.Columns["name"].HeaderText = "Имя";
                dgvUsers.Columns["role"].HeaderText = "Роль";
                dgvUsers.Columns["login"].HeaderText = "Логин";
                dgvUsers.Columns["phone"].HeaderText = "Телефон";
            }
        }

        private void AddUser()
        {
            if (string.IsNullOrEmpty(txtName.Text) || string.IsNullOrEmpty(txtLogin.Text) || string.IsNullOrEmpty(txtPassword.Text) || string.IsNullOrEmpty(txtPhone.Text))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();

                var checkCmd = new NpgsqlCommand("SELECT COUNT(*) FROM gamidov_dv.customers WHERE login = @login", conn);
                checkCmd.Parameters.AddWithValue("@login", txtLogin.Text);
                int exists = Convert.ToInt32(checkCmd.ExecuteScalar());
                if (exists > 0)
                {
                    MessageBox.Show("Пользователь с таким логином уже существует!");
                    return;
                }

                var cmd = new NpgsqlCommand("INSERT INTO gamidov_dv.customers (name, role, login, password, phone) VALUES (@name, @role::user_role, @login, @password, @phone)", conn);
                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@role", cmbRole.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@login", txtLogin.Text);
                cmd.Parameters.AddWithValue("@password", txtPassword.Text);
                cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
                cmd.ExecuteNonQuery();
            }
            LoadUsers();
            ClearFields();
            MessageBox.Show("Пользователь добавлен!");
        }

        private void EditUser()
        {
            if (dgvUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите пользователя для редактирования!");
                return;
            }

            int id = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["id"].Value);
            string name = dgvUsers.SelectedRows[0].Cells["name"].Value.ToString();
            string login = dgvUsers.SelectedRows[0].Cells["login"].Value.ToString();
            string role = dgvUsers.SelectedRows[0].Cells["role"].Value.ToString();
            string phone = dgvUsers.SelectedRows[0].Cells["phone"].Value.ToString();

            var editForm = new EditUserForm(id, name, login, role, phone);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadUsers();
            }
        }

        private void DeleteUser()
        {
            if (dgvUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите пользователя для удаления!");
                return;
            }

            int id = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["id"].Value);
            string name = dgvUsers.SelectedRows[0].Cells["name"].Value.ToString();
            string login = dgvUsers.SelectedRows[0].Cells["login"].Value.ToString();
            string role = dgvUsers.SelectedRows[0].Cells["role"].Value.ToString();

            if (login == "admin")
            {
                MessageBox.Show("Нельзя удалить администратора!");
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Вы действительно хотите удалить пользователя?\n\n" +
                $"Имя: {name}\n" +
                $"Логин: {login}\n" +
                $"Роль: {role}\n\n" +
                $"ВНИМАНИЕ! Все заказы и корзина этого пользователя также будут удалены!",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                using (var conn = new NpgsqlConnection(_connectionString))
                {
                    conn.Open();

                    // 1. Сначала удаляем корзину (cart) для всех заказов пользователя
                    var deleteCartCmd = new NpgsqlCommand("DELETE FROM gamidov_dv.cart WHERE order_id IN (SELECT id FROM gamidov_dv.orders WHERE customer_id = @id)", conn);
                    deleteCartCmd.Parameters.AddWithValue("@id", id);
                    deleteCartCmd.ExecuteNonQuery();

                    // 2. Потом удаляем заказы пользователя
                    var deleteOrdersCmd = new NpgsqlCommand("DELETE FROM gamidov_dv.orders WHERE customer_id = @id", conn);
                    deleteOrdersCmd.Parameters.AddWithValue("@id", id);
                    int ordersDeleted = deleteOrdersCmd.ExecuteNonQuery();

                    // 3. Потом удаляем самого пользователя
                    var deleteUserCmd = new NpgsqlCommand("DELETE FROM gamidov_dv.customers WHERE id = @id", conn);
                    deleteUserCmd.Parameters.AddWithValue("@id", id);
                    deleteUserCmd.ExecuteNonQuery();

                    if (ordersDeleted > 0)
                    {
                        MessageBox.Show($"Пользователь и его {ordersDeleted} заказ(ов) удалены!");
                    }
                    else
                    {
                        MessageBox.Show("Пользователь удален!");
                    }
                }
                LoadUsers();
            }
        }

        private void ClearFields()
        {
            txtName.Clear();
            txtLogin.Clear();
            txtPassword.Clear();
            txtPhone.Clear();
            cmbRole.SelectedIndex = 0;
        }
    }
}