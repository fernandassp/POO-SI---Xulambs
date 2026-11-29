using System.Reflection;
using Xunit;
using XulambsFoods_2024_2.src;

namespace XulambsFoods_2024_2.src.Tests
{
    /// <summary>
    /// Testa os métodos auxiliares (privados) da classe de menu XulambsFoods por reflexão,
    /// redirecionando Console.In e Console.Out. O Main não é testado, pois depende de
    /// Console.ReadKey (interação com teclado).
    /// Métodos que chamam Console.Clear (Cabecalho) não são testados: Clear lança IOException
    /// quando a saída está redirecionada.
    /// Console é um recurso global, por isso os testes ficam numa coleção sem paralelismo.
    /// </summary>
    [Collection("Console")]
    public class XulambsFoodsTests : IDisposable
    {
        private static readonly Type Menu =
            typeof(Pizza).Assembly.GetType("XulambsFoods_2024_2.src.XulambsFoods")!;

        private readonly TextReader entradaOriginal = Console.In;
        private readonly TextWriter saidaOriginal = Console.Out;
        private StringWriter saida = new StringWriter();

        public XulambsFoodsTests()
        {
            Console.SetOut(saida);
        }

        public void Dispose()
        {
            Console.SetIn(entradaOriginal);
            Console.SetOut(saidaOriginal);
        }

        private void Entrada(string texto) => Console.SetIn(new StringReader(texto));

        private static object? Chamar(string metodo, params object?[] args)
        {
            var m = Menu.GetMethod(metodo, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!;
            try
            {
                return m.Invoke(null, args);
            }
            catch (TargetInvocationException e)
            {
                throw e.InnerException!;
            }
        }

        private static void DefinirBases(BaseDados<Pedido> pedidos, BaseDados<Cliente> clientes)
        {
            var flags = BindingFlags.Static | BindingFlags.NonPublic;
            Menu.GetField("todosOsPedidos", flags)!.SetValue(null, pedidos);
            Menu.GetField("baseClientes", flags)!.SetValue(null, clientes);
        }

        // ===== lerInteiro =====

        [Fact]
        public void LerInteiroRetornaNumeroDigitado()
        {
            Entrada("5\n");
            Assert.Equal(5, Chamar("lerInteiro", "Opção"));
            Assert.Contains("Opção", saida.ToString());
        }

        [Fact]
        public void LerInteiroComTextoRetornaMenosUmEAvisa()
        {
            Entrada("abc\n");
            Assert.Equal(-1, Chamar("lerInteiro", "Opção"));
            Assert.Contains("somente números", saida.ToString());
        }

        [Fact]
        public void LerInteiroComValorMuitoGrandeRetornaMenosUmEAvisa()
        {
            Entrada("99999999999999\n");
            Assert.Equal(-1, Chamar("lerInteiro", "Opção"));
            Assert.Contains("valores do menu", saida.ToString());
        }

        [Fact]
        public void ComprarPizzaRetornaPizza()
        {
            Assert.IsType<Pizza>(Chamar("ComprarPizza"));
            Assert.Contains("nova pizza", saida.ToString());
        }

        [Fact]
        public void ComprarSanduicheComComboRetornaSanduicheMaisCaro()
        {
            Entrada("s\n");
            var combo = Assert.IsType<Sanduiche>(Chamar("ComprarSanduiche"));
            Entrada("n\n");
            var simples = Assert.IsType<Sanduiche>(Chamar("ComprarSanduiche"));
            Assert.True(combo.ValorFinal() > simples.ValorFinal());
        }

        [Fact]
        public void ComprarComidaOpcaoUmRetornaPizza()
        {
            Entrada("1\n");
            Assert.IsType<Pizza>(Chamar("ComprarComida"));
        }

        [Fact]
        public void ComprarComidaOpcaoDoisRetornaSanduiche()
        {
            Entrada("2\nn\n");
            Assert.IsType<Sanduiche>(Chamar("ComprarComida"));
        }

        [Fact]
        public void ComprarComidaOpcaoInvalidaRetornaNulo()
        {
            Entrada("7\n");
            Assert.Null(Chamar("ComprarComida"));
        }

        [Fact]
        public void EscolherIngredientesAdicionaQuantidadeInformada()
        {
            var pizza = new Pizza();
            Entrada("3\n");
            Chamar("EscolherIngredientes", pizza);
            Assert.Contains("3 ingredientes", pizza.NotaDeCompra());
        }

        [Fact]
        public void MostrarNotaImprimeNotaDeCompra()
        {
            var pizza = new Pizza(2);
            Chamar("MostrarNota", pizza);
            Assert.Contains(pizza.NotaDeCompra(), saida.ToString());
        }

        // ===== Pedido de entrega =====

        [Fact]
        public void CriarPedidoEntregaUsaDistanciaInformada()
        {
            Entrada("5\n");
            var pedido = Assert.IsType<Pedido>(Chamar("CriarPedidoEntrega"));
            Assert.Contains("ENTREGA", pedido.Relatorio());
        }

        // ===== Geração de dados =====

        [Fact]
        public void ConfigGeraClientesEPedidosAPartirDoArquivo()
        {
            string arquivo = "medalhistas.txt";
            bool existia = File.Exists(arquivo);
            string? backup = existia ? File.ReadAllText(arquivo) : null;
            File.WriteAllLines(arquivo, new[] { "Ana", "Bia", "Caio" });
            try
            {
                typeof(Cliente).GetField("_ultimoID", BindingFlags.Static | BindingFlags.NonPublic)!
                    .SetValue(null, 0);
                var pedidos = new BaseDados<Pedido>();
                var clientes = new BaseDados<Cliente>();
                DefinirBases(pedidos, clientes);

                Chamar("config");

                Assert.Equal(3, clientes.Quantidade());
                Assert.Equal(3 * 13, pedidos.Quantidade());
            }
            finally
            {
                if (existia) File.WriteAllText(arquivo, backup!);
                else File.Delete(arquivo);
            }
        }
    }
}
