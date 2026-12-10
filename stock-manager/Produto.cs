using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace stock_manager
{
    internal class Produto
    {
        public int Id { get; set; }
        public string? Nome { get; set; }
        public decimal Preco { get; set; }
        public int QuantidadeEstoque { get; set; }

        //public void SubtracaoDosProdutos(int qtdPedida)
        //{
        //    int qtdEstoque = QuantidadeEstoque;
        //    QuantidadeEstoque = qtdEstoque - qtdPedida;
        //}
        //}
    }

}
