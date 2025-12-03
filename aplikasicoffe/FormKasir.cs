using System;
using System.Windows.Forms;

namespace aplikasicoffe
{
    public partial class FormKasir : Form
    {
        public FormKasir()
        {
            InitializeComponent();

            // Pastikan handler terpasang ke tombol yang ada di Designer
            // (Designer punya nama btnprosesbtnproses)
            this.btnprosesbtnproses.Click += btnproses_Click;
        }

        // ================================
        // LOAD FORM → ISI MENU
        // ================================
        private void FormKasir_Load(object sender, EventArgs e)
        {
            // --- Isi menu makanan ---
            cbmmakan.Items.Clear();
            cbmmakan.Items.AddRange(new string[]
            {
                "Chicken Katsu",
                "Beef Teriyaki Rice",
                "Chicken Wings",
                "French Fries",
                "Roti Bakar Coklat"
            });

            // --- Isi menu minuman ---
            cbmminum.Items.Clear();
            cbmminum.Items.AddRange(new string[]
            {
                "Cappuccino",
                "Latte",
                "Hazelnut Latte",
                "Thai Tea",
                "Matcha Latte",
                "Lemon Tea",
                "Mineral Water"
            });

            cbmmakan.SelectedIndex = 0;
            cbmminum.SelectedIndex = 0;

            nummakan.Value = 1;
            numminum.Value = 1;

            txttotal.ReadOnly = true;
            txtkembali.ReadOnly = true;
        }

        // ================================
        // HARGA MAKANAN
        // ================================
        private int GetHargaMakanan(string menu)
        {
            switch (menu)
            {
                case "Chicken Katsu": return 22000;
                case "Beef Teriyaki Rice": return 28000;
                case "Chicken Wings": return 20000;
                case "French Fries": return 15000;
                case "Roti Bakar Coklat": return 15000;
            }
            return 0;
        }

        // ================================
        // HARGA MINUMAN
        // ================================
        private int GetHargaMinuman(string menu)
        {
            switch (menu)
            {
              
                case "Latte": return 24000;
                case "Thai Tea": return 20000;
                case "Matcha Latte": return 24000;
                case "Lemon Tea": return 15000;
                case "Mineral Water": return 8000;
            }
            return 0;
        }

        // ================================ 
        // TOMBOL PROSES
        // ================================
        private void btnproses_Click(object sender, EventArgs e)
        {
            // Pastikan SelectedItem tidak null (jaga supaya tidak crash)
            if (cbmmakan.SelectedItem == null || cbmminum.SelectedItem == null)
            {
                MessageBox.Show("Pilih makanan dan minuman terlebih dahulu.", "Warning");
                return;
            }

            string makanan = cbmmakan.SelectedItem.ToString();
            string minuman = cbmminum.SelectedItem.ToString();

            int jumlahMakan = (int)nummakan.Value;
            int jumlahMinum = (int)numminum.Value;

            int hargaMakan = GetHargaMakanan(makanan);
            int hargaMinum = GetHargaMinuman(minuman);

            // --- Hitung Total ---
            int total = (hargaMakan * jumlahMakan) + (hargaMinum * jumlahMinum);
            txttotal.Text = total.ToString();

            if (string.IsNullOrWhiteSpace(txtbayar.Text))
            {
                MessageBox.Show("Masukkan nominal pembayaran!", "Warning");
                return;
            }

            // safe parse
            if (!int.TryParse(txtbayar.Text.Replace(".", "").Replace(",", ""), out int bayar))
            {
                MessageBox.Show("Nominal bayar harus angka.", "Warning");
                return;
            }

            // --- Hitung Kembalian ---
            int kembali = bayar - total;
            txtkembali.Text = kembali.ToString();
        }
    }
}
