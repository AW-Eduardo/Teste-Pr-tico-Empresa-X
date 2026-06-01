namespace SISTEMA_EMPRESA_X.Forms
{
    partial class frmRelatorios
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRelatorios));
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblSistemadeGestao = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblEmpresaX = new System.Windows.Forms.Label();
            this.lblRelatorios = new System.Windows.Forms.Label();
            this.btnRelatorioClientes = new System.Windows.Forms.Button();
            this.btnRelatorioVendas = new System.Windows.Forms.Button();
            this.lblClientes = new System.Windows.Forms.Label();
            this.btnProdutos = new System.Windows.Forms.Button();
            this.lblVendas = new System.Windows.Forms.Label();
            this.lblProdutos = new System.Windows.Forms.Label();
            this.dgvRelatorios = new System.Windows.Forms.DataGridView();
            this.btnGerarRelatorio = new System.Windows.Forms.Button();
            this.lblGerarRelatorio = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRelatorios)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightGray;
            this.panel1.Controls.Add(this.lblSistemadeGestao);
            this.panel1.Controls.Add(this.lblEmpresaX);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1036, 75);
            this.panel1.TabIndex = 24;
            // 
            // lblSistemadeGestao
            // 
            this.lblSistemadeGestao.AutoSize = true;
            this.lblSistemadeGestao.Font = new System.Drawing.Font("Calibri", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.lblSistemadeGestao.Location = new System.Drawing.Point(444, 45);
            this.lblSistemadeGestao.Name = "lblSistemadeGestao";
            this.lblSistemadeGestao.Size = new System.Drawing.Size(154, 23);
            this.lblSistemadeGestao.TabIndex = 1;
            this.lblSistemadeGestao.Text = "Sistema de Gestão";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(92, 75);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // lblEmpresaX
            // 
            this.lblEmpresaX.AutoSize = true;
            this.lblEmpresaX.Font = new System.Drawing.Font("Calibri", 35.25F, System.Drawing.FontStyle.Italic);
            this.lblEmpresaX.Location = new System.Drawing.Point(424, -4);
            this.lblEmpresaX.Name = "lblEmpresaX";
            this.lblEmpresaX.Size = new System.Drawing.Size(224, 58);
            this.lblEmpresaX.TabIndex = 0;
            this.lblEmpresaX.Text = "Empresa X";
            // 
            // lblRelatorios
            // 
            this.lblRelatorios.AutoSize = true;
            this.lblRelatorios.Font = new System.Drawing.Font("Calibri", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRelatorios.Location = new System.Drawing.Point(12, 95);
            this.lblRelatorios.Name = "lblRelatorios";
            this.lblRelatorios.Size = new System.Drawing.Size(176, 45);
            this.lblRelatorios.TabIndex = 52;
            this.lblRelatorios.Text = "Relatórios";
            // 
            // btnRelatorioClientes
            // 
            this.btnRelatorioClientes.BackColor = System.Drawing.Color.Transparent;
            this.btnRelatorioClientes.FlatAppearance.BorderSize = 0;
            this.btnRelatorioClientes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRelatorioClientes.Image = ((System.Drawing.Image)(resources.GetObject("btnRelatorioClientes.Image")));
            this.btnRelatorioClientes.Location = new System.Drawing.Point(48, 202);
            this.btnRelatorioClientes.Name = "btnRelatorioClientes";
            this.btnRelatorioClientes.Size = new System.Drawing.Size(148, 122);
            this.btnRelatorioClientes.TabIndex = 53;
            this.btnRelatorioClientes.UseVisualStyleBackColor = false;
            this.btnRelatorioClientes.Click += new System.EventHandler(this.btnRelatorioClientes_Click);
            // 
            // btnRelatorioVendas
            // 
            this.btnRelatorioVendas.BackColor = System.Drawing.Color.Transparent;
            this.btnRelatorioVendas.FlatAppearance.BorderSize = 0;
            this.btnRelatorioVendas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRelatorioVendas.Image = ((System.Drawing.Image)(resources.GetObject("btnRelatorioVendas.Image")));
            this.btnRelatorioVendas.Location = new System.Drawing.Point(819, 202);
            this.btnRelatorioVendas.Name = "btnRelatorioVendas";
            this.btnRelatorioVendas.Size = new System.Drawing.Size(143, 129);
            this.btnRelatorioVendas.TabIndex = 54;
            this.btnRelatorioVendas.UseVisualStyleBackColor = false;
            this.btnRelatorioVendas.Click += new System.EventHandler(this.btnRelatorioVendas_Click);
            // 
            // lblClientes
            // 
            this.lblClientes.AutoSize = true;
            this.lblClientes.BackColor = System.Drawing.Color.Transparent;
            this.lblClientes.Font = new System.Drawing.Font("Calibri", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClientes.Location = new System.Drawing.Point(68, 158);
            this.lblClientes.Name = "lblClientes";
            this.lblClientes.Size = new System.Drawing.Size(112, 36);
            this.lblClientes.TabIndex = 55;
            this.lblClientes.Text = "Clientes";
            // 
            // btnProdutos
            // 
            this.btnProdutos.BackColor = System.Drawing.Color.Transparent;
            this.btnProdutos.FlatAppearance.BorderSize = 0;
            this.btnProdutos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProdutos.Image = ((System.Drawing.Image)(resources.GetObject("btnProdutos.Image")));
            this.btnProdutos.Location = new System.Drawing.Point(459, 209);
            this.btnProdutos.Name = "btnProdutos";
            this.btnProdutos.Size = new System.Drawing.Size(124, 131);
            this.btnProdutos.TabIndex = 56;
            this.btnProdutos.UseVisualStyleBackColor = false;
            this.btnProdutos.Click += new System.EventHandler(this.btnProdutos_Click);
            // 
            // lblVendas
            // 
            this.lblVendas.AutoSize = true;
            this.lblVendas.BackColor = System.Drawing.Color.Transparent;
            this.lblVendas.Font = new System.Drawing.Font("Calibri", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVendas.Location = new System.Drawing.Point(842, 158);
            this.lblVendas.Name = "lblVendas";
            this.lblVendas.Size = new System.Drawing.Size(104, 36);
            this.lblVendas.TabIndex = 57;
            this.lblVendas.Text = "Vendas";
            // 
            // lblProdutos
            // 
            this.lblProdutos.AutoSize = true;
            this.lblProdutos.BackColor = System.Drawing.Color.Transparent;
            this.lblProdutos.Font = new System.Drawing.Font("Calibri", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProdutos.Location = new System.Drawing.Point(387, 158);
            this.lblProdutos.Name = "lblProdutos";
            this.lblProdutos.Size = new System.Drawing.Size(258, 36);
            this.lblProdutos.TabIndex = 58;
            this.lblProdutos.Text = " Produtos / Estoque";
            // 
            // dgvRelatorios
            // 
            this.dgvRelatorios.AllowUserToAddRows = false;
            this.dgvRelatorios.AllowUserToDeleteRows = false;
            this.dgvRelatorios.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRelatorios.BackgroundColor = System.Drawing.SystemColors.ActiveBorder;
            this.dgvRelatorios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRelatorios.Location = new System.Drawing.Point(0, 346);
            this.dgvRelatorios.MultiSelect = false;
            this.dgvRelatorios.Name = "dgvRelatorios";
            this.dgvRelatorios.ReadOnly = true;
            this.dgvRelatorios.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRelatorios.Size = new System.Drawing.Size(1018, 182);
            this.dgvRelatorios.TabIndex = 59;
            // 
            // btnGerarRelatorio
            // 
            this.btnGerarRelatorio.BackColor = System.Drawing.Color.Transparent;
            this.btnGerarRelatorio.FlatAppearance.BorderSize = 2;
            this.btnGerarRelatorio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGerarRelatorio.Image = ((System.Drawing.Image)(resources.GetObject("btnGerarRelatorio.Image")));
            this.btnGerarRelatorio.Location = new System.Drawing.Point(926, 534);
            this.btnGerarRelatorio.Name = "btnGerarRelatorio";
            this.btnGerarRelatorio.Size = new System.Drawing.Size(80, 62);
            this.btnGerarRelatorio.TabIndex = 60;
            this.btnGerarRelatorio.UseVisualStyleBackColor = false;
            this.btnGerarRelatorio.Click += new System.EventHandler(this.btnGerarRelatorio_Click);
            // 
            // lblGerarRelatorio
            // 
            this.lblGerarRelatorio.AutoSize = true;
            this.lblGerarRelatorio.BackColor = System.Drawing.Color.Transparent;
            this.lblGerarRelatorio.Font = new System.Drawing.Font("Calibri", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGerarRelatorio.Location = new System.Drawing.Point(721, 548);
            this.lblGerarRelatorio.Name = "lblGerarRelatorio";
            this.lblGerarRelatorio.Size = new System.Drawing.Size(199, 36);
            this.lblGerarRelatorio.TabIndex = 61;
            this.lblGerarRelatorio.Text = "Gerar Relatório";
            // 
            // frmRelatorios
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1018, 602);
            this.Controls.Add(this.lblGerarRelatorio);
            this.Controls.Add(this.btnGerarRelatorio);
            this.Controls.Add(this.dgvRelatorios);
            this.Controls.Add(this.lblProdutos);
            this.Controls.Add(this.lblVendas);
            this.Controls.Add(this.btnProdutos);
            this.Controls.Add(this.lblClientes);
            this.Controls.Add(this.btnRelatorioVendas);
            this.Controls.Add(this.btnRelatorioClientes);
            this.Controls.Add(this.lblRelatorios);
            this.Controls.Add(this.panel1);
            this.Name = "frmRelatorios";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Relatórios";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRelatorios)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblSistemadeGestao;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblEmpresaX;
        private System.Windows.Forms.Label lblRelatorios;
        private System.Windows.Forms.Button btnRelatorioClientes;
        private System.Windows.Forms.Button btnRelatorioVendas;
        private System.Windows.Forms.Label lblClientes;
        private System.Windows.Forms.Button btnProdutos;
        private System.Windows.Forms.Label lblVendas;
        private System.Windows.Forms.Label lblProdutos;
        private System.Windows.Forms.DataGridView dgvRelatorios;
        private System.Windows.Forms.Button btnGerarRelatorio;
        private System.Windows.Forms.Label lblGerarRelatorio;
    }
}