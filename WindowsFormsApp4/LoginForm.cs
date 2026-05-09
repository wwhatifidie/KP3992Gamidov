using System;
using System.Windows.Forms;
using Npgsql;

namespace WindowsFormsApp3
{
    public partial class LoginForm : Form
    {
        private string connectionString = "Host=80.250.189.52;Port=5432;Database=dbcourse;Username=gamidov_dv;Password=i$j3r%R#c1P";

        public LoginForm()
        {
            InitializeComponent();
            this.btnLogin.Click += BtnLogin_Click;
        }

        public void ClearFields()
        {
            txtLogin.Clear();
            txtPassword.Clear();
            lblError.Text = "";
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "Введите логин и пароль!";
                return;
            }

            try
            {
                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();

                    var cmd = new NpgsqlCommand("SELECT id, name, role FROM gamidov_dv.customers WHERE login = @login AND password = @password", conn);
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@password", password);
                    var reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        int userId = reader.GetInt32(0);
                        string userName = reader.GetString(1);
                        string role = reader.GetString(2);

                        this.Hide();
                        MainForm mainForm = new MainForm(userId, userName, role, this);
                        mainForm.ShowDialog();
                    }
                    else
                    {
                        lblError.Text = "Неверный логин или пароль!";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}