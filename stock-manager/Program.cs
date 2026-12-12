using stock_manager;
using System.Reflection.Emit;
using System.Security.AccessControl;
using System.Xml.Serialization;

var listaProdutos = new List<Produto>();
var listaProdutosSimulados = new List<Produto>();

Produto produto1 = new Produto()
{
    Id = 1,
    Nome = "Teclado",
    Preco = 150.00m,
    QuantidadeEstoque = 100
};

Produto produto2 = new Produto()
{
    Id = 2,
    Nome = "Mouse",
    Preco = 80.00m,
    QuantidadeEstoque = 50
};

Produto produto3 = new Produto()
{
    Id = 3,
    Nome = "Monitor",
    Preco = 900.00m,
    QuantidadeEstoque = 30
};

listaProdutos.Add(produto1);
listaProdutos.Add(produto2);
listaProdutos.Add(produto3);

int opcoes;
bool simulacaoIniciada = false;
bool produtosSimulados = false;

do
{
    Console.WriteLine("Stock Manager");

    Console.WriteLine("\n1 - Visualizar estoque real");
    Console.WriteLine("2 - Iniciar simulação");
    Console.WriteLine("3 - Simular retirada de produto");
    Console.WriteLine("4 - Visualizar estoque simulado");
    Console.WriteLine("5 - Confirmar movimentações");
    Console.WriteLine("6 - Cancelar simulação");
    Console.WriteLine("0 - Sair");

    Console.Write("\nEscolha uma opção: ");
    while (!int.TryParse(Console.ReadLine(), out opcoes))
    {
        Console.WriteLine("\nO valor digitado é diferente do tipo inteiro.");
    }


    switch (opcoes)
    {
        case 1:

            Console.WriteLine("Esses são os produtos disponiveis no estoque: " +
            "\n\n1-ID: " + listaProdutos[0].Id +
            "\nNome: " + listaProdutos[0].Nome +
            "\nPreco: " + listaProdutos[0].Preco +
            "\nQuantidade: " + listaProdutos[0].QuantidadeEstoque +
            "\n\n2-ID: " + listaProdutos[1].Id +
            "\nNome: " + listaProdutos[1].Nome +
            "\nPreco: " + listaProdutos[1].Preco +
            "\nQuantidade: " + listaProdutos[1].QuantidadeEstoque +
            "\n\n3-ID: " + listaProdutos[2].Id +
            "\nNome: " + listaProdutos[2].Nome +
            "\nPreco: " + listaProdutos[2].Preco +
            "\nQuantidade: " + listaProdutos[2].QuantidadeEstoque);

            break;

        case 2:

            if (simulacaoIniciada)
            {
                Console.Write("Já tem uma simulação ativa. Você deseja encerrar ela e iniciar outra? (Digite S para iniciarmos uma nova e N para continuar com a ativa)");
                string respostaSI = Console.ReadLine();

                if (respostaSI == "N")
                {
                    Console.WriteLine("Continuando com a simulação");
                }
                else if (respostaSI == "S")
                {
                    listaProdutosSimulados.Clear();
                    Console.WriteLine("Nova simulação iniciada.");
                    simulacaoIniciada = true;
                    produtosSimulados = false;
                }
                else
                {
                    Console.WriteLine("Resposta inválida. Digite S ou N.");
                }
            }
            else
            {
                Console.WriteLine("Simulação de Estoque");

                Console.Write("Você deseja iniciar a simulação? (Responda S para sim e N para não) ");
                string resposta = Console.ReadLine();

                if (resposta == "S")
                {
                    Console.WriteLine("Simulação Iniciada.");
                    simulacaoIniciada = true;
                }

                else
                {
                    Console.WriteLine("Simulação não iniciada.");
                }
            }


            break;

        case 3:
            if (simulacaoIniciada)
            {
                if (listaProdutosSimulados.Count() == 0)
                {
                    foreach (var produto in listaProdutos)
                    {
                        var produtoSimulado = new Produto
                        {
                            Id = produto.Id,
                            Nome = produto.Nome,
                            Preco = produto.Preco,
                            QuantidadeEstoque = produto.QuantidadeEstoque,
                        };

                        listaProdutosSimulados.Add(produtoSimulado);
                    }
                }

                Console.WriteLine("\nProdutos Simulados");

                Console.WriteLine("\nEsses são os produtos simulados do estoque: " +
                "\n\n1-ID: " + listaProdutosSimulados[0].Id +
                "\nNome: " + listaProdutosSimulados[0].Nome +
                "\nPreco: " + listaProdutosSimulados[0].Preco +
                "\nQuantidade: " + listaProdutosSimulados[0].QuantidadeEstoque +
                "\n\n2-ID: " + listaProdutosSimulados[1].Id +
                "\nNome: " + listaProdutosSimulados[1].Nome +
                "\nPreco: " + listaProdutosSimulados[1].Preco +
                "\nQuantidade: " + listaProdutosSimulados[1].QuantidadeEstoque +
                "\n\n3-ID: " + listaProdutosSimulados[2].Id +
                "\nNome: " + listaProdutosSimulados[2].Nome +
                "\nPreco: " + listaProdutosSimulados[2].Preco +
                "\nQuantidade: " + listaProdutosSimulados[2].QuantidadeEstoque);

                Console.Write("\nSelecione o ID do produto que você deseja simular: ");
                int codigoProd;

                while (!int.TryParse(Console.ReadLine(), out codigoProd))
                {
                    Console.WriteLine("O valor digitado é diferente do tipo inteiro.");
                }

                if (codigoProd <= 0 || codigoProd > listaProdutos.Count())
                {
                    Console.WriteLine("O ID digitado não existe.");
                    break;
                }

                var objprod = listaProdutosSimulados.FirstOrDefault(c => c.Id == codigoProd);

                if (objprod.QuantidadeEstoque <= 0)
                {
                    Console.WriteLine("Esse produto não está mais disponivel.");
                    break;
                }

                Console.Write("Digite a quantidade que você deseja simular: ");
                int qtdDigitada;
                while (!int.TryParse(Console.ReadLine(), out qtdDigitada) || qtdDigitada <= 0 || qtdDigitada > objprod.QuantidadeEstoque)
                {
                    Console.WriteLine("O valor digitado é diferente do tipo inteiro ou a quantidade digitada é igual ou menor que 0 ou é maior que a quantidade listada. Digite novamente: ");
                }

                int qtdEstoque = objprod.QuantidadeEstoque;
                int qtdsubtraida = SubtracaoDosProdutos(qtdDigitada, listaProdutosSimulados, codigoProd);
                Console.WriteLine("A quantidade do estoque ficaria igual à: " + qtdsubtraida);
                produtosSimulados = true;

            }
            else
            {
                Console.WriteLine("A simulação não foi iniciada, para continuar a simulação vá para a opção 2 e digite S.");
            }

            break;

        case 4:

            if (simulacaoIniciada && produtosSimulados)
            {
                Console.WriteLine("Estoque Simulado: " +
                "\n\n1-ID: " + listaProdutosSimulados[0].Id +
                "\nNome: " + listaProdutosSimulados[0].Nome +
                "\nPreco: " + listaProdutosSimulados[0].Preco +
                "\nQuantidade: " + listaProdutosSimulados[0].QuantidadeEstoque +
                "\n\n2-ID: " + listaProdutosSimulados[1].Id +
                "\nNome: " + listaProdutosSimulados[1].Nome +
                "\nPreco: " + listaProdutosSimulados[1].Preco +
                "\nQuantidade: " + listaProdutosSimulados[1].QuantidadeEstoque +
                "\n\n3-ID: " + listaProdutosSimulados[2].Id +
                "\nNome: " + listaProdutosSimulados[2].Nome +
                "\nPreco: " + listaProdutosSimulados[2].Preco +
                "\nQuantidade: " + listaProdutosSimulados[2].QuantidadeEstoque);
            }

            else if (simulacaoIniciada && produtosSimulados == false) 
            {
                Console.WriteLine("Estoque Simulado: " +
                "\n\n1-ID: " + listaProdutos[0].Id +
                "\nNome: " + listaProdutos[0].Nome +
                "\nPreco: " + listaProdutos[0].Preco +
                "\nQuantidade: " + listaProdutos[0].QuantidadeEstoque +
                "\n\n2-ID: " + listaProdutos[1].Id +
                "\nNome: " + listaProdutos[1].Nome +
                "\nPreco: " + listaProdutos[1].Preco +
                "\nQuantidade: " + listaProdutos[1].QuantidadeEstoque +
                "\n\n3-ID: " + listaProdutos[2].Id +
                "\nNome: " + listaProdutos[2].Nome +
                "\nPreco: " + listaProdutos[2].Preco +
                "\nQuantidade: " + listaProdutos[2].QuantidadeEstoque);
            }

            else
            {
                Console.WriteLine("Não tem nenhuma simulação ativa.");
            }

            break;

        case 5:

            if (simulacaoIniciada)
            {

                Console.Write("Confirmar as movimentações? (Digite S para sim e N para não)");
                string respostaConfirma = Console.ReadLine();

                if (respostaConfirma == "S")
                {
                    if (listaProdutosSimulados.Count() == listaProdutos.Count() && listaProdutos != listaProdutosSimulados)
                    {

                        listaProdutos[0].QuantidadeEstoque = listaProdutosSimulados[0].QuantidadeEstoque;
                        listaProdutos[1].QuantidadeEstoque = listaProdutosSimulados[1].QuantidadeEstoque;
                        listaProdutos[2].QuantidadeEstoque = listaProdutosSimulados[2].QuantidadeEstoque;

                        Console.WriteLine("O valores dos produtos vai ficar assim: ");

                        Console.WriteLine("Esses são os produtos disponiveis no estoque: " +
                        "\n\n1-ID: " + listaProdutos[0].Id +
                        "\nNome: " + listaProdutos[0].Nome +
                        "\nPreco: " + listaProdutos[0].Preco +
                        "\nQuantidade: " + listaProdutos[0].QuantidadeEstoque +
                        "\n\n2-ID: " + listaProdutos[1].Id +
                        "\nNome: " + listaProdutos[1].Nome +
                        "\nPreco: " + listaProdutos[1].Preco +
                        "\nQuantidade: " + listaProdutos[1].QuantidadeEstoque +
                        "\n\n3-ID: " + listaProdutos[2].Id +
                        "\nNome: " + listaProdutos[2].Nome +
                        "\nPreco: " + listaProdutos[2].Preco +
                        "\nQuantidade: " + listaProdutos[2].QuantidadeEstoque);

                        listaProdutosSimulados.Clear();
                        simulacaoIniciada = false;
                        produtosSimulados = false;
                    }
                    else
                    {
                        Console.WriteLine("Você não realizou uma movimentação, não houve alterações de quantidade.");
                    }
                }
                else if (respostaConfirma == "N")
                {
                    Console.WriteLine("Movimentação não confirmada, se quiser cancelar a simulação vá para a opção 6.");
                }
                else
                {
                    Console.WriteLine("Resposta inválida. Digite S ou N.");
                }
            }
            else
            {
                Console.WriteLine("Não tem nenhuma simulação ativa, vá para a opção 2 para iniciar uma.");
            }

            break;

        case 6:

            if (simulacaoIniciada)
            {
                listaProdutosSimulados.Clear();
                produtosSimulados = false;
                simulacaoIniciada = false;
                Console.WriteLine("Simulação cancelada. As movimentações realizadas foram limpadas, se quiser realizar uma nova vá para a opção 2.");
            }
            else
            {
                Console.WriteLine("Não tem nenhuma simulação ativa, vá para a opção 2 para iniciar uma.");
            }

            break;

        default:
            Console.WriteLine("Saindo do Programa.");
            break;
    }
} while (opcoes != 0);

static int SubtracaoDosProdutos(int qtdPedida, List<Produto>? listaProdutosSimulados, int id)
{
    var objProd = listaProdutosSimulados.FirstOrDefault(c => c.Id == id);
    int qtdSubtraida = objProd.QuantidadeEstoque - qtdPedida;
    objProd.QuantidadeEstoque = qtdSubtraida;
    return qtdSubtraida;
}


