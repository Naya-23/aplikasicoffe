using System;
using System.Windows.Forms;
using System.ComponentModel; // Ditambahkan jika diperlukan

namespace aplikasicoffe
{
    // Pastikan ini adalah class login yang benar
    public partial class login : Form
    {
        // =========================================================
        // BAGIAN YANG HILANG DAN HARUS DIKEMBALIKAN
        // Variabel untuk mengacu ke komponen (controls)
        // Dideklarasikan di sini agar bisa diakses oleh kode C# Anda.
        // Variabel-variabel ini dicopy dari login.Designer.cs Anda:
        // =========================================================
        private System.Windows.Forms.TextBox txtusername;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.TextBox txtpassword;
        private System.Windows.Forms.Label lblogin;
        private System.Windows.Forms.Button btnLogin;
        private System.ComponentModel.IContainer components = null; // Tambahkan ini jika error masih muncul

        // Deklarasi IContainer dan Dispose method yang benar (biasanya dari designer)
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        // =========================================================
        // KONSTRUKTOR DAN EVENT HANDLER
        // =========================================================

        public login()
        {
            InitializeComponent();
        }

        // Event handler yang sudah terpasang dari designer
        private void login_Load(object sender, EventArgs e)
        {
            // Atur properti PasswordChar agar input password tidak terlihat
            txtpassword.PasswordChar = '*';
        }

        // Event handler untuk tombol btnLogin
        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Mengambil input dari TextBox dengan ID yang benar
            string username = txtusername.Text.Trim();
            string password = txtpassword.Text;

            // --- LOGIKA PEMBAGIAN ROLE (HARDCODE) ---

            // Kasus 1: Login sebagai ADMIN
            if (username.ToLower() == "admin" && password == "admin123")
            {
                // Arahkan ke Form Admin
                FormAdmin formAdmin = new FormAdmin();

                // Sembunyikan Form Login dan tampilkan Form Admin
                this.Hide();
                formAdmin.Show();
            }
            // Kasus 2: Login sebagai KASIR
            else if (username.ToLower() == "kasir" && password == "kasir123")
            {
                // Arahkan Kasir ke Form Menu (menu.cs)
                menu formMenu = new menu();

                // Sembunyikan Form Login dan tampilkan Form Menu
                this.Hide();
                formMenu.Show();
            }
            // Kasus 3: Username atau Password Salah
            else
            {
                MessageBox.Show("Username atau Password salah. Silakan coba lagi.", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // Bersihkan TextBox Password dan fokuskan kembali ke Username
                txtpassword.Clear();
                txtusername.Focus();
            }
        }
    }
}