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
        private decimal _valorTotal;
        private int _totalItens;

        private List<Produto> _todosProdutos = new List<Produto>();
        public List<ctr_CardItemPedido> itensPedidos = new List<ctr_CardItemPedido>();

        public frm_BurgerPointTotem()
        {
            InitializeComponent();
        }

        private void frm_BurgerPointTotem_Load(object sender, EventArgs e)
        {
            _todosProdutos = BackBurgerPointTotem.Repository.ProdutoRepository.ListarTodosProdutos();
            ExibirProdutos(_todosProdutos);
            AtualizarItensPedidos();
        }

        public void AtualizarItensPedidos()
        {
            fpl_ItensPedidos.Controls.Clear();

            _valorTotal = 0;
            _totalItens = 0;

            if (itensPedidos.Count > 0)
            {
                foreach (var item in itensPedidos)
                {
                    if (item != null)
                    {
                        _valorTotal += item.Produto.Preco * item.Quantidade;
                        _totalItens += item.Quantidade;

                        fpl_ItensPedidos.Controls.Add(item);
                    }
                }

                fpl_ItensPedidos.Visible = true;
                pnl_ItensPedidosVazio.Visible = false;

                lbl_TotalItens.Text = _totalItens.ToString();
                lbl_ValorTotal.Text = _valorTotal.ToString("C2");

                btn_ConfirmarPedido.BackColor = Color.FromArgb(27, 118, 80);

            }
            else
            {
                fpl_ItensPedidos.Visible = false;
                pnl_ItensPedidosVazio.Visible = true;

                lbl_TotalItens.Text = "0";
                lbl_ValorTotal.Text = "R$ 0,00";

                btn_ConfirmarPedido.BackColor = Color.FromArgb(184, 193, 204);
            }
        }

        private void ExibirProdutos(IEnumerable<Produto> produtos)
        {
            flp_Produtos.Controls.Clear();

            if (produtos == null) return;

            foreach (Produto produto in produtos)
            {
                if (produto != null)
                {
                    ctr_CardProduto cardProduto = new ctr_CardProduto(produto);
                    flp_Produtos.Controls.Add(cardProduto);
                }
            }
        }

        private void FiltrarPorCategoria(string categoria)
        {
            List<Produto> filtrados = new List<Produto>();

            foreach (Produto produto in _todosProdutos)
            {
                if (produto.Categoria.Equals(categoria, StringComparison.OrdinalIgnoreCase))
                {
                    filtrados.Add(produto);
                }
            }

            ExibirProdutos(filtrados);
        }

        private void btn_FiltroTodos_Click(object sender, EventArgs e)
        {
            ExibirProdutos(_todosProdutos);
        }

        private void btn_FiltroLanches_Click(object sender, EventArgs e)
        {
            FiltrarPorCategoria("Lanches");
        }

        private void btn_FiltroAcompanhamentos_Click(object sender, EventArgs e)
        {
            FiltrarPorCategoria("Acompanhamentos");
        }

        private void btn_FiltroBebidas_Click(object sender, EventArgs e)
        {
            FiltrarPorCategoria("Bebidas");
        }

        private void btn_FiltroSobremesas_Click(object sender, EventArgs e)
        {
            FiltrarPorCategoria("Sobremesas");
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
