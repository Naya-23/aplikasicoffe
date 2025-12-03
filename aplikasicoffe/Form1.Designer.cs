namespace aplikasicoffe
{
    partial class Form1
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
            this.pnlkedua = new System.Windows.Forms.Panel();
            this.btnsebelumnya = new System.Windows.Forms.Button();
            this.btnproses = new System.Windows.Forms.Button();
            this.lbluangkembalian = new System.Windows.Forms.Label();
            this.lbluangditeriman = new System.Windows.Forms.Label();
            this.txtkembalian = new System.Windows.Forms.TextBox();
            this.txtuang = new System.Windows.Forms.TextBox();
            this.lbltotalbayar = new System.Windows.Forms.Label();
            this.lblpembayaran = new System.Windows.Forms.Label();
            this.pnlkedua.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlkedua
            // 
            this.pnlkedua.BackColor = System.Drawing.Color.SeaShell;
            this.pnlkedua.Controls.Add(this.btnsebelumnya);
            this.pnlkedua.Controls.Add(this.btnproses);
            this.pnlkedua.Controls.Add(this.lbluangkembalian);
            this.pnlkedua.Controls.Add(this.lbluangditeriman);
            this.pnlkedua.Controls.Add(this.txtkembalian);
            this.pnlkedua.Controls.Add(this.txtuang);
            this.pnlkedua.Controls.Add(this.lbltotalbayar);
            this.pnlkedua.Location = new System.Drawing.Point(2, 81);
            this.pnlkedua.Name = "pnlkedua";
            this.pnlkedua.Size = new System.Drawing.Size(797, 321);
            this.pnlkedua.TabIndex = 0;
            // 
            // btnsebelumnya
            // 
            this.btnsebelumnya.Font = new System.Drawing.Font("Noto Sans SC Medium", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsebelumnya.Location = new System.Drawing.Point(482, 264);
            this.btnsebelumnya.Name = "btnsebelumnya";
            this.btnsebelumnya.Size = new System.Drawing.Size(132, 32);
            this.btnsebelumnya.TabIndex = 6;
            this.btnsebelumnya.Text = "Sebelumnya";
            this.btnsebelumnya.UseVisualStyleBackColor = true;
            // 
            // btnproses
            // 
            this.btnproses.Font = new System.Drawing.Font("Noto Sans SC Medium", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnproses.Location = new System.Drawing.Point(633, 264);
            this.btnproses.Name = "btnproses";
            this.btnproses.Size = new System.Drawing.Size(112, 32);
            this.btnproses.TabIndex = 5;
            this.btnproses.Text = "Proses";
            this.btnproses.UseVisualStyleBackColor = true;
            // 
            // lbluangkembalian
            // 
            this.lbluangkembalian.AutoSize = true;
            this.lbluangkembalian.Font = new System.Drawing.Font("Noto Sans SC Medium", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbluangkembalian.Location = new System.Drawing.Point(57, 185);
            this.lbluangkembalian.Name = "lbluangkembalian";
            this.lbluangkembalian.Size = new System.Drawing.Size(185, 29);
            this.lbluangkembalian.TabIndex = 4;
            this.lbluangkembalian.Text = "UANG KEMBALIAN";
            // 
            // lbluangditeriman
            // 
            this.lbluangditeriman.AutoSize = true;
            this.lbluangditeriman.Font = new System.Drawing.Font("Noto Sans SC Medium", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbluangditeriman.Location = new System.Drawing.Point(57, 133);
            this.lbluangditeriman.Name = "lbluangditeriman";
            this.lbluangditeriman.Size = new System.Drawing.Size(166, 29);
            this.lbluangditeriman.TabIndex = 3;
            this.lbluangditeriman.Text = "UANG DITERIMA";
            this.lbluangditeriman.Click += new System.EventHandler(this.lbluangditeriman_Click);
            // 
            // txtkembalian
            // 
            this.txtkembalian.Location = new System.Drawing.Point(258, 185);
            this.txtkembalian.Name = "txtkembalian";
            this.txtkembalian.Size = new System.Drawing.Size(200, 26);
            this.txtkembalian.TabIndex = 2;
            // 
            // txtuang
            // 
            this.txtuang.Location = new System.Drawing.Point(258, 133);
            this.txtuang.Name = "txtuang";
            this.txtuang.Size = new System.Drawing.Size(200, 26);
            this.txtuang.TabIndex = 1;
            // 
            // lbltotalbayar
            // 
            this.lbltotalbayar.AutoSize = true;
            this.lbltotalbayar.Font = new System.Drawing.Font("Noto Serif TC Black", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltotalbayar.Location = new System.Drawing.Point(55, 36);
            this.lbltotalbayar.Name = "lbltotalbayar";
            this.lbltotalbayar.Size = new System.Drawing.Size(502, 40);
            this.lbltotalbayar.TabIndex = 0;
            this.lbltotalbayar.Text = " TOTAL PEMBAYARAN : Rp 72.000";
            // 
            // lblpembayaran
            // 
            this.lblpembayaran.AutoSize = true;
            this.lblpembayaran.Font = new System.Drawing.Font("Bell MT", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblpembayaran.ForeColor = System.Drawing.Color.SeaShell;
            this.lblpembayaran.Location = new System.Drawing.Point(308, 21);
            this.lblpembayaran.Name = "lblpembayaran";
            this.lblpembayaran.Size = new System.Drawing.Size(216, 33);
            this.lblpembayaran.TabIndex = 2;
            this.lblpembayaran.Text = "PEMBAYARAN";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SaddleBrown;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblpembayaran);
            this.Controls.Add(this.pnlkedua);
            this.Name = "Form1";
            this.Text = "Form1";
            this.pnlkedua.ResumeLayout(false);
            this.pnlkedua.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlkedua;
        private System.Windows.Forms.Label lblpembayaran;
        private System.Windows.Forms.Label lbltotalbayar;
        private System.Windows.Forms.TextBox txtuang;
        private System.Windows.Forms.TextBox txtkembalian;
        private System.Windows.Forms.Label lbluangkembalian;
        private System.Windows.Forms.Label lbluangditeriman;
        private System.Windows.Forms.Button btnproses;
        private System.Windows.Forms.Button btnsebelumnya;
    }
}