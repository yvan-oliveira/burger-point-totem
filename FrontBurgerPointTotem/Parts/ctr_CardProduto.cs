using BackBurgerPointTotem.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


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

            if (produto == null) return;

            _produto = produto;
            lbl_Nome.Text = produto.Nome;
            lbl_Descricao.Text = produto.Descricao;
            lbl_Preco.Text = produto.Preco.ToString("C2");

            if (!string.IsNullOrWhiteSpace(produto.ImagemUrl))
            {
                this.pic_ImagemProduto.Image = System.Drawing.Image.FromFile(produto.ImagemUrl);
            }
        }

        private void btn_Adicionar_Click(object sender, EventArgs e)
        {
            if (_produto == null) return;

            frm_BurgerPointTotem form = this.FindForm() as frm_BurgerPointTotem;

            if (form == null) return;

            foreach (var item in form.itensPedidos)
            {
                if (item.Produto != null && item.Produto.Id == _produto.Id)
                {
                    int novaQuantidade = Convert.ToInt32(nud_Quantidade.Text);
                    item.AlterarQuantidade(novaQuantidade);
                    form.AtualizarItensPedidos();
                    return;
                }
            }

            ctr_CardItemPedido cardItemPedido = new ctr_CardItemPedido(_produto, nud_Quantidade.Text);
            form.itensPedidos.Add(cardItemPedido);
            form.AtualizarItensPedidos();
        }
    }
}
