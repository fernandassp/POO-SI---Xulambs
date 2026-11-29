using Xunit;
using XulambsFoods_2024_2.src;

namespace XulambsFoods_2024_2.src.Tests
{
    public class PedidoLocalTests
    {
        private readonly PedidoLocal pedido = new PedidoLocal();

        [Fact]
        public void PedidoNovoNaoTemItensNemTaxa()
        {
            Assert.Equal(0d, pedido.ValorItens());
            Assert.Equal(0d, pedido.ValorTaxa());
        }

        [Fact]
        public void AdicionarRetornaQuantidadeAcumulada()
        {
            Assert.Equal(1, pedido.Adicionar(new Pizza()));
            Assert.Equal(2, pedido.Adicionar(new Sanduiche()));
        }

        [Fact]
        public void ValorItensSomaValorDasComidas()
        {
            var pizza = new Pizza(2);
            var sanduiche = new Sanduiche();
            pedido.Adicionar(pizza);
            pedido.Adicionar(sanduiche);
            Assert.Equal(pizza.ValorFinal() + sanduiche.ValorFinal(), pedido.ValorItens(), 0.01);
        }

        [Fact]
        public void ValorTaxaEhDezPorCentoDoValorDosItens()
        {
            pedido.Adicionar(new Pizza());
            Assert.Equal(pedido.ValorItens() * 0.1, pedido.ValorTaxa(), 0.001);
        }

        [Fact]
        public void RelatorioContemLocalEItensETaxaDeServico()
        {
            pedido.Adicionar(new Pizza());
            string relatorio = pedido.Relatorio();
            Assert.Contains("LOCAL", relatorio);
            Assert.Contains("=====", relatorio);
            Assert.Contains("TAXA SERVIÇO", relatorio);
            Assert.Contains("Pizza", relatorio);
        }

        [Fact]
        public void ToStringInformaPedidoLocalEValorTotal()
        {
            pedido.Adicionar(new Pizza());
            string texto = pedido.ToString();
            Assert.StartsWith("Pedido Local com valor de", texto);
            Assert.Contains((pedido.ValorItens() + pedido.ValorTaxa()).ToString("C2"), texto);
        }
    }
}
