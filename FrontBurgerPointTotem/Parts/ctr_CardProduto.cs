using BackBurgerPointTotem.Model;
using System.Drawing.Drawing2D;
using System.IO;

namespace FrontBurgerPointTotem.Parts
{
    public partial class ctr_CardProduto : UserControl
    {
        private Produto _produto;

        public ctr_CardProduto()
        {
            InitializeComponent();
        }

        public ctr_CardProduto(Produto produto)
        {
            InitializeComponent();
            AplicarFundoImagem(produto.IndiceCor);
            this.Paint += ctr_CardProduto_Paint;

            if (produto == null) return;

            _produto = produto;
            lbl_Nome.Text = produto.Nome;
            lbl_Descricao.Text = produto.Descricao;
            lbl_Preco.Text = produto.Preco.ToString("C2");

            if (!string.IsNullOrWhiteSpace(produto.ImagemUrl) && File.Exists(produto.ImagemUrl))
            {
                this.pic_ImagemProduto.Image = System.Drawing.Image.FromFile(produto.ImagemUrl);
            }
        }

        private void btn_Adicionar_Click(object sender, EventArgs e)
        {
            if (_produto == null) return;

            frm_BurgerPointTotem form = this.FindForm() as frm_BurgerPointTotem;
            if (form == null) return;

            int quantidade = (int)nud_Quantidade.Value;

            foreach (var item in form.itensPedidos)
            {
                if (item.Produto != null && item.Produto.Id == _produto.Id)
                {
                    if (item.Quantidade + quantidade > 99)
                    {
                        MessageBox.Show("Quantidade máxima por item: 99", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    item.AlterarQuantidade(quantidade);
                    return;
                }
            }

            form.itensPedidos.Add(new ctr_CardItemPedido(_produto, quantidade));
            form.AtualizarItensPedidos();
        }

        private void AplicarFundoImagem(int indice)
        {
            Color[] cores =
            {
                Color.FromArgb(255, 232, 184), // Amarelo
                Color.FromArgb(214, 232, 252), // Azul
                Color.FromArgb(241, 217, 242), // Rosa
                Color.FromArgb(213, 239, 223)  // Verde
            };

            pic_ImagemProduto.BackColor = cores[indice];
        }

        private void ctr_CardProduto_Paint(object sender, PaintEventArgs e)
        {
            int raio = 15;

            GraphicsPath path = new GraphicsPath();

            path.AddArc(0, 0, raio * 2, raio * 2, 180, 90);
            path.AddArc(Width - raio * 2, 0, raio * 2, raio * 2, 270, 90);
            path.AddArc(Width - raio * 2, Height - raio * 2, raio * 2, raio * 2, 0, 90);
            path.AddArc(0, Height - raio * 2, raio * 2, raio * 2, 90, 90);

            path.CloseFigure();

            this.Region = new Region(path);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        }
    }
}
