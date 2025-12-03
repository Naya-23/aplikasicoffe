using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace aplikasicoffe
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtusername.Text.Trim();
            string password = txtpassword.Text.Trim();

            // Validasi input kosong
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Username dan Password tidak boleh kosong!",
                    "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(
                    "Data Source=.;Initial Catalog=aplikasicoffe;Integrated Security=True"))
                {
                    conn.Open();

                    string query = "SELECT role FROM tb_user WHERE username=@username AND password=@password";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", password);

                        SqlDataReader dr = cmd.ExecuteReader();

                        // Jika data ditemukan → login berhasil
                        if (dr.Read())
                        {
                            string role = dr["role"].ToString();
                            dr.Close();

                            if (role == "admin")
                            {
                                MessageBox.Show("Login berhasil sebagai ADMIN");
                                FormAdmin fa = new FormAdmin();
                                fa.Show();
                                this.Hide();
                            }
                            else if (role == "kasir")
                            {
                                MessageBox.Show("Login berhasil sebagai KASIR");
                                FormKasir fk = new FormKasir();
                                fk.Show();
                                this.Hide();
                            }
                        }
                        else
                        {
                            MessageBox.Show("Username atau password salah!",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void login_Load(object sender, EventArgs e)
        {

        }
    }
}
