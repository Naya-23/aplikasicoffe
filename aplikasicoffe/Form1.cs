using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
// Penting: Agar ItemPesanan bisa diakses dari Form menu
using static aplikasicoffe.menu;

namespace aplikasicoffe
{
    public partial class Form1 : Form
    {
        private List<ItemPesanan> PesananSaatIni;
        private int GrandTotal = 0;

        // 1. KONSTRUKTOR BARU: Menerima data pesanan
        public Form1(List<ItemPesanan> daftarPesanan)
        {
            InitializeComponent();
            this.PesananSaatIni = daftarPesanan;

            HitungDanTampilkanTotal();

            // Hubungkan event TextChanged untuk menghitung kembalian secara real-time
            // Menggunakan ID yang Anda berikan: txtuang
            txtuang.TextChanged += txtuang_TextChanged;
        }

        // Konstruktor default (jika diperlukan oleh designer)
        public Form1()
        {
            InitializeComponent();
        }

        private void HitungDanTampilkanTotal()
        {
            // Hitung total dari daftar pesanan yang diterima
            GrandTotal = PesananSaatIni != null ? PesananSaatIni.Sum(item => item.SubTotal) : 0;

            // Menggunakan ID yang Anda berikan: lbltotalbayar
            lbltotalbayar.Text = $"Rp {GrandTotal.ToString("N0")}"; // Hanya menampilkan nilai total

            // Inisialisasi Kembalian
            // Menggunakan ID yang Anda berikan: lbluangkembalian
            lbluangkembalian.Text = "Rp 0";
        }

        // 2. FUNGSI MENGHITUNG KEMBALIAN (Aktif saat TextBox txtuang berubah)
        private void txtuang_TextChanged(object sender, EventArgs e)
        {
            // Menghapus titik atau koma (jika ada) dan mencoba parsing ke integer
            string input = txtuang.Text.Replace(".", "").Replace(",", "");

            if (int.TryParse(input, out int uangDiterima))
            {
                int kembalian = uangDiterima - GrandTotal;

                // Menggunakan ID yang Anda berikan: lbluangkembalian
                lbluangkembalian.Text = kembalian >= 0 ?
                                       $"Rp {kembalian.ToString("N0")}" :
                                       "UANG KURANG!";
            }
            else if (string.IsNullOrEmpty(txtuang.Text))
            {
                // Jika input kosong, kembalian menjadi Rp 0
                lbluangkembalian.Text = "Rp 0";
            }
            else
            {
                // Jika input tidak valid (misal: huruf)
                lbluangkembalian.Text = "Input Salah";
            }
        }

        // 3. EVENT HANDLER TOMBOL PROSES (btnproses)
        private void btnproses_Click(object sender, EventArgs e)
        {
            string input = txtuang.Text.Replace(".", "").Replace(",", "");

            if (int.TryParse(input, out int uangDiterima))
            {
                int kembalian = uangDiterima - GrandTotal;

                if (kembalian >= 0)
                {
                    // Transaksi berhasil: Tampilkan Struk
                    string strukText = BuatStrukText();
                    MessageBox.Show(strukText, "STRUK PEMBAYARAN", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Tutup form dan beri tahu form menu bahwa transaksi sukses
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Uang yang diterima kurang! Silakan cek kembali.", "Error Pembayaran", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Masukkan jumlah uang yang diterima dengan benar (angka).", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // 4. FUNGSI PEMBUAT STRUK
        private string BuatStrukText()
        {
            StringBuilder struk = new StringBuilder();
            struk.AppendLine("========================================");
            struk.AppendLine("           KEDAI APLIKASICOFFE          ");
            struk.AppendLine("========================================");
            struk.AppendLine($"Tanggal: {DateTime.Now.ToString("dd-MM-yyyy HH:mm")}");
            struk.AppendLine("----------------------------------------");

            // Detail item pesanan
            foreach (var item in PesananSaatIni)
            {
                string detail = $"{item.NamaItem.PadRight(20)} {item.Jumlah} x {item.HargaSatuan.ToString("N0").PadLeft(6)} = {item.SubTotal.ToString("N0").PadLeft(8)}";
                struk.AppendLine(detail);
            }

            struk.AppendLine("----------------------------------------");
            struk.AppendLine($"TOTAL HARGA:".PadRight(25) + GrandTotal.ToString("N0").PadLeft(12));

            int uangDiterima = int.Parse(txtuang.Text.Replace(".", "").Replace(",", ""));
            int kembalian = uangDiterima - GrandTotal;

            struk.AppendLine($"TUNAI:".PadRight(25) + uangDiterima.ToString("N0").PadLeft(12));
            struk.AppendLine($"KEMBALIAN:".PadRight(25) + kembalian.ToString("N0").PadLeft(12));
            struk.AppendLine("========================================");
            struk.AppendLine("          TERIMA KASIH TELAH BERKUNJUNG! ");
            struk.AppendLine("========================================");

            return struk.ToString();
        }

        // 5. EVENT HANDLER TOMBOL SEBELUMNYA (btnsebelumnya)
        private void btnsebelumnya_Click(object sender, EventArgs e)
        {
            // Tombol ini akan menutup form pembayaran tanpa memproses transaksi
            this.Close();
        }

        // Event handler bawaan designer (dibiarkan kosong atau dihapus jika tidak terpakai)
        private void lbluangditeriman_Click(object sender, EventArgs e) { }

        // Tambahan: Pastikan Anda menghapus/memperbaiki event handler bawaan Form1.Designer.cs
        // agar tidak bentrok dengan konstruktor (public Form1(List<ItemPesanan> daftarPesanan)).
        // Jika ada error di Form1.Designer.cs, ganti konstruktor yang lama dengan yang baru.
    }
}