using Xunit;
using XulambsFoods_2024_2.src;

namespace XulambsFoods_2024_2.src.Tests
{
    public class PedidoXulambsTests
    {
        [Fact]
        public void CriarPedidoLocal()
        {
            PedidoXulambs pedido = new PedidoXulambs(false, 0);
            Assert.Contains("LOCAL", pedido.Relatorio());
        }

        [Fact]
        public void CriarPedidoParaEntrega()
        {
            PedidoXulambs pedido = new PedidoXulambs(true, 5);
            Assert.Contains("PARA ENTREGA", pedido.Relatorio());
        }

        [Fact]
        public void AdicionarPizza()
        {
            PedidoXulambs pedido = new PedidoXulambs(false, 0);
            int quantidade = pedido.Adicionar(new Pizza());
            Assert.Equal(1, quantidade);
        }

        [Fact]
        public void FecharPedidoComPizzaImpedeNovasAdicoes()
        {
            PedidoXulambs pedido = new PedidoXulambs(false, 0);
            pedido.Adicionar(new Pizza());
            pedido.FecharPedido();
            double precoAntes = pedido.PrecoAPagar();

            int quantidade = pedido.Adicionar(new Pizza());

            Assert.Equal(1, quantidade);
            Assert.Equal(precoAntes, pedido.PrecoAPagar(), 2);
        }

        [Fact]
        public void FecharPedidoVazioMantemPedidoAberto()
        {
            PedidoXulambs pedido = new PedidoXulambs(false, 0);
            pedido.FecharPedido();

            int quantidade = pedido.Adicionar(new Pizza());

            Assert.Equal(1, quantidade);
        }

        [Fact]
        public void LimiteDePizzasParaEntrega()
        {
            PedidoXulambs pedido = new PedidoXulambs(true, 5);
            for (int i = 0; i < 6; i++)
                pedido.Adicionar(new Pizza());

            int quantidade = pedido.Adicionar(new Pizza());

            Assert.Equal(6, quantidade);
        }

        [Fact]
        public void PedidoLocalNaoTemLimiteDeSeisPizzas()
        {
            PedidoXulambs pedido = new PedidoXulambs(false, 0);
            for (int i = 0; i < 7; i++)
                pedido.Adicionar(new Pizza());

            int quantidade = pedido.Adicionar(new Pizza());

            Assert.Equal(8, quantidade);
        }

        [Fact]
        public void TaxaDeEntregaAteQuatroKm()
        {
            PedidoXulambs pedido = new PedidoXulambs(true, 4);
            pedido.Adicionar(new Pizza());
            Assert.Equal(29d, pedido.PrecoAPagar(), 2);
        }

        [Fact]
        public void TaxaDeEntregaEntreQuatroEOitoKm()
        {
            PedidoXulambs pedido = new PedidoXulambs(true, 6);
            pedido.Adicionar(new Pizza());
            Assert.Equal(34d, pedido.PrecoAPagar(), 2);
        }

        [Fact]
        public void TaxaDeEntregaExatamenteOitoKm()
        {
            PedidoXulambs pedido = new PedidoXulambs(true, 8);
            pedido.Adicionar(new Pizza());
            Assert.Equal(34d, pedido.PrecoAPagar(), 2);
        }

        [Fact]
        public void TaxaDeEntregaAcimaDeOitoKm()
        {
            PedidoXulambs pedido = new PedidoXulambs(true, 9);
            pedido.Adicionar(new Pizza());
            Assert.Equal(37d, pedido.PrecoAPagar(), 2);
        }

        [Fact]
        public void GerarRelatorioDoPedido()
        {
            PedidoXulambs pedido = new PedidoXulambs(false, 0);
            pedido.Adicionar(new Pizza());

            string relatorio = pedido.Relatorio();

            Assert.Contains("XULAMBS PIZZA", relatorio);
            Assert.Contains("Pizza", relatorio);
            Assert.Contains("TAXA:", relatorio);
            Assert.Contains("TOTAL A PAGAR", relatorio);
        }

        [Fact]
        public void CalcularPrecoTotalDoPedidoLocalComTaxaDeServico()
        {
            PedidoXulambs pedido = new PedidoXulambs(false, 0);
            pedido.Adicionar(new Pizza());
            pedido.Adicionar(new Pizza());
            Assert.Equal(63.8d, pedido.PrecoAPagar(), 2);
        }
    }
}