using BackBurgerPointTotem.Model;
using FrontBurgerPointTotem.Parts;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FrontBurgerPointTotem
{
    public partial class frm_BurgerPointTotem : Form
    {
        public frm_BurgerPointTotem()
        {
            InitializeComponent();
        }

        private void frm_BurgerPointTotem_Load(object sender, EventArgs e)
        {
            List<Produto> produtos = BackBurgerPointTotem.Repository.ProdutoRepository.ListarTodosProdutos();

            foreach (Produto produto in produtos)
            {
                ctr_CardProduto cardProduto = new ctr_CardProduto(produto);

                flp_Produtos.Controls.Add(cardProduto);
            }

            fpl_ItensPedidos.Visible = false;
        }

        private void pnl_ItensPedidosVazio_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Define a área da caixinha tracejada com uma pequena margem interna
            Rectangle rect = new Rectangle(
                5,
                5,
                pnl_ItensPedidosVazio.Width - 10,
                pnl_ItensPedidosVazio.Height - 10
            );

            // Cria a caneta cinza com estilo tracejado (DashStyle.Dash)
            using (Pen penTracejada = new Pen(Color.FromArgb(180, 190, 205), 1.5f))
            {
                penTracejada.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                e.Graphics.DrawRectangle(penTracejada, rect);
            }
        }
    }
}
