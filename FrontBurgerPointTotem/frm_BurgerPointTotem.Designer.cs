using FrontBurgerPointTotem.Parts;

namespace FrontBurgerPointTotem
{
    partial class frm_BurgerPointTotem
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

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_BurgerPointTotem));
            flp_Produtos = new FlowLayoutPanel();
            pnl_Cabecalho = new Panel();
            pictureBox1 = new PictureBox();
            label5 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            label6 = new Label();
            label7 = new Label();
            panel2 = new Panel();
            pnl_TotalItens = new Panel();
            lbl_TotalItens = new Label();
            btn_ConfirmarPedido = new BotaoArredondado();
            lbl_ValorTotal = new Label();
            label9 = new Label();
            label8 = new Label();
            pnl_ItensPedidosVazio = new Panel();
            label11 = new Label();
            label10 = new Label();
            fpl_ItensPedidos = new FlowLayoutPanel();
            btn_FiltroTodos = new BotaoCategoria();
            btn_FiltroLanches = new BotaoCategoria();
            btn_FiltroAcompanhamentos = new BotaoCategoria();
            btn_FiltroBebidas = new BotaoCategoria();
            btn_FiltroSobremesas = new BotaoCategoria();
            pnl_Cabecalho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            pnl_TotalItens.SuspendLayout();
            pnl_ItensPedidosVazio.SuspendLayout();
            SuspendLayout();
            // 
            // flp_Produtos
            // 
            flp_Produtos.AutoScroll = true;
            flp_Produtos.Location = new Point(27, 234);
            flp_Produtos.Margin = new Padding(4, 3, 4, 3);
            flp_Produtos.Name = "flp_Produtos";
            flp_Produtos.Size = new Size(720, 509);
            flp_Produtos.TabIndex = 0;
            // 
            // pnl_Cabecalho
            // 
            pnl_Cabecalho.BackColor = Color.FromArgb(23, 32, 51);
            pnl_Cabecalho.Controls.Add(pictureBox1);
            pnl_Cabecalho.Controls.Add(label5);
            pnl_Cabecalho.Controls.Add(label3);
            pnl_Cabecalho.Controls.Add(label2);
            pnl_Cabecalho.Controls.Add(label1);
            pnl_Cabecalho.Dock = DockStyle.Top;
            pnl_Cabecalho.Location = new Point(0, 0);
            pnl_Cabecalho.Margin = new Padding(4, 3, 4, 3);
            pnl_Cabecalho.Name = "pnl_Cabecalho";
            pnl_Cabecalho.Size = new Size(1140, 115);
            pnl_Cabecalho.TabIndex = 1;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.ImagemLogo;
            pictureBox1.Location = new Point(34, 29);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(79, 71);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Arial Rounded MT Bold", 12.25F);
            label5.ForeColor = Color.White;
            label5.Location = new Point(120, 37);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(139, 20);
            label5.TabIndex = 4;
            label5.Text = "BURGER POINT";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(214, 222, 234);
            label3.Location = new Point(121, 74);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(160, 16);
            label3.TabIndex = 2;
            label3.Text = "Totem de autoatendimento";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(214, 222, 234);
            label2.Location = new Point(1031, 29);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(91, 16);
            label2.TabIndex = 1;
            label2.Text = "ETAPA 1 DE 2";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Rounded MT Bold", 10F);
            label1.ForeColor = Color.FromArgb(214, 222, 234);
            label1.Location = new Point(921, 61);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(201, 16);
            label1.TabIndex = 0;
            label1.Text = "ESCOLHA SEUS PRODUTOS";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Arial Rounded MT Bold", 18F);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(27, 127);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(215, 28);
            label6.TabIndex = 5;
            label6.Text = "Monte seu pedido";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Arial", 8.26F);
            label7.ForeColor = Color.FromArgb(92, 95, 98);
            label7.Location = new Point(27, 167);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(319, 15);
            label7.TabIndex = 5;
            label7.Text = "Selecione os produtos e informe a quantidade desejada.";
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(pnl_TotalItens);
            panel2.Controls.Add(btn_ConfirmarPedido);
            panel2.Controls.Add(lbl_ValorTotal);
            panel2.Controls.Add(label9);
            panel2.Controls.Add(label8);
            panel2.Controls.Add(pnl_ItensPedidosVazio);
            panel2.Controls.Add(fpl_ItensPedidos);
            panel2.Dock = DockStyle.Right;
            panel2.Location = new Point(778, 115);
            panel2.Margin = new Padding(4, 3, 4, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(362, 653);
            panel2.TabIndex = 6;
            // 
            // pnl_TotalItens
            // 
            pnl_TotalItens.BackColor = Color.FromArgb(238, 241, 245);
            pnl_TotalItens.Controls.Add(lbl_TotalItens);
            pnl_TotalItens.Location = new Point(286, 20);
            pnl_TotalItens.Name = "pnl_TotalItens";
            pnl_TotalItens.Size = new Size(61, 26);
            pnl_TotalItens.TabIndex = 16;
            pnl_TotalItens.Paint += pnl_TotalItens_Paint;
            // 
            // lbl_TotalItens
            // 
            lbl_TotalItens.AutoSize = true;
            lbl_TotalItens.Font = new Font("Arial", 9F, FontStyle.Bold);
            lbl_TotalItens.ForeColor = Color.FromArgb(23, 32, 88);
            lbl_TotalItens.Location = new Point(8, 5);
            lbl_TotalItens.Name = "lbl_TotalItens";
            lbl_TotalItens.Size = new Size(45, 15);
            lbl_TotalItens.TabIndex = 0;
            lbl_TotalItens.Text = "0 itens";
            // 
            // btn_ConfirmarPedido
            // 
            btn_ConfirmarPedido.BackColor = Color.FromArgb(27, 118, 80);
            btn_ConfirmarPedido.FlatStyle = FlatStyle.Flat;
            btn_ConfirmarPedido.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_ConfirmarPedido.ForeColor = Color.White;
            btn_ConfirmarPedido.Location = new Point(13, 485);
            btn_ConfirmarPedido.Margin = new Padding(4, 3, 4, 3);
            btn_ConfirmarPedido.Name = "btn_ConfirmarPedido";
            btn_ConfirmarPedido.Size = new Size(334, 46);
            btn_ConfirmarPedido.TabIndex = 14;
            btn_ConfirmarPedido.Text = "Confirmar pedido";
            btn_ConfirmarPedido.UseVisualStyleBackColor = false;
            btn_ConfirmarPedido.Click += btn_ConfirmarPedido_Click;
            // 
            // lbl_ValorTotal
            // 
            lbl_ValorTotal.Font = new Font("Arial Rounded MT Bold", 14F);
            lbl_ValorTotal.ForeColor = Color.Black;
            lbl_ValorTotal.Location = new Point(192, 442);
            lbl_ValorTotal.Margin = new Padding(4, 0, 4, 0);
            lbl_ValorTotal.Name = "lbl_ValorTotal";
            lbl_ValorTotal.Size = new Size(159, 25);
            lbl_ValorTotal.TabIndex = 13;
            lbl_ValorTotal.Text = "R$ 0,00";
            lbl_ValorTotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label9
            // 
            label9.Font = new Font("Arial", 10F);
            label9.ForeColor = Color.FromArgb(64, 64, 64);
            label9.Location = new Point(10, 442);
            label9.Margin = new Padding(4, 0, 4, 0);
            label9.Name = "label9";
            label9.Size = new Size(131, 18);
            label9.TabIndex = 12;
            label9.Text = "Total do pedido";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Arial Rounded MT Bold", 14F);
            label8.ForeColor = Color.Black;
            label8.Location = new Point(9, 20);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(113, 22);
            label8.TabIndex = 12;
            label8.Text = "Seu pedido";
            // 
            // pnl_ItensPedidosVazio
            // 
            pnl_ItensPedidosVazio.Controls.Add(label11);
            pnl_ItensPedidosVazio.Controls.Add(label10);
            pnl_ItensPedidosVazio.Location = new Point(13, 52);
            pnl_ItensPedidosVazio.Margin = new Padding(4, 3, 4, 3);
            pnl_ItensPedidosVazio.Name = "pnl_ItensPedidosVazio";
            pnl_ItensPedidosVazio.Size = new Size(338, 102);
            pnl_ItensPedidosVazio.TabIndex = 15;
            pnl_ItensPedidosVazio.Paint += pnl_ItensPedidosVazio_Paint;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.ForeColor = Color.FromArgb(100, 110, 125);
            label11.Location = new Point(70, 52);
            label11.Margin = new Padding(4, 0, 4, 0);
            label11.Name = "label11";
            label11.Size = new Size(199, 15);
            label11.TabIndex = 1;
            label11.Text = "Adicione um produto para começar.";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.Transparent;
            label10.ForeColor = Color.FromArgb(100, 110, 125);
            label10.Location = new Point(92, 28);
            label10.Margin = new Padding(4, 0, 4, 0);
            label10.Name = "label10";
            label10.Size = new Size(155, 15);
            label10.TabIndex = 0;
            label10.Text = "Seu pedido ainda está vazio.";
            // 
            // fpl_ItensPedidos
            // 
            fpl_ItensPedidos.AutoScroll = true;
            fpl_ItensPedidos.BackgroundImageLayout = ImageLayout.None;
            fpl_ItensPedidos.Location = new Point(13, 52);
            fpl_ItensPedidos.Margin = new Padding(0);
            fpl_ItensPedidos.Name = "fpl_ItensPedidos";
            fpl_ItensPedidos.Size = new Size(338, 369);
            fpl_ItensPedidos.TabIndex = 0;
            // 
            // btn_FiltroTodos
            // 
            btn_FiltroTodos.BackColor = Color.FromArgb(23, 32, 51);
            btn_FiltroTodos.FlatStyle = FlatStyle.Flat;
            btn_FiltroTodos.ForeColor = Color.White;
            btn_FiltroTodos.Location = new Point(27, 195);
            btn_FiltroTodos.Margin = new Padding(4, 3, 4, 3);
            btn_FiltroTodos.Name = "btn_FiltroTodos";
            btn_FiltroTodos.Size = new Size(48, 27);
            btn_FiltroTodos.TabIndex = 7;
            btn_FiltroTodos.Text = "Todos";
            btn_FiltroTodos.UseVisualStyleBackColor = false;
            btn_FiltroTodos.Click += btn_FiltroTodos_Click;
            // 
            // btn_FiltroLanches
            // 
            btn_FiltroLanches.BackColor = Color.White;
            btn_FiltroLanches.FlatStyle = FlatStyle.Flat;
            btn_FiltroLanches.ForeColor = Color.Black;
            btn_FiltroLanches.Location = new Point(83, 195);
            btn_FiltroLanches.Margin = new Padding(4, 3, 4, 3);
            btn_FiltroLanches.Name = "btn_FiltroLanches";
            btn_FiltroLanches.Size = new Size(55, 27);
            btn_FiltroLanches.TabIndex = 8;
            btn_FiltroLanches.Text = "Lanches";
            btn_FiltroLanches.UseVisualStyleBackColor = false;
            btn_FiltroLanches.Click += btn_FiltroLanches_Click;
            // 
            // btn_FiltroAcompanhamentos
            // 
            btn_FiltroAcompanhamentos.BackColor = Color.White;
            btn_FiltroAcompanhamentos.FlatStyle = FlatStyle.Flat;
            btn_FiltroAcompanhamentos.ForeColor = Color.Black;
            btn_FiltroAcompanhamentos.Location = new Point(146, 195);
            btn_FiltroAcompanhamentos.Margin = new Padding(4, 3, 4, 3);
            btn_FiltroAcompanhamentos.Name = "btn_FiltroAcompanhamentos";
            btn_FiltroAcompanhamentos.Size = new Size(124, 27);
            btn_FiltroAcompanhamentos.TabIndex = 9;
            btn_FiltroAcompanhamentos.Text = "Acompanhamentos";
            btn_FiltroAcompanhamentos.UseVisualStyleBackColor = false;
            btn_FiltroAcompanhamentos.Click += btn_FiltroAcompanhamentos_Click;
            // 
            // btn_FiltroBebidas
            // 
            btn_FiltroBebidas.BackColor = Color.White;
            btn_FiltroBebidas.FlatStyle = FlatStyle.Flat;
            btn_FiltroBebidas.ForeColor = Color.Black;
            btn_FiltroBebidas.Location = new Point(278, 195);
            btn_FiltroBebidas.Margin = new Padding(4, 3, 4, 3);
            btn_FiltroBebidas.Name = "btn_FiltroBebidas";
            btn_FiltroBebidas.Size = new Size(57, 27);
            btn_FiltroBebidas.TabIndex = 10;
            btn_FiltroBebidas.Text = "Bebidas";
            btn_FiltroBebidas.UseVisualStyleBackColor = false;
            btn_FiltroBebidas.Click += btn_FiltroBebidas_Click;
            // 
            // btn_FiltroSobremesas
            // 
            btn_FiltroSobremesas.BackColor = Color.White;
            btn_FiltroSobremesas.FlatStyle = FlatStyle.Flat;
            btn_FiltroSobremesas.ForeColor = Color.Black;
            btn_FiltroSobremesas.Location = new Point(343, 195);
            btn_FiltroSobremesas.Margin = new Padding(4, 3, 4, 3);
            btn_FiltroSobremesas.Name = "btn_FiltroSobremesas";
            btn_FiltroSobremesas.Size = new Size(78, 27);
            btn_FiltroSobremesas.TabIndex = 11;
            btn_FiltroSobremesas.Text = "Sobremesas";
            btn_FiltroSobremesas.UseVisualStyleBackColor = false;
            btn_FiltroSobremesas.Click += btn_FiltroSobremesas_Click;
            // 
            // frm_BurgerPointTotem
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 245, 248);
            ClientSize = new Size(1140, 768);
            Controls.Add(btn_FiltroSobremesas);
            Controls.Add(btn_FiltroBebidas);
            Controls.Add(btn_FiltroAcompanhamentos);
            Controls.Add(btn_FiltroLanches);
            Controls.Add(btn_FiltroTodos);
            Controls.Add(panel2);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(pnl_Cabecalho);
            Controls.Add(flp_Produtos);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4, 3, 4, 3);
            Name = "frm_BurgerPointTotem";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Burger Point";
            Load += frm_BurgerPointTotem_Load;
            pnl_Cabecalho.ResumeLayout(false);
            pnl_Cabecalho.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            pnl_TotalItens.ResumeLayout(false);
            pnl_TotalItens.PerformLayout();
            pnl_ItensPedidosVazio.ResumeLayout(false);
            pnl_ItensPedidosVazio.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flp_Produtos;
        private System.Windows.Forms.Panel pnl_Cabecalho;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Panel panel2;
        private BotaoCategoria btn_FiltroTodos;
        private BotaoCategoria btn_FiltroLanches;
        private BotaoCategoria btn_FiltroAcompanhamentos;
        private BotaoCategoria btn_FiltroBebidas;
        private BotaoCategoria btn_FiltroSobremesas;
        private System.Windows.Forms.FlowLayoutPanel fpl_ItensPedidos;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lbl_ValorTotal;
        private BotaoArredondado btn_ConfirmarPedido;
        private System.Windows.Forms.Panel pnl_ItensPedidosVazio;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private Panel pnl_TotalItens;
        private Label lbl_TotalItens;
        private PictureBox pictureBox1;
    }
}

