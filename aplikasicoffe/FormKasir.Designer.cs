namespace aplikasicoffe
{
    partial class FormKasir
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.numminum = new System.Windows.Forms.NumericUpDown();
            this.nummakan = new System.Windows.Forms.NumericUpDown();
            this.lblpilihminum = new System.Windows.Forms.Label();
            this.lblpilihmakan = new System.Windows.Forms.Label();
            this.cbmminum = new System.Windows.Forms.ComboBox();
            this.cbmmakan = new System.Windows.Forms.ComboBox();
            this.btnprosesbtnproses = new System.Windows.Forms.Button();
            this.btnsebelumnya = new System.Windows.Forms.Button();
            this.lbltotal = new System.Windows.Forms.Label();
            this.lblbayar = new System.Windows.Forms.Label();
            this.lblkembalian = new System.Windows.Forms.Label();
            this.txttotal = new System.Windows.Forms.TextBox();
            this.txtbayar = new System.Windows.Forms.TextBox();
            this.txtkembali = new System.Windows.Forms.TextBox();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numminum)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nummakan)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Mongolian Baiti", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.SeaShell;
            this.label1.Location = new System.Drawing.Point(376, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(203, 30);
            this.label1.TabIndex = 0;
            this.label1.Text = "Transaksi Kasir";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Mongolian Baiti", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 164);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(0, 24);
            this.label2.TabIndex = 2;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.numminum);
            this.groupBox1.Controls.Add(this.nummakan);
            this.groupBox1.Controls.Add(this.lblpilihminum);
            this.groupBox1.Controls.Add(this.lblpilihmakan);
            this.groupBox1.Controls.Add(this.cbmminum);
            this.groupBox1.Controls.Add(this.cbmmakan);
            this.groupBox1.Font = new System.Drawing.Font("Noto Sans TC Medium", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(18, 106);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(494, 209);
            this.groupBox1.TabIndex = 9;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Menu ";
            // 
            // numminum
            // 
            this.numminum.Location = new System.Drawing.Point(421, 136);
            this.numminum.Name = "numminum";
            this.numminum.Size = new System.Drawing.Size(51, 34);
            this.numminum.TabIndex = 5;
            // 
            // nummakan
            // 
            this.nummakan.Location = new System.Drawing.Point(421, 64);
            this.nummakan.Name = "nummakan";
            this.nummakan.Size = new System.Drawing.Size(51, 34);
            this.nummakan.TabIndex = 4;
            // 
            // lblpilihminum
            // 
            this.lblpilihminum.AutoSize = true;
            this.lblpilihminum.Location = new System.Drawing.Point(27, 144);
            this.lblpilihminum.Name = "lblpilihminum";
            this.lblpilihminum.Size = new System.Drawing.Size(135, 26);
            this.lblpilihminum.TabIndex = 3;
            this.lblpilihminum.Text = "pilih minuman";
            // 
            // lblpilihmakan
            // 
            this.lblpilihmakan.AutoSize = true;
            this.lblpilihmakan.Location = new System.Drawing.Point(27, 62);
            this.lblpilihmakan.Name = "lblpilihmakan";
            this.lblpilihmakan.Size = new System.Drawing.Size(136, 26);
            this.lblpilihmakan.TabIndex = 2;
            this.lblpilihmakan.Text = "pilih makanan ";
            // 
            // cbmminum
            // 
            this.cbmminum.FormattingEnabled = true;
            this.cbmminum.Location = new System.Drawing.Point(161, 136);
            this.cbmminum.Name = "cbmminum";
            this.cbmminum.Size = new System.Drawing.Size(215, 34);
            this.cbmminum.TabIndex = 1;
            // 
            // cbmmakan
            // 
            this.cbmmakan.FormattingEnabled = true;
            this.cbmmakan.Items.AddRange(new object[] {
            "Chicken Katsu - 22.000",
            "Beef Teriyaki Rice - 28.000",
            "Chicken Wings - 20.000",
            "French Fries - 15.000",
            "Roti Bakar Coklat - 15.000",
            ""});
            this.cbmmakan.Location = new System.Drawing.Point(161, 63);
            this.cbmmakan.Name = "cbmmakan";
            this.cbmmakan.Size = new System.Drawing.Size(215, 34);
            this.cbmmakan.TabIndex = 0;
            // 
            // btnprosesbtnproses
            // 
            this.btnprosesbtnproses.Font = new System.Drawing.Font("Noto Sans TC Medium", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnprosesbtnproses.Location = new System.Drawing.Point(667, 386);
            this.btnprosesbtnproses.Name = "btnprosesbtnproses";
            this.btnprosesbtnproses.Size = new System.Drawing.Size(125, 38);
            this.btnprosesbtnproses.TabIndex = 10;
            this.btnprosesbtnproses.Text = "Proses";
            this.btnprosesbtnproses.UseVisualStyleBackColor = true;
            // 
            // btnsebelumnya
            // 
            this.btnsebelumnya.Font = new System.Drawing.Font("Noto Sans TC Medium", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsebelumnya.Location = new System.Drawing.Point(468, 386);
            this.btnsebelumnya.Name = "btnsebelumnya";
            this.btnsebelumnya.Size = new System.Drawing.Size(125, 38);
            this.btnsebelumnya.TabIndex = 11;
            this.btnsebelumnya.Text = "Sebelumnya ";
            this.btnsebelumnya.UseVisualStyleBackColor = true;
            // 
            // lbltotal
            // 
            this.lbltotal.AutoSize = true;
            this.lbltotal.Font = new System.Drawing.Font("Noto Sans TC Medium", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltotal.Location = new System.Drawing.Point(545, 158);
            this.lbltotal.Name = "lbltotal";
            this.lbltotal.Size = new System.Drawing.Size(49, 24);
            this.lbltotal.TabIndex = 14;
            this.lbltotal.Text = "Total";
            // 
            // lblbayar
            // 
            this.lblbayar.AutoSize = true;
            this.lblbayar.Font = new System.Drawing.Font("Noto Sans TC Medium", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblbayar.Location = new System.Drawing.Point(545, 214);
            this.lblbayar.Name = "lblbayar";
            this.lblbayar.Size = new System.Drawing.Size(54, 24);
            this.lblbayar.TabIndex = 15;
            this.lblbayar.Text = "bayar";
            // 
            // lblkembalian
            // 
            this.lblkembalian.AutoSize = true;
            this.lblkembalian.Font = new System.Drawing.Font("Noto Sans TC Medium", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblkembalian.Location = new System.Drawing.Point(545, 269);
            this.lblkembalian.Name = "lblkembalian";
            this.lblkembalian.Size = new System.Drawing.Size(72, 24);
            this.lblkembalian.TabIndex = 16;
            this.lblkembalian.Text = "kembali";
            // 
            // txttotal
            // 
            this.txttotal.Location = new System.Drawing.Point(628, 152);
            this.txttotal.Name = "txttotal";
            this.txttotal.Size = new System.Drawing.Size(174, 26);
            this.txttotal.TabIndex = 17;
            // 
            // txtbayar
            // 
            this.txtbayar.Location = new System.Drawing.Point(628, 211);
            this.txtbayar.Name = "txtbayar";
            this.txtbayar.Size = new System.Drawing.Size(174, 26);
            this.txtbayar.TabIndex = 18;
            // 
            // txtkembali
            // 
            this.txtkembali.Location = new System.Drawing.Point(628, 263);
            this.txtkembali.Name = "txtkembali";
            this.txtkembali.Size = new System.Drawing.Size(174, 26);
            this.txtkembali.TabIndex = 19;
            // 
            // FormKasir
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SaddleBrown;
            this.ClientSize = new System.Drawing.Size(863, 483);
            this.Controls.Add(this.txtkembali);
            this.Controls.Add(this.txtbayar);
            this.Controls.Add(this.txttotal);
            this.Controls.Add(this.lblkembalian);
            this.Controls.Add(this.lblbayar);
            this.Controls.Add(this.lbltotal);
            this.Controls.Add(this.btnsebelumnya);
            this.Controls.Add(this.btnprosesbtnproses);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "FormKasir";
            this.Text = "    b";
            this.Load += new System.EventHandler(this.FormKasir_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numminum)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nummakan)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox cbmmakan;
        private System.Windows.Forms.Label lblpilihmakan;
        private System.Windows.Forms.ComboBox cbmminum;
        private System.Windows.Forms.Label lblpilihminum;
        private System.Windows.Forms.NumericUpDown numminum;
        private System.Windows.Forms.NumericUpDown nummakan;
        private System.Windows.Forms.Button btnprosesbtnproses;
        private System.Windows.Forms.Button btnsebelumnya;
        private System.Windows.Forms.Label lbltotal;
        private System.Windows.Forms.Label lblbayar;
        private System.Windows.Forms.Label lblkembalian;
        private System.Windows.Forms.TextBox txttotal;
        private System.Windows.Forms.TextBox txtbayar;
        private System.Windows.Forms.TextBox txtkembali;
    }
}