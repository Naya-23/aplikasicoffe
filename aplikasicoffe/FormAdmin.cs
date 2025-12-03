using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace aplikasicoffe
{
    public partial class FormAdmin : Form
    {
        // --- DEKLARASI WARNA UNTUK KONSISTENSI TEMA ---

        // Warna Cokelat Tua (Active State)
        private Color activeColor = ColorTranslator.FromHtml("#4B3621");
        // Warna Krem Hangat (Normal State)
        private Color normalColor = ColorTranslator.FromHtml("#C9B59C");
        // Warna Teks Normal (Hitam/Cokelat Gelap)
        private Color normalTextColor = Color.Black;

        public FormAdmin()
        {
            InitializeComponent();
        }

        // --- METHOD UNTUK MENGATUR STATUS TOMBOL AKTIF ---
        private void SetActiveButton(Button activeButton)
        {
            // 1. Reset semua tombol navigasi ke warna normal
            btndasboard.BackColor = normalColor;
            btnmenu.BackColor = normalColor;
            btnpesen.BackColor = normalColor;
            btnbayar.BackColor = normalColor;

            btndasboard.ForeColor = normalTextColor;
            btnmenu.ForeColor = normalTextColor;
            btnpesen.ForeColor = normalTextColor;
            btnbayar.ForeColor = normalTextColor;

            // 2. Set tombol yang sedang aktif ke warna cokelat tua (Active Color)
            activeButton.BackColor = activeColor;
            activeButton.ForeColor = Color.White; // Teks Putih agar kontras di atas cokelat tua

            // TODO: Tambahkan kode untuk mengganti konten di area dashboard (misalnya, menampilkan UserControl)
        }

        // --- EVENT: FORM DIBUKA (LOAD) ---
        private void FormAdmin_Load(object sender, EventArgs e)
        {
            // Set Dashboard sebagai tombol yang pertama kali aktif
            SetActiveButton(btndasboard);

            // Panggil fungsi pembaruan data
            UpdateDynamicData();
        }

        // --- METHOD UNTUK MEMPERBARUI DATA DINAMIS (Tanggal & Statistik) ---
        private void UpdateDynamicData()
        {
            // Atur Culture Info ke Indonesia untuk format Hari, Bulan, dan Mata Uang
            CultureInfo idCulture = new CultureInfo("id-ID");

            // 1. SET TANGGAL & HARI DINAMIS
            lblhari.Text = DateTime.Now.ToString("dddd", idCulture); // Contoh: Selasa
            lbltanggal.Text = DateTime.Now.ToString("dd MMMM yyyy", idCulture); // Contoh: 02 Desember 2025

            // 2. SIMULASI DATA STATISTIK (Ganti dengan koneksi Database sebenarnya)
            decimal totalPenjualanHariIni = 1850000.00m; // Contoh Nilai
            int totalMenuAktif = 32; // Contoh Nilai

            // Tampilkan Penjualan
            // lblUang adalah label untuk nilai uang (Rp 1.850.000)
            lbluang.Text = totalPenjualanHariIni.ToString("C0", idCulture);

            // Tampilkan Total Menu
            // lbl15 adalah label untuk nilai total menu (32)
            lbl15.Text = totalMenuAktif.ToString();
        }

        // --- EVENT CLICK: TOMBOL NAVIGASI ---
        private void btnDashboard_Click(object sender, EventArgs e)
        {
            SetActiveButton(btndasboard);
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnmenu);
        }

        private void btnPesen_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnpesen);
        }

        private void btnBayar_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnbayar);
        }

        // --- EVENT CLICK: LOGOUT ---
        private void btnLogout_Click(object sender, EventArgs e)
        {
            // 1. Konfirmasi kepada pengguna
            DialogResult result = MessageBox.Show("Apakah Anda yakin ingin Logout?", "Konfirmasi Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // 2. Sembunyikan Form Dashboard saat ini
                this.Hide();

                // 3. Tampilkan Form Login (asumsi nama form login Anda adalah FormLogin)
                // FormLogin loginForm = new FormLogin();
                // loginForm.Show();

                // Jika Anda belum membuat Form Login, Anda bisa menutup aplikasi:
                // Application.Exit(); 
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}