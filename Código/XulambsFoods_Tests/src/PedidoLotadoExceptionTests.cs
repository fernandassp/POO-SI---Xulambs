using Xunit;
using XulambsFoods_2024_2.src;

namespace XulambsFoods_2024_2.src.Tests
{
    public class PedidoLotadoExceptionTests
    {
        [Fact]
        public void ConstrutorVazioCriaExcecaoComMensagemPadrao()
        {
            var ex = new PedidoLotadoException();
            Assert.False(string.IsNullOrEmpty(ex.Message));
        }

        [Fact]
        public void ConstrutorComMensagemGuardaMensagem()
        {
            var ex = new PedidoLotadoException("Máximo de itens atingido");
            Assert.Equal("Máximo de itens atingido", ex.Message);
        }

        [Fact]
        public void EhUmaInvalidOperationException()
        {
            Assert.IsAssignableFrom<InvalidOperationException>(new PedidoLotadoException());
        }

        [Fact]
        public void PodeSerLancadaECapturadaComoInvalidOperationException()
        {
            Action lanca = () => throw new PedidoLotadoException("cheio");
            var ex = Assert.Throws<PedidoLotadoException>(lanca);
            Assert.Equal("cheio", ex.Message);
        }
    }
}
