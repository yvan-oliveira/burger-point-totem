using BackBurgerPointTotem.Model;
using BackBurgerPointTotem.Repository;
using backUrbanPark.Repository;
using FrontBurgerPointTotem.Parts;
using System.Drawing.Drawing2D;
using System.Globalization;
using static System.Runtime.InteropServices.JavaScript.JSType;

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
            _todosProdutos = ProdutoRepository.ListarTodosProdutos();
            ExibirProdutos(_todosProdutos);
            AtualizarItensPedidos();
        }
        private void ExibirProdutos(IEnumerable<Produto> produtos)
        {
            flp_Produtos.Controls.Clear();

            if (produtos == null) return;

            foreach (Produto produto in produtos)
            {
                if (produto != null)
                {
                    produto.IndiceCor = (produto.Id - 1) % 4;

                    ctr_CardProduto cardProduto = new ctr_CardProduto(produto);
                    flp_Produtos.Controls.Add(cardProduto);
                }
            }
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

                lbl_TotalItens.Text = $"{_totalItens.ToString()} itens";
                lbl_ValorTotal.Text = _valorTotal.ToString("C2");

                btn_ConfirmarPedido.BackColor = Color.FromArgb(27, 118, 80);

            }
            else
            {
                fpl_ItensPedidos.Visible = false;
                pnl_ItensPedidosVazio.Visible = true;

                lbl_TotalItens.Text = "0 itens";
                lbl_ValorTotal.Text = "R$ 0,00";

                btn_ConfirmarPedido.BackColor = Color.FromArgb(184, 193, 204);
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

        public void RedefinirFundoDosFiltros()
        {
            btn_FiltroTodos.BackColor = Color.White;
            btn_FiltroTodos.ForeColor = Color.Black;

            btn_FiltroLanches.BackColor = Color.White;
            btn_FiltroLanches.ForeColor = Color.Black;

            btn_FiltroAcompanhamentos.BackColor = Color.White;
            btn_FiltroAcompanhamentos.ForeColor = Color.Black;

            btn_FiltroBebidas.BackColor = Color.White;
            btn_FiltroBebidas.ForeColor = Color.Black;

            btn_FiltroSobremesas.BackColor = Color.White;
            btn_FiltroSobremesas.ForeColor = Color.Black;
        }

        private void btn_FiltroTodos_Click(object sender, EventArgs e)
        {
            ExibirProdutos(_todosProdutos);
            RedefinirFundoDosFiltros();
            btn_FiltroTodos.BackColor = Color.FromArgb(23, 32, 51);
            btn_FiltroTodos.ForeColor = Color.White;
        }

        private void btn_FiltroLanches_Click(object sender, EventArgs e)
        {
            FiltrarPorCategoria("Lanches");
            RedefinirFundoDosFiltros();
            btn_FiltroLanches.BackColor = Color.FromArgb(23, 32, 51);
            btn_FiltroLanches.ForeColor = Color.White;
        }

        private void btn_FiltroAcompanhamentos_Click(object sender, EventArgs e)
        {
            FiltrarPorCategoria("Acompanhamentos");
            RedefinirFundoDosFiltros();
            btn_FiltroAcompanhamentos.BackColor = Color.FromArgb(23, 32, 51);
            btn_FiltroAcompanhamentos.ForeColor = Color.White;
        }

        private void btn_FiltroBebidas_Click(object sender, EventArgs e)
        {
            FiltrarPorCategoria("Bebidas");
            RedefinirFundoDosFiltros();
            btn_FiltroBebidas.BackColor = Color.FromArgb(23, 32, 51);
            btn_FiltroBebidas.ForeColor = Color.White;
        }

        private void btn_FiltroSobremesas_Click(object sender, EventArgs e)
        {
            FiltrarPorCategoria("Sobremesas");
            RedefinirFundoDosFiltros();
            btn_FiltroSobremesas.BackColor = Color.FromArgb(23, 32, 51);
            btn_FiltroSobremesas.ForeColor = Color.White;
        }

        private void btn_ConfirmarPedido_Click(object sender, EventArgs e)
        {
            if (itensPedidos.Count == 0)
            {
                MessageBox.Show("Adicione um item para confirmar", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal total = 0;

            foreach (var item in itensPedidos)
            {
                total += Math.Round(item.Produto.Preco * item.Quantidade, 2, MidpointRounding.AwayFromZero);
            }

            if (total <= 0)
            {
                MessageBox.Show("Valor total inválido", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Pedido novoPedido = new Pedido(DateTime.Now, total);
            List<ItemPedido> itens = new List<ItemPedido>();
            
            foreach (var item in itensPedidos)
            {
                itens.Add(item.CriarItemPedido());
            }

            int idPedido = PedidoRepository.InserirPedidoCompleto(novoPedido, itens);

            if (idPedido <= 0)
            {
                MessageBox.Show("Não foi possível salvar o pedido. Nada foi gravado, tente novamente.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            itensPedidos.Clear();

            MessageBox.Show($"Pedido {idPedido} confirmado com sucesso", "Pedido", MessageBoxButtons.OK, MessageBoxIcon.Information);

            AtualizarItensPedidos();
        }

        private void pnl_ItensPedidosVazio_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            ArredondarPanel(pnl_ItensPedidosVazio, 18);

            Rectangle rect = new Rectangle(
                5, 5,
                pnl_ItensPedidosVazio.Width - 10,
                pnl_ItensPedidosVazio.Height - 10
            );

            using (Pen penTracejada = new Pen(Color.FromArgb(180, 190, 205), 1.5f))
            {
                penTracejada.DashStyle = DashStyle.Dash;
                e.Graphics.DrawRectangle(penTracejada, rect);
            }
        }

        private void pnl_TotalItens_Paint(object sender, PaintEventArgs e)
        {
            ArredondarPanel(pnl_TotalItens, 12);
        }

        private void ArredondarPanel(Panel panel, int raio)
        {
            GraphicsPath path = new GraphicsPath();

            path.AddArc(0, 0, raio * 2, raio * 2, 180, 90);
            path.AddArc(panel.Width - raio * 2, 0, raio * 2, raio * 2, 270, 90);
            path.AddArc(panel.Width - raio * 2, panel.Height - raio * 2, raio * 2, raio * 2, 0, 90);
            path.AddArc(0, panel.Height - raio * 2, raio * 2, raio * 2, 90, 90);

            path.CloseFigure();

            panel.Region = new Region(path);
            path.Dispose();
        }
    }
}
