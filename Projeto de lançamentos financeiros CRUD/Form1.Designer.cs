namespace Projeto_de_lançamentos_financeiros_CRUD
{
    partial class Form1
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
            lblValor = new Label();
            txbValor = new TextBox();
            lblDescricao = new Label();
            txbdescricao = new TextBox();
            lblData = new Label();
            dtpData = new DateTimePicker();
            lblTipo = new Label();
            btncredito = new Button();
            btndebito = new Button();
            lblSaldo = new Label();
            dataGridView1 = new DataGridView();
            btnConsulta = new Button();
            lblFiltro = new Label();
            btnFiltro = new Button();
            cbFiltro = new ComboBox();
            btnExcluir = new Button();
            btnAlterar = new Button();
            label1 = new Label();
            txbID = new TextBox();
            btnFiltro2 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // lblValor
            // 
            lblValor.AutoSize = true;
            lblValor.Location = new Point(25, 42);
            lblValor.Name = "lblValor";
            lblValor.Size = new Size(36, 15);
            lblValor.TabIndex = 0;
            lblValor.Text = "Valor:";
            // 
            // txbValor
            // 
            txbValor.Location = new Point(92, 39);
            txbValor.Name = "txbValor";
            txbValor.Size = new Size(100, 23);
            txbValor.TabIndex = 1;
            // 
            // lblDescricao
            // 
            lblDescricao.AutoSize = true;
            lblDescricao.Location = new Point(25, 82);
            lblDescricao.Name = "lblDescricao";
            lblDescricao.Size = new Size(61, 15);
            lblDescricao.TabIndex = 2;
            lblDescricao.Text = "Descrição:";
            // 
            // txbdescricao
            // 
            txbdescricao.Location = new Point(92, 79);
            txbdescricao.Name = "txbdescricao";
            txbdescricao.Size = new Size(100, 23);
            txbdescricao.TabIndex = 3;
            // 
            // lblData
            // 
            lblData.AutoSize = true;
            lblData.Location = new Point(25, 127);
            lblData.Name = "lblData";
            lblData.Size = new Size(34, 15);
            lblData.TabIndex = 4;
            lblData.Text = "Data:";
            // 
            // dtpData
            // 
            dtpData.Location = new Point(92, 121);
            dtpData.Name = "dtpData";
            dtpData.Size = new Size(200, 23);
            dtpData.TabIndex = 5;
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Location = new Point(25, 188);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(34, 15);
            lblTipo.TabIndex = 6;
            lblTipo.Text = "Tipo:";
            // 
            // btncredito
            // 
            btncredito.Location = new Point(82, 185);
            btncredito.Name = "btncredito";
            btncredito.Size = new Size(75, 23);
            btncredito.TabIndex = 7;
            btncredito.Text = "Crédito +";
            btncredito.UseVisualStyleBackColor = true;
            btncredito.Click += btncredito_Click;
            // 
            // btndebito
            // 
            btndebito.Location = new Point(189, 185);
            btndebito.Name = "btndebito";
            btndebito.Size = new Size(75, 23);
            btndebito.TabIndex = 8;
            btndebito.Text = "Débito -";
            btndebito.UseVisualStyleBackColor = true;
            btndebito.Click += btndebito_Click;
            // 
            // lblSaldo
            // 
            lblSaldo.AutoSize = true;
            lblSaldo.Location = new Point(25, 267);
            lblSaldo.Name = "lblSaldo";
            lblSaldo.Size = new Size(70, 15);
            lblSaldo.TabIndex = 9;
            lblSaldo.Text = "Saldo Atual:";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(408, 39);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(368, 263);
            dataGridView1.TabIndex = 10;
            // 
            // btnConsulta
            // 
            btnConsulta.Location = new Point(654, 308);
            btnConsulta.Name = "btnConsulta";
            btnConsulta.Size = new Size(122, 23);
            btnConsulta.TabIndex = 11;
            btnConsulta.Text = "Consultar Saldo ";
            btnConsulta.UseVisualStyleBackColor = true;
            btnConsulta.Click += btnConsulta_Click;
            // 
            // lblFiltro
            // 
            lblFiltro.AutoSize = true;
            lblFiltro.Location = new Point(454, 16);
            lblFiltro.Name = "lblFiltro";
            lblFiltro.Size = new Size(37, 15);
            lblFiltro.TabIndex = 12;
            lblFiltro.Text = "Filtro:";
            // 
            // btnFiltro
            // 
            btnFiltro.Location = new Point(636, 12);
            btnFiltro.Name = "btnFiltro";
            btnFiltro.Size = new Size(75, 23);
            btnFiltro.TabIndex = 14;
            btnFiltro.Text = "Filtrar";
            btnFiltro.UseVisualStyleBackColor = true;
            btnFiltro.Click += btnFiltro_Click;
            // 
            // cbFiltro
            // 
            cbFiltro.FormattingEnabled = true;
            cbFiltro.Items.AddRange(new object[] { "Todos", "Crédito", "Débito" });
            cbFiltro.Location = new Point(497, 12);
            cbFiltro.Name = "cbFiltro";
            cbFiltro.Size = new Size(121, 23);
            cbFiltro.TabIndex = 15;
            // 
            // btnExcluir
            // 
            btnExcluir.Location = new Point(536, 395);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(75, 23);
            btnExcluir.TabIndex = 16;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = true;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // btnAlterar
            // 
            btnAlterar.Location = new Point(447, 395);
            btnAlterar.Name = "btnAlterar";
            btnAlterar.Size = new Size(75, 23);
            btnAlterar.TabIndex = 17;
            btnAlterar.Text = "Alterar";
            btnAlterar.UseVisualStyleBackColor = true;
            btnAlterar.Click += btnAlterar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(401, 357);
            label1.Name = "label1";
            label1.Size = new Size(90, 15);
            label1.TabIndex = 18;
            label1.Text = "Procurar por ID:";
            // 
            // txbID
            // 
            txbID.Location = new Point(497, 354);
            txbID.Name = "txbID";
            txbID.Size = new Size(100, 23);
            txbID.TabIndex = 19;
            // 
            // btnFiltro2
            // 
            btnFiltro2.Location = new Point(636, 354);
            btnFiltro2.Name = "btnFiltro2";
            btnFiltro2.Size = new Size(75, 23);
            btnFiltro2.TabIndex = 20;
            btnFiltro2.Text = "Filtrar";
            btnFiltro2.UseVisualStyleBackColor = true;
            btnFiltro2.Click += btnFiltro2_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnFiltro2);
            Controls.Add(txbID);
            Controls.Add(label1);
            Controls.Add(btnAlterar);
            Controls.Add(btnExcluir);
            Controls.Add(cbFiltro);
            Controls.Add(btnFiltro);
            Controls.Add(lblFiltro);
            Controls.Add(btnConsulta);
            Controls.Add(dataGridView1);
            Controls.Add(lblSaldo);
            Controls.Add(btndebito);
            Controls.Add(btncredito);
            Controls.Add(lblTipo);
            Controls.Add(dtpData);
            Controls.Add(lblData);
            Controls.Add(txbdescricao);
            Controls.Add(lblDescricao);
            Controls.Add(txbValor);
            Controls.Add(lblValor);
            Cursor = Cursors.IBeam;
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblValor;
        private TextBox txbValor;
        private Label lblDescricao;
        private TextBox txbdescricao;
        private Label lblData;
        private DateTimePicker dtpData;
        private Label lblTipo;
        private Button btncredito;
        private Button btndebito;
        private Label lblSaldo;
        private DataGridView dataGridView1;
        private Button btnConsulta;
        private Label lblFiltro;
        private Button btnFiltro;
        private ComboBox cbFiltro;
        private Button btnExcluir;
        private Button btnAlterar;
        private Label label1;
        private TextBox txbID;
        private Button btnFiltro2;
    }
}
