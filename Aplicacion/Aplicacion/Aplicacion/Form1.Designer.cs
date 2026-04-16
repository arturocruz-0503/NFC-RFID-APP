using System.Drawing;

namespace LectorNFC
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtHex = new System.Windows.Forms.TextBox();
            this.txtDec = new System.Windows.Forms.TextBox();
            this.txtBin = new System.Windows.Forms.TextBox();
            this.txtEntero = new System.Windows.Forms.TextBox();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.txtCorreo = new System.Windows.Forms.TextBox();
            this.txtCargo = new System.Windows.Forms.TextBox();
            this.cboGenero = new System.Windows.Forms.ComboBox();
            this.cboPuerto = new System.Windows.Forms.ComboBox();
            this.chkActivo = new System.Windows.Forms.CheckBox();
            this.picUsuario = new System.Windows.Forms.PictureBox();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnConectar = new System.Windows.Forms.Button();
            this.btnFoto = new System.Windows.Forms.Button();
            this.panelAcceso = new System.Windows.Forms.Panel();
            this.lblAcceso = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picUsuario)).BeginInit();
            this.panelAcceso.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtHex
            // 
            this.txtHex.Location = new System.Drawing.Point(15, 50);
            this.txtHex.Name = "txtHex";
            this.txtHex.ReadOnly = true;
            this.txtHex.Size = new System.Drawing.Size(230, 22);
            this.txtHex.TabIndex = 2;
            // 
            // txtDec
            // 
            this.txtDec.Location = new System.Drawing.Point(0, 0);
            this.txtDec.Name = "txtDec";
            this.txtDec.Size = new System.Drawing.Size(100, 22);
            this.txtDec.TabIndex = 0;
            // 
            // txtBin
            // 
            this.txtBin.Location = new System.Drawing.Point(0, 0);
            this.txtBin.Name = "txtBin";
            this.txtBin.Size = new System.Drawing.Size(100, 22);
            this.txtBin.TabIndex = 0;
            // 
            // txtEntero
            // 
            this.txtEntero.Location = new System.Drawing.Point(0, 0);
            this.txtEntero.Name = "txtEntero";
            this.txtEntero.Size = new System.Drawing.Size(100, 22);
            this.txtEntero.TabIndex = 0;
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(15, 80);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(230, 22);
            this.txtNombre.TabIndex = 3;
            // 
            // txtTelefono
            // 
            this.txtTelefono.Location = new System.Drawing.Point(15, 110);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(230, 22);
            this.txtTelefono.TabIndex = 4;
            // 
            // txtCorreo
            // 
            this.txtCorreo.Location = new System.Drawing.Point(15, 140);
            this.txtCorreo.Name = "txtCorreo";
            this.txtCorreo.Size = new System.Drawing.Size(230, 22);
            this.txtCorreo.TabIndex = 5;
            // 
            // txtCargo
            // 
            this.txtCargo.Location = new System.Drawing.Point(15, 170);
            this.txtCargo.Name = "txtCargo";
            this.txtCargo.Size = new System.Drawing.Size(230, 22);
            this.txtCargo.TabIndex = 6;
            // 
            // cboGenero
            // 
            this.cboGenero.Location = new System.Drawing.Point(0, 0);
            this.cboGenero.Name = "cboGenero";
            this.cboGenero.Size = new System.Drawing.Size(121, 24);
            this.cboGenero.TabIndex = 0;
            // 
            // cboPuerto
            // 
            this.cboPuerto.Location = new System.Drawing.Point(15, 15);
            this.cboPuerto.Name = "cboPuerto";
            this.cboPuerto.Size = new System.Drawing.Size(120, 24);
            this.cboPuerto.TabIndex = 0;
            // 
            // chkActivo
            // 
            this.chkActivo.Location = new System.Drawing.Point(15, 200);
            this.chkActivo.Name = "chkActivo";
            this.chkActivo.Size = new System.Drawing.Size(104, 24);
            this.chkActivo.TabIndex = 7;
            this.chkActivo.Text = "Acceso Activo";
            // 
            // picUsuario
            // 
            this.picUsuario.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.picUsuario.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picUsuario.Location = new System.Drawing.Point(260, 15);
            this.picUsuario.Name = "picUsuario";
            this.picUsuario.Size = new System.Drawing.Size(150, 150);
            this.picUsuario.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picUsuario.TabIndex = 8;
            this.picUsuario.TabStop = false;
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.BackColor = System.Drawing.Color.LightBlue;
            this.btnRegistrar.Location = new System.Drawing.Point(15, 230);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(395, 40);
            this.btnRegistrar.TabIndex = 10;
            this.btnRegistrar.Text = "REGISTRAR EN BASE DE DATOS";
            this.btnRegistrar.UseVisualStyleBackColor = false;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            // 
            // btnConectar
            // 
            this.btnConectar.Location = new System.Drawing.Point(145, 13);
            this.btnConectar.Name = "btnConectar";
            this.btnConectar.Size = new System.Drawing.Size(100, 25);
            this.btnConectar.TabIndex = 1;
            this.btnConectar.Text = "Conectar";
            this.btnConectar.Click += new System.EventHandler(this.btnConectar_Click);
            // 
            // btnFoto
            // 
            this.btnFoto.Location = new System.Drawing.Point(260, 175);
            this.btnFoto.Name = "btnFoto";
            this.btnFoto.Size = new System.Drawing.Size(150, 25);
            this.btnFoto.TabIndex = 9;
            this.btnFoto.Text = "Cargar Foto";
            this.btnFoto.Click += new System.EventHandler(this.btnCargarFoto_Click);
            // 
            // panelAcceso
            // 
            this.panelAcceso.BackColor = System.Drawing.Color.DarkGray;
            this.panelAcceso.Controls.Add(this.lblAcceso);
            this.panelAcceso.Location = new System.Drawing.Point(15, 285);
            this.panelAcceso.Name = "panelAcceso";
            this.panelAcceso.Size = new System.Drawing.Size(395, 60);
            this.panelAcceso.TabIndex = 11;
            // 
            // lblAcceso
            // 
            this.lblAcceso.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAcceso.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblAcceso.ForeColor = System.Drawing.Color.White;
            this.lblAcceso.Location = new System.Drawing.Point(0, 0);
            this.lblAcceso.Name = "lblAcceso";
            this.lblAcceso.Size = new System.Drawing.Size(395, 60);
            this.lblAcceso.TabIndex = 0;
            this.lblAcceso.Text = "ESPERANDO LECTURA...";
            this.lblAcceso.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(430, 360);
            this.Controls.Add(this.cboPuerto);
            this.Controls.Add(this.btnConectar);
            this.Controls.Add(this.txtHex);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.txtTelefono);
            this.Controls.Add(this.txtCorreo);
            this.Controls.Add(this.txtCargo);
            this.Controls.Add(this.chkActivo);
            this.Controls.Add(this.picUsuario);
            this.Controls.Add(this.btnFoto);
            this.Controls.Add(this.btnRegistrar);
            this.Controls.Add(this.panelAcceso);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Lector NFC - Sistema de Acceso";
            ((System.ComponentModel.ISupportInitialize)(this.picUsuario)).EndInit();
            this.panelAcceso.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        // Declaraciones de controles
        private System.Windows.Forms.TextBox txtHex, txtDec, txtBin, txtEntero, txtNombre, txtTelefono, txtCorreo, txtCargo;
        private System.Windows.Forms.ComboBox cboGenero, cboPuerto;
        private System.Windows.Forms.CheckBox chkActivo;
        private System.Windows.Forms.PictureBox picUsuario;
        private System.Windows.Forms.Button btnRegistrar, btnConectar, btnFoto;
        private System.Windows.Forms.Panel panelAcceso;
        private System.Windows.Forms.Label lblAcceso;
    }
}