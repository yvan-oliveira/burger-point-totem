namespace FrontBurgerPointTotem.Parts
{
    partial class ctr_CardProduto
    {
        /// <summary> 
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Designer de Componentes

        /// <summary> 
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            pic_ImagemProduto = new PictureBox();
            lbl_Nome = new Label();
            lbl_Descricao = new Label();
            lbl_Preco = new Label();
            nud_Quantidade = new NumericUpDown();
            btn_Adicionar = new BotaoArredondado();
            ((System.ComponentModel.ISupportInitialize)pic_ImagemProduto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nud_Quantidade).BeginInit();
            SuspendLayout();
            // 
            // pic_ImagemProduto
            // 
            pic_ImagemProduto.Location = new Point(-1, -1);
            pic_ImagemProduto.Margin = new Padding(4, 3, 4, 3);
            pic_ImagemProduto.Name = "pic_ImagemProduto";
            pic_ImagemProduto.Size = new Size(234, 103);
            pic_ImagemProduto.SizeMode = PictureBoxSizeMode.Zoom;
            pic_ImagemProduto.TabIndex = 0;
            pic_ImagemProduto.TabStop = false;
            // 
            // lbl_Nome
            // 
            lbl_Nome.AutoSize = true;
            lbl_Nome.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lbl_Nome.Location = new Point(15, 105);
            lbl_Nome.Margin = new Padding(4, 0, 4, 0);
            lbl_Nome.Name = "lbl_Nome";
            lbl_Nome.Size = new Size(135, 20);
            lbl_Nome.TabIndex = 1;
            lbl_Nome.Text = "Nome do Produto";
            // 
            // lbl_Descricao
            // 
            lbl_Descricao.Font = new Font("Segoe UI", 9F);
            lbl_Descricao.ForeColor = Color.DimGray;
            lbl_Descricao.Location = new Point(15, 130);
            lbl_Descricao.Margin = new Padding(4, 0, 4, 0);
            lbl_Descricao.Name = "lbl_Descricao";
            lbl_Descricao.Size = new Size(195, 35);
            lbl_Descricao.TabIndex = 2;
            lbl_Descricao.Text = "Descrição detalhada dos ingredientes do produto.";
            // 
            // lbl_Preco
            // 
            lbl_Preco.AutoSize = true;
            lbl_Preco.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lbl_Preco.ForeColor = Color.Black;
            lbl_Preco.Location = new Point(15, 175);
            lbl_Preco.Margin = new Padding(4, 0, 4, 0);
            lbl_Preco.Name = "lbl_Preco";
            lbl_Preco.Size = new Size(64, 21);
            lbl_Preco.TabIndex = 3;
            lbl_Preco.Text = "R$ 0,00";
            // 
            // nud_Quantidade
            // 
            nud_Quantidade.Font = new Font("Segoe UI", 10F);
            nud_Quantidade.Location = new Point(15, 211);
            nud_Quantidade.Margin = new Padding(4, 3, 4, 3);
            nud_Quantidade.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            nud_Quantidade.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nud_Quantidade.Name = "nud_Quantidade";
            nud_Quantidade.Size = new Size(42, 25);
            nud_Quantidade.TabIndex = 4;
            nud_Quantidade.TextAlign = HorizontalAlignment.Center;
            nud_Quantidade.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btn_Adicionar
            // 
            btn_Adicionar.BackColor = Color.FromArgb(235, 161, 52);
            btn_Adicionar.FlatAppearance.BorderSize = 0;
            btn_Adicionar.FlatStyle = FlatStyle.Flat;
            btn_Adicionar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btn_Adicionar.ForeColor = Color.Black;
            btn_Adicionar.Location = new Point(65, 209);
            btn_Adicionar.Margin = new Padding(4, 3, 4, 3);
            btn_Adicionar.Name = "btn_Adicionar";
            btn_Adicionar.Size = new Size(145, 29);
            btn_Adicionar.TabIndex = 5;
            btn_Adicionar.Text = "Adicionar";
            btn_Adicionar.UseVisualStyleBackColor = false;
            btn_Adicionar.Click += btn_Adicionar_Click;
            // 
            // ctr_CardProduto
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(btn_Adicionar);
            Controls.Add(nud_Quantidade);
            Controls.Add(lbl_Preco);
            Controls.Add(lbl_Descricao);
            Controls.Add(lbl_Nome);
            Controls.Add(pic_ImagemProduto);
            Margin = new Padding(4, 3, 4, 3);
            Name = "ctr_CardProduto";
            Size = new Size(226, 256);
            Paint += ctr_CardProduto_Paint;
            ((System.ComponentModel.ISupportInitialize)pic_ImagemProduto).EndInit();
            ((System.ComponentModel.ISupportInitialize)nud_Quantidade).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pic_ImagemProduto;
        private System.Windows.Forms.Label lbl_Nome;
        private System.Windows.Forms.Label lbl_Descricao;
        private System.Windows.Forms.Label lbl_Preco;
        private BotaoArredondado btn_Adicionar;
        private System.Windows.Forms.NumericUpDown nud_Quantidade;
    }
}
