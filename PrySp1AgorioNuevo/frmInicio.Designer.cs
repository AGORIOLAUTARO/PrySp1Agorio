namespace PrySp1AgorioNuevo
{
    partial class frmInicio
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmInicio));
            lblUusario = new Label();
            lblContraseña = new Label();
            lblModulo = new Label();
            btnCancelar = new Button();
            btnAceptar = new Button();
            txtUsuario = new TextBox();
            txtContraseña = new TextBox();
            cmbModulo = new ComboBox();
            SuspendLayout();
            // 
            // lblUusario
            // 
            lblUusario.AutoSize = true;
            lblUusario.BackColor = Color.Transparent;
            lblUusario.Font = new Font("Arial", 10.2F, FontStyle.Bold);
            lblUusario.Location = new Point(39, 37);
            lblUusario.Name = "lblUusario";
            lblUusario.Size = new Size(70, 19);
            lblUusario.TabIndex = 0;
            lblUusario.Text = "Usuario";
            // 
            // lblContraseña
            // 
            lblContraseña.AutoSize = true;
            lblContraseña.BackColor = Color.Transparent;
            lblContraseña.Font = new Font("Arial", 10.2F, FontStyle.Bold);
            lblContraseña.Location = new Point(15, 91);
            lblContraseña.Name = "lblContraseña";
            lblContraseña.Size = new Size(100, 19);
            lblContraseña.TabIndex = 1;
            lblContraseña.Text = "Contraseña";
            // 
            // lblModulo
            // 
            lblModulo.AutoSize = true;
            lblModulo.BackColor = Color.Transparent;
            lblModulo.Font = new Font("Arial", 10.2F, FontStyle.Bold);
            lblModulo.Location = new Point(37, 143);
            lblModulo.Name = "lblModulo";
            lblModulo.Size = new Size(66, 19);
            lblModulo.TabIndex = 2;
            lblModulo.Text = "Modulo";
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = SystemColors.ActiveCaption;
            btnCancelar.Font = new Font("Arial Narrow", 10.2F, FontStyle.Bold);
            btnCancelar.Location = new Point(15, 203);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(96, 35);
            btnCancelar.TabIndex = 3;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            // 
            // btnAceptar
            // 
            btnAceptar.BackColor = SystemColors.ActiveCaption;
            btnAceptar.Enabled = false;
            btnAceptar.Font = new Font("Arial Narrow", 10.2F, FontStyle.Bold);
            btnAceptar.Location = new Point(142, 203);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(103, 35);
            btnAceptar.TabIndex = 4;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = false;
            btnAceptar.Click += btnAceptar_Click_1;
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(120, 34);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(125, 27);
            txtUsuario.TabIndex = 5;
            txtUsuario.TextChanged += txtUsuario_TextChanged;
            // 
            // txtContraseña
            // 
            txtContraseña.Enabled = false;
            txtContraseña.Location = new Point(120, 84);
            txtContraseña.Name = "txtContraseña";
            txtContraseña.PasswordChar = '#';
            txtContraseña.Size = new Size(125, 27);
            txtContraseña.TabIndex = 6;
            txtContraseña.TextChanged += txtContraseña_TextChanged;
            // 
            // cmbModulo
            // 
            cmbModulo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbModulo.Enabled = false;
            cmbModulo.FormattingEnabled = true;
            cmbModulo.Items.AddRange(new object[] { "ADM", "SIST", "COM", "VTA" });
            cmbModulo.Location = new Point(120, 135);
            cmbModulo.Name = "cmbModulo";
            cmbModulo.Size = new Size(125, 28);
            cmbModulo.TabIndex = 7;
            cmbModulo.SelectedIndexChanged += cmbModulo_SelectedIndexChanged;
            cmbModulo.TextChanged += cmbModulo_SelectedIndexChanged;
            // 
            // frmInicio
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(264, 287);
            Controls.Add(cmbModulo);
            Controls.Add(txtContraseña);
            Controls.Add(txtUsuario);
            Controls.Add(btnAceptar);
            Controls.Add(btnCancelar);
            Controls.Add(lblModulo);
            Controls.Add(lblContraseña);
            Controls.Add(lblUusario);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmInicio";
            Text = "frmInicio";
            Load += frmInicio_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblUusario;
        private Label lblContraseña;
        private Label lblModulo;
        private Button btnCancelar;
        private Button btnAceptar;
        private TextBox txtUsuario;
        private TextBox txtContraseña;
        private ComboBox cmbModulo;
    }
}
