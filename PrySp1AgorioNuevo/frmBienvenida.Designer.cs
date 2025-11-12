namespace PrySp1AgorioNuevo
{
    partial class frmBienvenida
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBienvenida));
            lblBienvenidos = new Label();
            lblSintepart = new Label();
            SuspendLayout();
            // 
            // lblBienvenidos
            // 
            lblBienvenidos.AutoSize = true;
            lblBienvenidos.BackColor = Color.White;
            lblBienvenidos.BorderStyle = BorderStyle.Fixed3D;
            lblBienvenidos.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBienvenidos.ForeColor = Color.Black;
            lblBienvenidos.Location = new Point(112, 61);
            lblBienvenidos.Name = "lblBienvenidos";
            lblBienvenidos.Size = new Size(262, 62);
            lblBienvenidos.TabIndex = 0;
            lblBienvenidos.Text = "Bienvenidos";
            // 
            // lblSintepart
            // 
            lblSintepart.AutoSize = true;
            lblSintepart.BackColor = Color.Red;
            lblSintepart.BorderStyle = BorderStyle.Fixed3D;
            lblSintepart.Font = new Font("Segoe UI", 36F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSintepart.ForeColor = Color.White;
            lblSintepart.Location = new Point(56, 166);
            lblSintepart.Name = "lblSintepart";
            lblSintepart.Size = new Size(388, 83);
            lblSintepart.TabIndex = 1;
            lblSintepart.Text = "Sintepart SRL";
            // 
            // frmBienvenida
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gainsboro;
            ClientSize = new Size(500, 303);
            Controls.Add(lblSintepart);
            Controls.Add(lblBienvenidos);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmBienvenida";
            Text = "frmBienvenida";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBienvenidos;
        private Label lblSintepart;
    }
}