# AutoCheck .NET

Sistema de vistoria veicular desenvolvido em C# com .NET.

O projeto tem como objetivo realizar vistorias em veículos, registrar os resultados dos itens avaliados, calcular a pontuação e apresentar um relatório final.

## Funcionalidades

O sistema possui um menu principal com as seguintes opções:

- Realizar uma nova vistoria;
- Exibir o relatório das vistorias realizadas;
- Encerrar o sistema.

Durante uma vistoria, o usuário pode cadastrar diferentes tipos de veículos:

- Carro;
- Moto;
- Caminhão.

Cada veículo possui informações próprias e uma lista de itens de vistoria.

## Estrutura do projeto

```text
autocheck-dotnet/
│
├── src/
│   └── AutoCheck.ConsoleApp/
│       ├── Models/
│       │   ├── ItemVistoria.cs
│       │   ├── Veiculo.cs
│       │   ├── Carro.cs
│       │   ├── Moto.cs
│       │   └── Caminhao.cs
│       │
│       ├── Services/
│       │   └── MotorVistoria.cs
│       │
│       ├── Program.cs
│       └── AutoCheck.ConsoleApp.csproj
│
├── .gitignore
└── README.md

## Regras de Pontuação

Cada item da vistoria recebe uma pontuação de acordo com seu status:

- **Bom:** 10 pontos
- **Regular:** 5 pontos
- **Ruim:** 0 pontos

A pontuação máxima é calculada considerando a quantidade de itens avaliados.

O percentual da vistoria é calculado pela seguinte fórmula:

```text
Percentual = (Pontuação obtida / Pontuação máxima) × 100