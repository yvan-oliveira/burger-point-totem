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
        public ctr_CardProduto()
        {
            InitializeComponent();
        }

        public ctr_CardProduto(Produto produto) 
        {
            InitializeComponent();

            if (produto != null)
            {
                lbl_Nome.Text = produto.Nome;
                lbl_Descricao.Text = produto.Descricao;
                lbl_Preco.Text = produto.Preco.ToString("C2");

                if (!string.IsNullOrWhiteSpace(produto.ImagemUrl))
                {
                    this.pic_ImagemProduto.Image = System.Drawing.Image.FromFile(produto.ImagemUrl);
                }
            }
        }
    }
}
