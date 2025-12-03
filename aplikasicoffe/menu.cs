using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace aplikasicoffe
{
    public partial class menu : Form
    {
        public class ItemPesanan
        {
            public string NamaItem { get; set; }
            public int HargaSatuan { get; set; }
            public int Jumlah { get; set; }
            public int SubTotal => HargaSatuan * Jumlah;
        }

        // List global untuk menampung semua pesanan yang di-ADD
        private List<ItemPesanan> DaftarPesanan = new List<ItemPesanan>();
        public menu()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void menu_Load(object sender, EventArgs e)
        {

        }

        private void txb1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnadd1_Click(object sender, EventArgs e)
        {

        }

        private void btnadd10_Click(object sender, EventArgs e)
        {

        }

        private void btnadd2_Click(object sender, EventArgs e)
        {

        }

        private void btnadd9_Click(object sender, EventArgs e)
        {

        }

        private void btnAddChickenKatsu_Click(object sender, EventArgs e)
        {

        }

        private void btnAddBeefTeriyaki_Click(object sender, EventArgs e)
        {

        }

        private void btnAddChickenWings_Click(object sender, EventArgs e)
        {

        }

        private void btnAddFrenchFries_Click(object sender, EventArgs e)
        {

        }

        private void btnAddRotiBakar_Click(object sender, EventArgs e)
        {

        }

        private void btnAddLatte_Click(object sender, EventArgs e)
        {

        }

        private void btnAddThaiTea_Click(object sender, EventArgs e)
        {

        }

        private void btnAddMatchaLatte_Click(object sender, EventArgs e)
        {

        }

        private void btnAddLemonTea_Click(object sender, EventArgs e)
        {

        }

        private void btnAddMineralWater_Click(object sender, EventArgs e)
        {

        }

        private void btnProsesPembayaran_Click(object sender, EventArgs e)
        {

        }
    }
}
