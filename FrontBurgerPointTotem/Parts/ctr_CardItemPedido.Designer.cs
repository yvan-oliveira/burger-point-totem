namespace FrontBurgerPointTotem.Parts
{
    partial class ctr_CardItemPedido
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
            lbl_NomeProduto = new Label();
            lbl_Subtotal = new Label();
            lbl_DetalhesQuantidade = new Label();
            btn_Menos = new Button();
            btn_Remover = new Button();
            btn_Mais = new Button();
            panel1 = new Panel();
            SuspendLayout();
            // 
            // lbl_NomeProduto
            // 
            lbl_NomeProduto.AutoSize = true;
            lbl_NomeProduto.Font = new Font("Arial Rounded MT Bold", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_NomeProduto.Location = new Point(2, 23);
            lbl_NomeProduto.Margin = new Padding(4, 0, 4, 0);
            lbl_NomeProduto.Name = "lbl_NomeProduto";
            lbl_NomeProduto.Size = new Size(101, 12);
            lbl_NomeProduto.TabIndex = 0;
            lbl_NomeProduto.Text = "Nome do Produto";
            // 
            // lbl_Subtotal
            // 
            lbl_Subtotal.AutoSize = true;
            lbl_Subtotal.Font = new Font("Arial Rounded MT Bold", 10.25F);
            lbl_Subtotal.Location = new Point(246, 19);
            lbl_Subtotal.Margin = new Padding(4, 0, 4, 0);
            lbl_Subtotal.Name = "lbl_Subtotal";
            lbl_Subtotal.Size = new Size(35, 16);
            lbl_Subtotal.TabIndex = 1;
            lbl_Subtotal.Text = "0,00";
            lbl_Subtotal.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbl_DetalhesQuantidade
            // 
            lbl_DetalhesQuantidade.AutoSize = true;
            lbl_DetalhesQuantidade.Location = new Point(2, 42);
            lbl_DetalhesQuantidade.Margin = new Padding(4, 0, 4, 0);
            lbl_DetalhesQuantidade.Name = "lbl_DetalhesQuantidade";
            lbl_DetalhesQuantidade.Size = new Size(76, 15);
            lbl_DetalhesQuantidade.TabIndex = 2;
            lbl_DetalhesQuantidade.Text = "16 × R$ 24,90";
            // 
            // btn_Menos
            // 
            btn_Menos.Font = new Font("Microsoft Sans Serif", 11.25F);
            btn_Menos.Location = new Point(2, 60);
            btn_Menos.Margin = new Padding(4, 3, 4, 3);
            btn_Menos.Name = "btn_Menos";
            btn_Menos.Size = new Size(33, 27);
            btn_Menos.TabIndex = 3;
            btn_Menos.Text = "−";
            btn_Menos.UseVisualStyleBackColor = true;
            btn_Menos.Click += btn_Menos_Click;
            // 
            // btn_Remover
            // 
            btn_Remover.Font = new Font("Microsoft Sans Serif", 11.25F);
            btn_Remover.Location = new Point(86, 60);
            btn_Remover.Margin = new Padding(4, 3, 4, 3);
            btn_Remover.Name = "btn_Remover";
            btn_Remover.Size = new Size(33, 27);
            btn_Remover.TabIndex = 4;
            btn_Remover.Text = "×";
            btn_Remover.UseVisualStyleBackColor = true;
            btn_Remover.Click += btn_Remover_Click;
            // 
            // btn_Mais
            // 
            btn_Mais.Font = new Font("Microsoft Sans Serif", 11.25F);
            btn_Mais.Location = new Point(43, 60);
            btn_Mais.Margin = new Padding(4, 3, 4, 3);
            btn_Mais.Name = "btn_Mais";
            btn_Mais.Size = new Size(33, 27);
            btn_Mais.TabIndex = 5;
            btn_Mais.Text = "+";
            btn_Mais.UseVisualStyleBackColor = true;
            btn_Mais.Click += btn_Mais_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(237, 240, 244);
            panel1.Location = new Point(9, 91);
            panel1.Margin = new Padding(4, 3, 4, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(330, 1);
            panel1.TabIndex = 6;
            // 
            // ctr_CardItemPedido
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(panel1);
            Controls.Add(btn_Mais);
            Controls.Add(btn_Remover);
            Controls.Add(btn_Menos);
            Controls.Add(lbl_DetalhesQuantidade);
            Controls.Add(lbl_Subtotal);
            Controls.Add(lbl_NomeProduto);
            Margin = new Padding(0);
            Name = "ctr_CardItemPedido";
            Size = new Size(306, 100);
            Load += ctr_CardItemPedido_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_NomeProduto;
        private System.Windows.Forms.Label lbl_Subtotal;
        private System.Windows.Forms.Label lbl_DetalhesQuantidade;
        private System.Windows.Forms.Button btn_Menos;
        private System.Windows.Forms.Button btn_Remover;
        private System.Windows.Forms.Button btn_Mais;
        private System.Windows.Forms.Panel panel1;
    }
}
