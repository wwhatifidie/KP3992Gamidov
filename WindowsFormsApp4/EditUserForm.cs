using System;
using System.Windows.Forms;
using Npgsql;

namespace WindowsFormsApp3
{
    public partial class EditUserForm : Form
    {
        private string _connectionString = "Host=80.250.189.52;Port=5432;Database=dbcourse;Username=gamidov_dv;Password=i$j3r%R#c1P";
        private int _userId;
        private string _oldLogin;

        public EditUserForm(int id, string name, string login, string role, string phone)
        {
            InitializeComponent();
            _userId = id;
            _oldLogin = login;

            txtName.Text = name;
            txtLogin.Text = login;
            txtPhone.Text = phone;

            if (role == "user") cmbRole.SelectedIndex = 0;
            else if (role == "manager") cmbRole.SelectedIndex = 1;
            else if (role == "admin") cmbRole.SelectedIndex = 2;

            btnSave.Click += BtnSave_Click;
            btnCancel.Click += BtnCancel_Click;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtName.Text) || string.IsNullOrEmpty(txtLogin.Text) || string.IsNullOrEmpty(txtPhone.Text))
            {
                MessageBox.Show("Заполните имя, логин и телефон!");
                return;
            }

            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();

                if (txtLogin.Text != _oldLogin)
                {
                    var checkCmd = new NpgsqlCommand("SELECT COUNT(*) FROM gamidov_dv.customers WHERE login = @login AND id != @id", conn);
                    checkCmd.Parameters.AddWithValue("@login", txtLogin.Text);
                    checkCmd.Parameters.AddWithValue("@id", _userId);
                    int exists = Convert.ToInt32(checkCmd.ExecuteScalar());
                    if (exists > 0)
                    {
                        MessageBox.Show("Пользователь с таким логином уже существует!");
                        return;
                    }
                }

                // ПРИВЕДЕНИЕ ТИПА: ::user_role
                if (string.IsNullOrEmpty(txtPassword.Text))
                {
                    var cmd = new NpgsqlCommand("UPDATE gamidov_dv.customers SET name = @name, role = @role::user_role, login = @login, phone = @phone WHERE id = @id", conn);
                    cmd.Parameters.AddWithValue("@id", _userId);
                    cmd.Parameters.AddWithValue("@name", txtName.Text);
                    cmd.Parameters.AddWithValue("@role", cmbRole.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@login", txtLogin.Text);
                    cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
                    cmd.ExecuteNonQuery();
                }
                else
                {
                    var cmd = new NpgsqlCommand("UPDATE gamidov_dv.customers SET name = @name, role = @role::user_role, login = @login, password = @password, phone = @phone WHERE id = @id", conn);
                    cmd.Parameters.AddWithValue("@id", _userId);
                    cmd.Parameters.AddWithValue("@name", txtName.Text);
                    cmd.Parameters.AddWithValue("@role", cmbRole.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@login", txtLogin.Text);
                    cmd.Parameters.AddWithValue("@password", txtPassword.Text);
                    cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Пользователь изменен!");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void InitializeComponent()
        {
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtLogin = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.lblName = new System.Windows.Forms.Label();
            this.lblLogin = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.lblRole = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(30, 30);
            this.lblName.Text = "Имя:";
            this.txtName.Location = new System.Drawing.Point(120, 27);
            this.txtName.Size = new System.Drawing.Size(200, 23);

            this.lblLogin.AutoSize = true;
            this.lblLogin.Location = new System.Drawing.Point(30, 70);
            this.lblLogin.Text = "Логин:";
            this.txtLogin.Location = new System.Drawing.Point(120, 67);
            this.txtLogin.Size = new System.Drawing.Size(200, 23);

            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(30, 110);
            this.lblPassword.Text = "Пароль:";
            this.txtPassword.Location = new System.Drawing.Point(120, 107);
            this.txtPassword.Size = new System.Drawing.Size(200, 23);
            this.txtPassword.UseSystemPasswordChar = true;

            this.lblPhone.AutoSize = true;
            this.lblPhone.Location = new System.Drawing.Point(30, 150);
            this.lblPhone.Text = "Телефон:";
            this.txtPhone.Location = new System.Drawing.Point(120, 147);
            this.txtPhone.Size = new System.Drawing.Size(200, 23);

            this.lblRole.AutoSize = true;
            this.lblRole.Location = new System.Drawing.Point(30, 190);
            this.lblRole.Text = "Роль:";
            this.cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbRole.Items.AddRange(new object[] { "user", "manager", "admin" });
            this.cmbRole.Location = new System.Drawing.Point(120, 187);
            this.cmbRole.Size = new System.Drawing.Size(200, 23);

            this.btnSave.BackColor = System.Drawing.Color.FromArgb(46, 204, 113);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(80, 240);
            this.btnSave.Size = new System.Drawing.Size(100, 35);
            this.btnSave.Text = "Сохранить";
            this.btnSave.UseVisualStyleBackColor = false;

            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(149, 165, 166);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(200, 240);
            this.btnCancel.Size = new System.Drawing.Size(100, 35);
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = false;

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(370, 310);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.cmbRole);
            this.Controls.Add(this.lblRole);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtLogin);
            this.Controls.Add(this.lblLogin);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblName);
            this.Name = "EditUserForm";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Редактирование пользователя";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtLogin;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblLogin;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}