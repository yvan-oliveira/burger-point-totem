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
            this.pic_ImagemProduto = new System.Windows.Forms.PictureBox();
            this.lbl_Nome = new System.Windows.Forms.Label();
            this.lbl_Descricao = new System.Windows.Forms.Label();
            this.lbl_Preco = new System.Windows.Forms.Label();
            this.nud_Quantidade = new System.Windows.Forms.NumericUpDown();
            this.btn_Adicionar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ImagemProduto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Quantidade)).BeginInit();
            this.SuspendLayout();
            // 
            // pic_ImagemProduto
            // 
            this.pic_ImagemProduto.Location = new System.Drawing.Point(-1, -1);
            this.pic_ImagemProduto.Name = "pic_ImagemProduto";
            this.pic_ImagemProduto.Size = new System.Drawing.Size(201, 89);
            this.pic_ImagemProduto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pic_ImagemProduto.TabIndex = 0;
            this.pic_ImagemProduto.TabStop = false;
            // 
            // lbl_Nome
            // 
            this.lbl_Nome.AutoSize = true;
            this.lbl_Nome.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lbl_Nome.Location = new System.Drawing.Point(13, 91);
            this.lbl_Nome.Name = "lbl_Nome";
            this.lbl_Nome.Size = new System.Drawing.Size(135, 20);
            this.lbl_Nome.TabIndex = 1;
            this.lbl_Nome.Text = "Nome do Produto";
            // 
            // lbl_Descricao
            // 
            this.lbl_Descricao.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lbl_Descricao.ForeColor = System.Drawing.Color.DimGray;
            this.lbl_Descricao.Location = new System.Drawing.Point(13, 113);
            this.lbl_Descricao.Name = "lbl_Descricao";
            this.lbl_Descricao.Size = new System.Drawing.Size(167, 30);
            this.lbl_Descricao.TabIndex = 2;
            this.lbl_Descricao.Text = "Descrição detalhada dos ingredientes do produto.";
            // 
            // lbl_Preco
            // 
            this.lbl_Preco.AutoSize = true;
            this.lbl_Preco.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lbl_Preco.ForeColor = System.Drawing.Color.Black;
            this.lbl_Preco.Location = new System.Drawing.Point(13, 152);
            this.lbl_Preco.Name = "lbl_Preco";
            this.lbl_Preco.Size = new System.Drawing.Size(64, 21);
            this.lbl_Preco.TabIndex = 3;
            this.lbl_Preco.Text = "R$ 0,00";
            // 
            // nud_Quantidade
            // 
            this.nud_Quantidade.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nud_Quantidade.Location = new System.Drawing.Point(13, 190);
            this.nud_Quantidade.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nud_Quantidade.Name = "nud_Quantidade";
            this.nud_Quantidade.Size = new System.Drawing.Size(36, 25);
            this.nud_Quantidade.TabIndex = 4;
            this.nud_Quantidade.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nud_Quantidade.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btn_Adicionar
            // 
            this.btn_Adicionar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(161)))), ((int)(((byte)(52)))));
            this.btn_Adicionar.FlatAppearance.BorderSize = 0;
            this.btn_Adicionar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Adicionar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btn_Adicionar.ForeColor = System.Drawing.Color.Black;
            this.btn_Adicionar.Location = new System.Drawing.Point(56, 190);
            this.btn_Adicionar.Name = "btn_Adicionar";
            this.btn_Adicionar.Size = new System.Drawing.Size(124, 25);
            this.btn_Adicionar.TabIndex = 5;
            this.btn_Adicionar.Text = "Adicionar";
            this.btn_Adicionar.UseVisualStyleBackColor = false;
            // 
            // ctr_CardProduto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.btn_Adicionar);
            this.Controls.Add(this.nud_Quantidade);
            this.Controls.Add(this.lbl_Preco);
            this.Controls.Add(this.lbl_Descricao);
            this.Controls.Add(this.lbl_Nome);
            this.Controls.Add(this.pic_ImagemProduto);
            this.Name = "ctr_CardProduto";
            this.Size = new System.Drawing.Size(199, 220);
            ((System.ComponentModel.ISupportInitialize)(this.pic_ImagemProduto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Quantidade)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pic_ImagemProduto;
        private System.Windows.Forms.Label lbl_Nome;
        private System.Windows.Forms.Label lbl_Descricao;
        private System.Windows.Forms.Label lbl_Preco;
        private System.Windows.Forms.Button btn_Adicionar;
        private System.Windows.Forms.NumericUpDown nud_Quantidade;
    }
}
