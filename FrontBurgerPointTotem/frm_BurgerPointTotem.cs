using BackBurgerPointTotem.Model;
using BackBurgerPointTotem.Repository;
using backUrbanPark.Repository;
using FrontBurgerPointTotem.Parts;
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
            // garante que o valor que vem do lbl no formato R$ 2,50 (str) para decimal com 2 casas
            if (decimal.TryParse(lbl_ValorTotal.Text, NumberStyles.Currency, CultureInfo.GetCultureInfo("pt-BR"), out decimal valor))
            {
                _valorTotal = Math.Round(valor, 2, MidpointRounding.AwayFromZero);
            }

            if (itensPedidos.Count == 0)
            {
                MessageBox.Show("Adicione um item para confirmar", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Pedido novoPedido = new Pedido(DateTime.Now, _valorTotal);

            int idPedido = PedidoRepository.InserirPedidoComRetornoId(novoPedido);

            if (idPedido == -1)
            {
                MessageBox.Show("Erro de Banco de Dados", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            foreach (var item in itensPedidos)
            {
                item.CadastrarItemPedido(idPedido);
            }

            itensPedidos.Clear();

            MessageBox.Show($"Pedido confirmado com sucesso", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Information);

            MessageBox.Show($"id pedido gerado: {idPedido}", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Information);

            AtualizarItensPedidos();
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
