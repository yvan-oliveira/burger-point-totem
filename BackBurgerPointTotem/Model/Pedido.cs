using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackBurgerPointTotem.Model
{
    public class Pedido
    {
        private int _id;
        private DateTime _dataHora;
        private decimal _valorTotal;

        public int Id { get => _id; set => _id = value; }
        public DateTime DataHora { get => _dataHora; set => _dataHora = value; }
        public decimal ValorTotal { get => _valorTotal; set => _valorTotal = value; }

        public Pedido(DateTime dataHora, decimal valorTotal)
        {
            DataHora = dataHora;
            ValorTotal = valorTotal;
        }

        public Pedido(int id, DateTime dataHora, decimal valorTotal)
        {
            Id = id;
            DataHora = dataHora;
            ValorTotal = valorTotal;
        }
    }
}
