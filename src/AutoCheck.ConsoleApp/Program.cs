using System;
using System.Collections.Generic;
using AutoCheck.ConsoleApp.Models;
using AutoCheck.ConsoleApp.Services;

namespace AutoCheck.ConsoleApp;

public class Program
{
    public static void Main(string[] args)
    {
        List<Veiculo> vistorias = new List<Veiculo>();
        MotorVistoria motor = new MotorVistoria();

        bool continuar = true;

        while (continuar)
        {
            ExibirMenu();

            string opcao = Console.ReadLine() ?? "";

            switch (opcao)
            {
                case "1":
                    RealizarNovaVistoria(vistorias);
                    break;

                case "2":
                    ExibirRelatorio(vistorias, motor);
                    break;

                case "0":
                    continuar = false;
                    Console.WriteLine();
                    Console.WriteLine("Encerrando o AutoCheck...");
                    Console.WriteLine("Obrigado por utilizar o sistema!");
                    break;

                default:
                    Console.WriteLine();
                    Console.WriteLine("Opção inválida. Escolha 1, 2 ou 0.");
                    break;
            }
        }
    }

    static void ExibirMenu()
    {
        Console.Clear();

        Console.WriteLine("===================================================================");
        Console.WriteLine("                 AUTOCHECK .NET - MOTOR DE VISTORIA");
        Console.WriteLine("===================================================================");
        Console.WriteLine();
        Console.WriteLine("1 - Realizar Nova Vistoria");
        Console.WriteLine("2 - Exibir Relatório das Vistorias");
        Console.WriteLine("0 - Sair");
        Console.WriteLine();
        Console.Write("Digite uma opção: ");
    }

    static void RealizarNovaVistoria(List<Veiculo> vistorias)
    {
        Console.Clear();

        Console.WriteLine("===================================================================");
        Console.WriteLine("                    NOVA VISTORIA");
        Console.WriteLine("===================================================================");
        Console.WriteLine();

        int tipo = LerInteiro(
            "Tipo de veículo:\n" +
            "1 - Carro\n" +
            "2 - Moto\n" +
            "3 - Caminhão\n" +
            "\nEscolha: ",
            1,
            3
        );

        Console.WriteLine();
        Console.WriteLine("> DADOS DO VEÍCULO");
        Console.WriteLine();

        string marca = LerTexto("Marca: ");
        string modelo = LerTexto("Modelo: ");
        int ano = LerInteiro("Ano: ", 1900, 2100);
        double quilometragem = LerDouble("Quilometragem (km): ");

        Veiculo veiculo;

        switch (tipo)
        {
            case 1:
                int quantidadePortas = LerInteiro(
                    "Quantidade de portas: ",
                    2,
                    10
                );

                veiculo = new Carro(
                    marca,
                    modelo,
                    ano,
                    quilometragem,
                    quantidadePortas
                );

                break;

            case 2:
                int cilindradas = LerInteiro(
                    "Cilindradas: ",
                    1,
                    10000
                );

                veiculo = new Moto(
                    marca,
                    modelo,
                    ano,
                    quilometragem,
                    cilindradas
                );

                break;

            default:
                int quantidadeEixos = LerInteiro(
                    "Quantidade de eixos: ",
                    1,
                    20
                );

                double capacidadeCarga = LerDouble(
                    "Capacidade de carga (toneladas): "
                );

                veiculo = new Caminhao(
                    marca,
                    modelo,
                    ano,
                    quilometragem,
                    quantidadeEixos,
                    capacidadeCarga
                );

                break;
        }

        Console.WriteLine();
        Console.WriteLine("===================================================================");
        Console.WriteLine("                    CHECKLIST DE VISTORIA");
        Console.WriteLine("===================================================================");
        Console.WriteLine();

        List<string> checklist = veiculo.ObterChecklistObrigatorio();

        foreach (string item in checklist)
        {
            Console.WriteLine($"Item: {item}");

            string status = LerStatus();

            veiculo.AdicionarItemVistoriado(item, status);

            Console.WriteLine();
        }

        vistorias.Add(veiculo);

        Console.WriteLine("===================================================================");
        Console.WriteLine("Vistoria registrada com sucesso!");
        Console.WriteLine("===================================================================");
        Console.WriteLine();

        Console.WriteLine("Pressione ENTER para voltar ao menu.");
        Console.ReadLine();
    }

    static void ExibirRelatorio(
        List<Veiculo> vistorias,
        MotorVistoria motor)
    {
        Console.Clear();

        Console.WriteLine("===================================================================");
        Console.WriteLine("                 RELATÓRIO DAS VISTORIAS");
        Console.WriteLine("===================================================================");
        Console.WriteLine();

        if (vistorias.Count == 0)
        {
            Console.WriteLine("Nenhuma vistoria realizada até o momento.");
            Console.WriteLine();
            Console.WriteLine("Pressione ENTER para voltar ao menu.");
            Console.ReadLine();
            return;
        }

        int numeroVistoria = 1;

        foreach (Veiculo veiculo in vistorias)
        {
            ExibirRelatorioVeiculo(
                veiculo,
                motor,
                numeroVistoria,
                vistorias.Count
            );

            numeroVistoria++;
        }

        Console.WriteLine();
        Console.WriteLine("===================================================================");
        Console.WriteLine("                 FIM DO PROCESSAMENTO DE VISTORIAS");
        Console.WriteLine("===================================================================");
        Console.WriteLine();

        Console.WriteLine("Pressione ENTER para voltar ao menu.");
        Console.ReadLine();
    }

    static void ExibirRelatorioVeiculo(
        Veiculo veiculo,
        MotorVistoria motor,
        int numeroVistoria,
        int totalVistorias)
    {
        int pontuacao = motor.CalcularPontuacao(veiculo);
        int pontuacaoMaxima = motor.CalcularPontuacaoMaxima(veiculo);
        double percentual = motor.CalcularPercentual(veiculo);
        string classificacao = motor.ClassificarVeiculo(percentual);

        Console.WriteLine($"[{numeroVistoria}/{totalVistorias}] PROCESSANDO VISTORIA");
        Console.WriteLine("-------------------------------------------------------------------");

        Console.WriteLine("> DADOS DO VEÍCULO:");
        Console.WriteLine($"  - Tipo: {ObterTipoVeiculo(veiculo)}");
        Console.WriteLine($"  - Marca: {veiculo.Marca}");
        Console.WriteLine($"  - Modelo: {veiculo.Modelo}");
        Console.WriteLine($"  - Ano: {veiculo.Ano}");
        Console.WriteLine($"  - Quilometragem: {veiculo.Quilometragem:N1} km");

        ExibirDadosEspecificos(veiculo);

        Console.WriteLine();
        Console.WriteLine(
            $"> AVALIAÇÃO DOS ITENS INSPECIONADOS " +
            $"({veiculo.VistoriaRealizada.Count} ITENS):"
        );

        foreach (ItemVistoria item in veiculo.VistoriaRealizada)
        {
            int pontos = motor.CalcularPontuacaoItem(item.Status);
            string simbolo = ObterSimbolo(item.Status);

            Console.WriteLine(
                $"  [{simbolo}] {item.Nome} - " +
                $"Status: {item.Status} ({pontos} pts)"
            );
        }

        Console.WriteLine();
        Console.WriteLine("> RESUMO DA PONTUAÇÃO:");
        Console.WriteLine(
            $"  - Pontuação Atingida: {pontuacao} " +
            $"de {pontuacaoMaxima} pontos possíveis"
        );

        Console.WriteLine(
            $"  - Percentual de Aprovação: {percentual:F1}%"
        );

        Console.WriteLine(
            $"  - Classificação Final: [ {classificacao.ToUpper()} ]"
        );

        ExibirPendencias(veiculo, motor);

        Console.WriteLine();
        Console.WriteLine("-------------------------------------------------------------------");
        Console.WriteLine();
    }

    static void ExibirDadosEspecificos(Veiculo veiculo)
    {
        if (veiculo is Carro carro)
        {
            Console.WriteLine(
                $"  - Atributo Específico: {carro.QuantidadePortas} portas"
            );
        }
        else if (veiculo is Moto moto)
        {
            Console.WriteLine(
                $"  - Atributo Específico: {moto.Cilindradas} cilindradas"
            );
        }
        else if (veiculo is Caminhao caminhao)
        {
            Console.WriteLine(
                $"  - Atributo Específico: {caminhao.QuantidadeEixos} eixos"
            );

            Console.WriteLine(
                $"  - Capacidade de Carga: " +
                $"{caminhao.CapacidadeCargaToneladas:F1} toneladas"
            );
        }
    }

    static void ExibirPendencias(
        Veiculo veiculo,
        MotorVistoria motor)
    {
        List<string> itensRuins =
            motor.ObterPendencias(veiculo, "Ruim");

        List<string> itensRegulares =
            motor.ObterPendencias(veiculo, "Regular");

        Console.WriteLine();
        Console.WriteLine(
            "> RELATÓRIO DE MANUTENÇÃO E " +
            "RECOMENDAÇÕES DA OFICINA:"
        );

        Console.WriteLine();

        if (itensRuins.Count > 0)
        {
            Console.WriteLine(
                "  [X] ITENS CRÍTICOS / REPROVADOS " +
                "(AÇÃO IMEDIATA):"
            );

            foreach (string nomeItem in itensRuins)
            {
                string recomendacao =
                    motor.ObterRecomendacao(nomeItem, "Ruim");

                Console.WriteLine(
                    $"      - {nomeItem}: {recomendacao}"
                );
            }

            Console.WriteLine();
        }

        if (itensRegulares.Count > 0)
        {
            Console.WriteLine(
                "  [!] ITENS DE ATENÇÃO " +
                "(REVISÃO PREVENTIVA):"
            );

            foreach (string nomeItem in itensRegulares)
            {
                string recomendacao =
                    motor.ObterRecomendacao(nomeItem, "Regular");

                Console.WriteLine(
                    $"      - {nomeItem}: {recomendacao}"
                );
            }

            Console.WriteLine();
        }

        if (itensRuins.Count == 0 &&
            itensRegulares.Count == 0)
        {
            Console.WriteLine(
                "  [OK] Nenhuma pendência mecânica identificada."
            );

            Console.WriteLine(
                "       Veículo liberado para operação!"
            );
        }
    }

    static string LerStatus()
    {
        bool statusValido = false;
        string status = "";

        while (!statusValido)
        {
            Console.WriteLine("Escolha o status:");
            Console.WriteLine("1 - Bom");
            Console.WriteLine("2 - Regular");
            Console.WriteLine("3 - Ruim");
            Console.Write("Status: ");

            string opcao = Console.ReadLine() ?? "";

            switch (opcao)
            {
                case "1":
                    status = "Bom";
                    statusValido = true;
                    break;

                case "2":
                    status = "Regular";
                    statusValido = true;
                    break;

                case "3":
                    status = "Ruim";
                    statusValido = true;
                    break;

                default:
                    Console.WriteLine(
                        "Status inválido. Escolha 1, 2 ou 3."
                    );

                    Console.WriteLine();
                    break;
            }
        }

        return status;
    }

    static string ObterSimbolo(string status)
    {
        if (status == "Bom")
        {
            return "OK";
        }
        else if (status == "Regular")
        {
            return "!";
        }
        else
        {
            return "X";
        }
    }

    static string ObterTipoVeiculo(Veiculo veiculo)
    {
        if (veiculo is Carro)
        {
            return "Carro";
        }
        else if (veiculo is Moto)
        {
            return "Moto";
        }
        else if (veiculo is Caminhao)
        {
            return "Caminhão";
        }

        return "Veículo";
    }

    static string LerTexto(string mensagem)
    {
        string valor = "";

        while (valor.Trim() == "")
        {
            Console.Write(mensagem);
            valor = Console.ReadLine() ?? "";

            if (valor.Trim() == "")
            {
                Console.WriteLine("Este campo não pode ficar vazio.");
            }
        }

        return valor;
    }

    static int LerInteiro(
        string mensagem,
        int minimo,
        int maximo)
    {
        int valor;
        bool valido = false;

        do
        {
            Console.Write(mensagem);

            string entrada = Console.ReadLine() ?? "";

            if (int.TryParse(entrada, out valor))
            {
                if (valor >= minimo && valor <= maximo)
                {
                    valido = true;
                }
                else
                {
                    Console.WriteLine(
                        $"Digite um valor entre {minimo} e {maximo}."
                    );
                }
            }
            else
            {
                Console.WriteLine("Digite um número inteiro válido.");
            }

        } while (!valido);

        return valor;
    }

    static double LerDouble(string mensagem)
    {
        double valor;
        bool valido = false;

        do
        {
            Console.Write(mensagem);

            string entrada = Console.ReadLine() ?? "";

            entrada = entrada.Replace(',', '.');

            if (double.TryParse(
                entrada,
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out valor))
            {
                if (valor >= 0)
                {
                    valido = true;
                }
                else
                {
                    Console.WriteLine(
                        "Digite um valor maior ou igual a zero."
                    );
                }
            }
            else
            {
                Console.WriteLine("Digite um número válido.");
            }

        } while (!valido);

        return valor;
    }
}
