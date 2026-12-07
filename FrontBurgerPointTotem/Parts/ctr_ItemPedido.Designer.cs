namespace FrontBurgerPointTotem.Parts
{
    partial class ctr_ItemPedido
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
            this.lbl_NomeProduto = new System.Windows.Forms.Label();
            this.lbl_Subtotal = new System.Windows.Forms.Label();
            this.lbl_DetalhesQuantidade = new System.Windows.Forms.Label();
            this.btn_Menos = new System.Windows.Forms.Button();
            this.btn_Remover = new System.Windows.Forms.Button();
            this.btn_Mais = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // lbl_NomeProduto
            // 
            this.lbl_NomeProduto.AutoSize = true;
            this.lbl_NomeProduto.Font = new System.Drawing.Font("Arial Rounded MT Bold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_NomeProduto.Location = new System.Drawing.Point(2, 20);
            this.lbl_NomeProduto.Name = "lbl_NomeProduto";
            this.lbl_NomeProduto.Size = new System.Drawing.Size(101, 12);
            this.lbl_NomeProduto.TabIndex = 0;
            this.lbl_NomeProduto.Text = "Nome do Produto";
            // 
            // lbl_Subtotal
            // 
            this.lbl_Subtotal.AutoSize = true;
            this.lbl_Subtotal.Font = new System.Drawing.Font("Arial Rounded MT Bold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Subtotal.Location = new System.Drawing.Point(232, 20);
            this.lbl_Subtotal.Name = "lbl_Subtotal";
            this.lbl_Subtotal.Size = new System.Drawing.Size(29, 12);
            this.lbl_Subtotal.TabIndex = 1;
            this.lbl_Subtotal.Text = "0,00";
            // 
            // lbl_DetalhesQuantidade
            // 
            this.lbl_DetalhesQuantidade.AutoSize = true;
            this.lbl_DetalhesQuantidade.Location = new System.Drawing.Point(2, 36);
            this.lbl_DetalhesQuantidade.Name = "lbl_DetalhesQuantidade";
            this.lbl_DetalhesQuantidade.Size = new System.Drawing.Size(75, 13);
            this.lbl_DetalhesQuantidade.TabIndex = 2;
            this.lbl_DetalhesQuantidade.Text = "16 × R$ 24,90";
            // 
            // btn_Menos
            // 
            this.btn_Menos.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.btn_Menos.Location = new System.Drawing.Point(2, 52);
            this.btn_Menos.Name = "btn_Menos";
            this.btn_Menos.Size = new System.Drawing.Size(28, 23);
            this.btn_Menos.TabIndex = 3;
            this.btn_Menos.Text = "−";
            this.btn_Menos.UseVisualStyleBackColor = true;
            // 
            // btn_Remover
            // 
            this.btn_Remover.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.btn_Remover.Location = new System.Drawing.Point(74, 52);
            this.btn_Remover.Name = "btn_Remover";
            this.btn_Remover.Size = new System.Drawing.Size(28, 23);
            this.btn_Remover.TabIndex = 4;
            this.btn_Remover.Text = "×";
            this.btn_Remover.UseVisualStyleBackColor = true;
            // 
            // btn_Mais
            // 
            this.btn_Mais.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.btn_Mais.Location = new System.Drawing.Point(37, 52);
            this.btn_Mais.Name = "btn_Mais";
            this.btn_Mais.Size = new System.Drawing.Size(28, 23);
            this.btn_Mais.TabIndex = 5;
            this.btn_Mais.Text = "+";
            this.btn_Mais.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(240)))), ((int)(((byte)(244)))));
            this.panel1.Location = new System.Drawing.Point(6, 79);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(275, 1);
            this.panel1.TabIndex = 6;
            // 
            // ctr_ItemPedido
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btn_Mais);
            this.Controls.Add(this.btn_Remover);
            this.Controls.Add(this.btn_Menos);
            this.Controls.Add(this.lbl_DetalhesQuantidade);
            this.Controls.Add(this.lbl_Subtotal);
            this.Controls.Add(this.lbl_NomeProduto);
            this.Margin = new System.Windows.Forms.Padding(0);
            this.Name = "ctr_ItemPedido";
            this.Size = new System.Drawing.Size(290, 87);
            this.Load += new System.EventHandler(this.ctr_ItemPedido_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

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
