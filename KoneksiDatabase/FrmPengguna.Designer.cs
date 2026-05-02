namespace KoneksiDatabase
{
    partial class FrmPengguna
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
            this.crystalReport11 = new KoneksiDatabase.CrystalReport1();
            this.CrystalReport12 = new KoneksiDatabase.CrystalReport1();
            this.SuspendLayout();
            // 
            // FrmPengguna
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1423, 548);
            this.Name = "FrmPengguna";
            this.Text = "FrmPengguna";
            this.Load += new System.EventHandler(this.FrmPengguna_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private CrystalReport1 crystalReport11;
        private CrystalReport1 CrystalReport12;
    }
}