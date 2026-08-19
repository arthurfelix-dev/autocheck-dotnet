using System.Collections.Generic;
using AutoCheck.ConsoleApp.Models;

namespace AutoCheck.ConsoleApp.Services;

public class MotorVistoria
{

    public int CalcularPontuacaoItem(string status)
{
    if (status == "Bom")
    {
        return 10;
    }
    else if (status == "Regular")
    {
        return 5;
    }
    else
    {
        return 0;
    }
}

    public int CalcularPontuacao(Veiculo veiculo)
    {
        int pontuacao = 0;

        foreach (ItemVistoria item in veiculo.VistoriaRealizada)
        {
            pontuacao += CalcularPontuacaoItem(item.Status);
        }

        return pontuacao;
    }

    public int CalcularPontuacaoMaxima(Veiculo veiculo)
    {
        int quantidadeItens = 0;

        foreach (ItemVistoria item in veiculo.VistoriaRealizada)
        {
            quantidadeItens++;
        }

        return quantidadeItens * 10;
    }

    public double CalcularPercentual(Veiculo veiculo)
    {
        int pontuacaoObtida = CalcularPontuacao(veiculo);
        int pontuacaoMaxima = CalcularPontuacaoMaxima(veiculo);

        if (pontuacaoMaxima == 0)
        {
            return 0;
        }

        return ((double)pontuacaoObtida / pontuacaoMaxima) * 100;
    }

    public string ClassificarVeiculo(double percentual)
    {
        if (percentual >= 90)
        {
            return "Aprovado com Excelência";
        }
        else if (percentual >= 60)
        {
            return "Aprovado com Apontamentos";
        }
        else
        {
            return "Reprovado na Vistoria";
        }
    }

    public List<string> ObterPendencias(Veiculo veiculo, string status)
    {
        List<string> pendencias = new List<string>();

        foreach (ItemVistoria item in veiculo.VistoriaRealizada)
        {
            if (item.Status == status)
            {
                pendencias.Add(item.Nome);
            }
        }

        return pendencias;
    }

    public string ObterRecomendacao(string nomeItem, string status)
    {
        if (status == "Ruim")
        {
            if (nomeItem == "Nível de Óleo do Motor")
            {
                return "Realizar troca do óleo e verificar possíveis vazamentos.";
            }
            else if (nomeItem == "Bateria e Sistema Elétrico")
            {
                return "Realizar teste da bateria e revisar o sistema elétrico.";
            }
            else if (nomeItem == "Documentação Regularizada")
            {
                return "Regularizar a documentação do veículo antes da compra.";
            }
            else if (nomeItem == "Estepe e Macaco")
            {
                return "Repor ou reparar o estepe e verificar o funcionamento do macaco.";
            }
            else if (nomeItem == "Triângulo de Sinalização")
            {
                return "Repor o equipamento obrigatório de sinalização.";
            }
            else if (nomeItem == "Ar Condicionado Funcional")
            {
                return "Realizar diagnóstico e reparo do sistema de ar condicionado.";
            }
            else if (nomeItem == "Kit Transmissão/Corrente")
            {
                return "Realizar revisão ou substituição do kit de transmissão e corrente.";
            }
            else if (nomeItem == "Manetes de Freio/Embreagem")
            {
                return "Revisar ou substituir os manetes de freio e embreagem.";
            }
            else if (nomeItem == "Pezinho Lateral")
            {
                return "Revisar e reparar o sistema do pezinho lateral.";
            }
            else if (nomeItem == "Tacógrafo")
            {
                return "Realizar inspeção e manutenção do tacógrafo.";
            }
            else if (nomeItem == "Sistema de Freios a Ar")
            {
                return "Realizar revisão completa do sistema de freios a ar.";
            }
            else if (nomeItem == "Trava e Lona da Caçamba")
            {
                return "Reparar ou substituir os componentes da trava e lona da caçamba.";
            }

            return "Realizar reparo ou substituição do item antes da liberação.";
        }

        if (status == "Regular")
        {
            if (nomeItem == "Nível de Óleo do Motor")
            {
                return "Verificar o nível e realizar manutenção preventiva do óleo.";
            }
            else if (nomeItem == "Bateria e Sistema Elétrico")
            {
                return "Realizar revisão preventiva da bateria e do sistema elétrico.";
            }
            else if (nomeItem == "Ar Condicionado Funcional")
            {
                return "Realizar higienização e verificar o gás refrigerante.";
            }
            else if (nomeItem == "Estepe e Macaco")
            {
                return "Calibrar o estepe e verificar o funcionamento do macaco.";
            }
            else if (nomeItem == "Triângulo de Sinalização")
            {
                return "Verificar as condições do equipamento de sinalização.";
            }
            else
            {
                return "Realizar revisão preventiva do item.";
            }
        }

        return "Nenhuma manutenção necessária.";
    }
}