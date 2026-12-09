using BackBurgerPointTotem.Model;
using BackBurgerPointTotem.Repository;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace FrontBurgerPointTotem.Parts
{
    public partial class ctr_CardItemPedido : UserControl
    {
        public Produto Produto { get; private set; }
        public int Quantidade { get; private set; }

        public ctr_CardItemPedido()
        {
            InitializeComponent();
        }

        public ctr_CardItemPedido(Produto produto, string quantidadeProduto)
        {
            InitializeComponent();
            Produto = produto;
            Quantidade = Convert.ToInt32(quantidadeProduto);
        }


        private void ctr_CardItemPedido_Load(object sender, EventArgs e)
        {
            AtualizarExibicao();
        }

        public void CadastrarItemPedido(int idPedido)
        {
            // obtem o subtotal arredondado com 2 casas decimais
            decimal subtotal = Math.Round(
                    Produto.Preco * Quantidade,
                    2,
                    MidpointRounding.AwayFromZero
                );

            ItemPedido itemPedido = new ItemPedido(idPedido, Produto.Id, Quantidade, Produto.Preco, subtotal);

            ItemPedidoRepository.InserirItemPedido(itemPedido);
        }

        private void AtualizarExibicao()
        {
            if (Produto == null) return;

            decimal subtotal = Produto.Preco * Quantidade;

            lbl_NomeProduto.Text = Produto.Nome;
            lbl_DetalhesQuantidade.Text = $"{Quantidade} x {Produto.Preco:C2}";
            lbl_Subtotal.Text = subtotal.ToString("C2");
        }

        public void AlterarQuantidade(int delta)
        {
            Quantidade += delta;

            if (Quantidade <= 0)
            {
                ApagarItemPedido();
                return;
            }

            AtualizarExibicao();
            ObterFormPrincipal()?.AtualizarItensPedidos();
        }

        private void btn_Menos_Click(object sender, EventArgs e)
        {
            AlterarQuantidade(-1);
        }

        private void btn_Mais_Click(object sender, EventArgs e)
        {
            AlterarQuantidade(1);
        }

        private void btn_Remover_Click(object sender, EventArgs e)
        {
            ApagarItemPedido();
        }

        private void ApagarItemPedido()
        {
            frm_BurgerPointTotem form = ObterFormPrincipal();
            if (form == null) return;

            form.itensPedidos.Remove(this);
            form.AtualizarItensPedidos();
        }

        private frm_BurgerPointTotem ObterFormPrincipal()
        {
            return this.FindForm() as frm_BurgerPointTotem;
        }
    }
}