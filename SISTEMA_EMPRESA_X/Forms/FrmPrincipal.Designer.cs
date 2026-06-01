namespace SISTEMA_EMPRESA_X.Forms
{
    partial class FrmPrincipal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPrincipal));
            this.panelLateral = new System.Windows.Forms.Panel();
            this.BtnProduto = new System.Windows.Forms.Button();
            this.BtnRelatorios = new System.Windows.Forms.Button();
            this.BtnClientes = new System.Windows.Forms.Button();
            this.BtnCaixa = new System.Windows.Forms.Button();
            this.BtnVendas = new System.Windows.Forms.Button();
            this.panelCanto = new System.Windows.Forms.Panel();
            this.PicLogo = new System.Windows.Forms.PictureBox();
            this.panelConteudo = new System.Windows.Forms.Panel();
            this.lblBoasVindas = new System.Windows.Forms.Label();
            this.picLogoCentral = new System.Windows.Forms.PictureBox();
            this.lblEmpresaX = new System.Windows.Forms.Label();
            this.lblDescricao = new System.Windows.Forms.Label();
            this.lblDescricao2 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panelLateral.SuspendLayout();
            this.panelCanto.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PicLogo)).BeginInit();
            this.panelConteudo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogoCentral)).BeginInit();
            this.SuspendLayout();
            // 
            // panelLateral
            // 
            this.panelLateral.BackColor = System.Drawing.Color.DarkSlateGray;
            this.panelLateral.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelLateral.Controls.Add(this.BtnProduto);
            this.panelLateral.Controls.Add(this.BtnRelatorios);
            this.panelLateral.Controls.Add(this.BtnClientes);
            this.panelLateral.Controls.Add(this.BtnCaixa);
            this.panelLateral.Controls.Add(this.BtnVendas);
            this.panelLateral.Controls.Add(this.panelCanto);
            this.panelLateral.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLateral.Location = new System.Drawing.Point(0, 0);
            this.panelLateral.Name = "panelLateral";
            this.panelLateral.Size = new System.Drawing.Size(91, 602);
            this.panelLateral.TabIndex = 1;
            // 
            // BtnProduto
            // 
            this.BtnProduto.BackColor = System.Drawing.Color.Transparent;
            this.BtnProduto.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.BtnProduto.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.BtnProduto.Location = new System.Drawing.Point(-6, 178);
            this.BtnProduto.Name = "BtnProduto";
            this.BtnProduto.Size = new System.Drawing.Size(95, 105);
            this.BtnProduto.TabIndex = 3;
            this.BtnProduto.Text = "Produtos";
            this.BtnProduto.UseVisualStyleBackColor = false;
            this.BtnProduto.Click += new System.EventHandler(this.BtnProduto_Click);
            // 
            // BtnRelatorios
            // 
            this.BtnRelatorios.BackColor = System.Drawing.Color.Transparent;
            this.BtnRelatorios.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.BtnRelatorios.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.BtnRelatorios.Location = new System.Drawing.Point(-1, 493);
            this.BtnRelatorios.Name = "BtnRelatorios";
            this.BtnRelatorios.Size = new System.Drawing.Size(95, 108);
            this.BtnRelatorios.TabIndex = 0;
            this.BtnRelatorios.Text = "Relatórios";
            this.BtnRelatorios.UseVisualStyleBackColor = false;
            this.BtnRelatorios.Click += new System.EventHandler(this.BtnRelatorios_Click);
            // 
            // BtnClientes
            // 
            this.BtnClientes.BackColor = System.Drawing.Color.Transparent;
            this.BtnClientes.FlatAppearance.BorderSize = 0;
            this.BtnClientes.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.BtnClientes.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.BtnClientes.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnClientes.Location = new System.Drawing.Point(-2, 74);
            this.BtnClientes.Name = "BtnClientes";
            this.BtnClientes.Size = new System.Drawing.Size(95, 105);
            this.BtnClientes.TabIndex = 2;
            this.BtnClientes.Text = "Clientes";
            this.BtnClientes.UseVisualStyleBackColor = false;
            this.BtnClientes.Click += new System.EventHandler(this.BtnClientes_Click);
            // 
            // BtnCaixa
            // 
            this.BtnCaixa.BackColor = System.Drawing.Color.Transparent;
            this.BtnCaixa.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.BtnCaixa.FlatAppearance.BorderSize = 0;
            this.BtnCaixa.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.BtnCaixa.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.BtnCaixa.Location = new System.Drawing.Point(-5, 388);
            this.BtnCaixa.Name = "BtnCaixa";
            this.BtnCaixa.Size = new System.Drawing.Size(95, 105);
            this.BtnCaixa.TabIndex = 6;
            this.BtnCaixa.Text = "Caixa";
            this.BtnCaixa.UseVisualStyleBackColor = false;
            this.BtnCaixa.Click += new System.EventHandler(this.BtnCaixa_Click);
            // 
            // BtnVendas
            // 
            this.BtnVendas.BackColor = System.Drawing.Color.Transparent;
            this.BtnVendas.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.BtnVendas.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.BtnVendas.Location = new System.Drawing.Point(-5, 283);
            this.BtnVendas.Name = "BtnVendas";
            this.BtnVendas.Size = new System.Drawing.Size(95, 105);
            this.BtnVendas.TabIndex = 5;
            this.BtnVendas.Text = "Vendas";
            this.BtnVendas.UseVisualStyleBackColor = false;
            this.BtnVendas.Click += new System.EventHandler(this.BtnVendas_Click);
            // 
            // panelCanto
            // 
            this.panelCanto.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.panelCanto.Controls.Add(this.PicLogo);
            this.panelCanto.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelCanto.ForeColor = System.Drawing.SystemColors.ButtonShadow;
            this.panelCanto.Location = new System.Drawing.Point(0, 0);
            this.panelCanto.Name = "panelCanto";
            this.panelCanto.Size = new System.Drawing.Size(89, 74);
            this.panelCanto.TabIndex = 1;
            this.panelCanto.Paint += new System.Windows.Forms.PaintEventHandler(this.panelCanto_Paint);
            // 
            // PicLogo
            // 
            this.PicLogo.Image = ((System.Drawing.Image)(resources.GetObject("PicLogo.Image")));
            this.PicLogo.Location = new System.Drawing.Point(-1, -1);
            this.PicLogo.Name = "PicLogo";
            this.PicLogo.Size = new System.Drawing.Size(91, 75);
            this.PicLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PicLogo.TabIndex = 0;
            this.PicLogo.TabStop = false;
            // 
            // panelConteudo
            // 
            this.panelConteudo.BackColor = System.Drawing.Color.Gainsboro;
            this.panelConteudo.Controls.Add(this.panel2);
            this.panelConteudo.Controls.Add(this.panel1);
            this.panelConteudo.Controls.Add(this.lblDescricao2);
            this.panelConteudo.Controls.Add(this.lblDescricao);
            this.panelConteudo.Controls.Add(this.lblEmpresaX);
            this.panelConteudo.Controls.Add(this.lblBoasVindas);
            this.panelConteudo.Controls.Add(this.picLogoCentral);
            this.panelConteudo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelConteudo.Location = new System.Drawing.Point(91, 0);
            this.panelConteudo.Name = "panelConteudo";
            this.panelConteudo.Size = new System.Drawing.Size(927, 602);
            this.panelConteudo.TabIndex = 2;
            this.panelConteudo.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // lblBoasVindas
            // 
            this.lblBoasVindas.AutoSize = true;
            this.lblBoasVindas.BackColor = System.Drawing.Color.Transparent;
            this.lblBoasVindas.Font = new System.Drawing.Font("Calibri", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBoasVindas.Location = new System.Drawing.Point(237, 239);
            this.lblBoasVindas.Name = "lblBoasVindas";
            this.lblBoasVindas.Size = new System.Drawing.Size(453, 39);
            this.lblBoasVindas.TabIndex = 0;
            this.lblBoasVindas.Text = "Bem-vindo ao Sistema de Gestão";
            this.lblBoasVindas.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblBoasVindas.Click += new System.EventHandler(this.LblSGX_Click);
            // 
            // picLogoCentral
            // 
            this.picLogoCentral.BackColor = System.Drawing.Color.Transparent;
            this.picLogoCentral.Image = ((System.Drawing.Image)(resources.GetObject("picLogoCentral.Image")));
            this.picLogoCentral.Location = new System.Drawing.Point(210, 3);
            this.picLogoCentral.Name = "picLogoCentral";
            this.picLogoCentral.Size = new System.Drawing.Size(478, 283);
            this.picLogoCentral.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogoCentral.TabIndex = 1;
            this.picLogoCentral.TabStop = false;
            // 
            // lblEmpresaX
            // 
            this.lblEmpresaX.AutoSize = true;
            this.lblEmpresaX.BackColor = System.Drawing.Color.Transparent;
            this.lblEmpresaX.Font = new System.Drawing.Font("Calibri", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmpresaX.Location = new System.Drawing.Point(397, 284);
            this.lblEmpresaX.Name = "lblEmpresaX";
            this.lblEmpresaX.Size = new System.Drawing.Size(130, 33);
            this.lblEmpresaX.TabIndex = 2;
            this.lblEmpresaX.Text = "Empresa X";
            this.lblEmpresaX.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDescricao
            // 
            this.lblDescricao.AutoSize = true;
            this.lblDescricao.BackColor = System.Drawing.Color.Transparent;
            this.lblDescricao.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescricao.ForeColor = System.Drawing.Color.DimGray;
            this.lblDescricao.Location = new System.Drawing.Point(205, 334);
            this.lblDescricao.Name = "lblDescricao";
            this.lblDescricao.Size = new System.Drawing.Size(510, 26);
            this.lblDescricao.TabIndex = 3;
            this.lblDescricao.Text = "Utilize o menu lateral para acessar os módulos do sistema";
            this.lblDescricao.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDescricao2
            // 
            this.lblDescricao2.AutoSize = true;
            this.lblDescricao2.BackColor = System.Drawing.Color.Transparent;
            this.lblDescricao2.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescricao2.ForeColor = System.Drawing.Color.DimGray;
            this.lblDescricao2.Location = new System.Drawing.Point(213, 372);
            this.lblDescricao2.Name = "lblDescricao2";
            this.lblDescricao2.Size = new System.Drawing.Size(502, 26);
            this.lblDescricao2.TabIndex = 4;
            this.lblDescricao2.Text = "e gerenciar clientes, produtos, vendas, caixa e relatórios.";
            this.lblDescricao2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DimGray;
            this.panel1.Location = new System.Drawing.Point(530, 303);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(160, 4);
            this.panel1.TabIndex = 5;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.DimGray;
            this.panel2.Location = new System.Drawing.Point(231, 303);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(160, 4);
            this.panel2.TabIndex = 6;
            // 
            // FrmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.ClientSize = new System.Drawing.Size(1018, 602);
            this.Controls.Add(this.panelConteudo);
            this.Controls.Add(this.panelLateral);
            this.Name = "FrmPrincipal";
            this.Text = "Sistema de Gestão Empresa X";
            this.Load += new System.EventHandler(this.FrmPrincipal_Load);
            this.panelLateral.ResumeLayout(false);
            this.panelCanto.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.PicLogo)).EndInit();
            this.panelConteudo.ResumeLayout(false);
            this.panelConteudo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogoCentral)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panelLateral;
        private System.Windows.Forms.Panel panelConteudo;
        private System.Windows.Forms.Panel panelCanto;
        private System.Windows.Forms.Button BtnClientes;
        private System.Windows.Forms.Button BtnProduto;
        private System.Windows.Forms.Button BtnCaixa;
        private System.Windows.Forms.Button BtnVendas;
        private System.Windows.Forms.Label lblBoasVindas;
        private System.Windows.Forms.PictureBox PicLogo;
        private System.Windows.Forms.Button BtnRelatorios;
        private System.Windows.Forms.PictureBox picLogoCentral;
        private System.Windows.Forms.Label lblEmpresaX;
        private System.Windows.Forms.Label lblDescricao;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblDescricao2;
        private System.Windows.Forms.Panel panel2;
    }
}