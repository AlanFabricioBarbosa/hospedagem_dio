# Sistema de Hospedagem de Hotel em C#

## Descrição do Projeto

Este projeto é uma aplicação de console desenvolvida em C# como solução para um desafio de programação. O objetivo é simular um sistema simples de reserva de hotel, aplicando conceitos fundamentais de **Programação Orientada a Objetos (POO)**.

O sistema gerencia hóspedes, suítes e reservas, calculando o valor total da estadia e aplicando descontos com base em regras de negócio específicas.

## Funcionalidades

-   **Cadastro de Suítes**: Permite definir o tipo da suíte, sua capacidade máxima de hóspedes e o valor da diária.
-   **Cadastro de Hóspedes**: Representa os hóspedes através de uma lista de objetos.
-   **Criação de Reserva**: Associa uma suíte e uma lista de hóspedes a uma reserva por um determinado número de dias.
-   **Cálculo do Valor Total**: Calcula o custo da hospedagem com base no valor da diária e na quantidade de dias.
-   **Regra de Desconto**: Concede um **desconto de 10%** caso a reserva seja para um período **maior que 10 dias**.
-   **Validação de Capacidade**: Garante que o número de hóspedes não exceda a capacidade da suíte cadastrada.

## Tecnologias Utilizadas

-   C#**: Linguagem de programação principal.
-   .NET**: Plataforma de desenvolvimento utilizada para criar a aplicação de console.
-   Firebase Studio

## Estrutura e Lógica do Código

O projeto está estruturado em três classes principais, que representam as entidades do domínio, e uma classe `Program` que orquestra a execução.

### Models/Pessoa.cs

Representa um hóspede. É uma classe simples que contém as propriedades:
-   `Nome` (string): Primeiro nome do hóspede.
-   `Sobrenome` (string): Sobrenome do hóspede.
-   `NomeCompleto` (propriedade computada): Retorna o nome completo do hóspede.

### Models/Suite.cs

Representa uma suíte do hotel. Suas propriedades definem suas características:
-   `TipoSuite` (string): O tipo da suíte (ex: "Premium", "Standard").
-   `Capacidade` (int): A quantidade máxima de pessoas que a suíte pode acomodar.
-   `ValorDiaria` (decimal): O custo da suíte por um dia.

### Models/Reserva.cs

Esta é a classe central que conecta `Pessoa` e `Suite`. Ela contém a lógica de negócio principal.
-   **Propriedades**:
    -   `Hospedes` (List<Pessoa>): Uma lista com todos os hóspedes da reserva.
    -   `Suite` (Suite): A suíte que foi reservada.
    -   `DiasReservados` (int): A duração da estadia.
-   **Métodos Principais**:
    -   `CadastrarHospedes(List<Pessoa> hospedes)`: Associa uma lista de hóspedes à reserva. Antes de cadastrar, este método **valida** se o número de hóspedes não ultrapassa a `Capacidade` da suíte. Caso ultrapasse, uma exceção é lançada para evitar uma reserva inválida.
    -   `CalcularValorDiaria()`: Este método contém a regra de negócio para o cálculo do preço. Primeiro, ele calcula o valor bruto (`DiasReservados * Suite.ValorDiaria`). Em seguida, verifica se `DiasReservados` é maior que 10. Se for, aplica um desconto de 10% sobre o valor total.

### Program.cs

É o ponto de entrada da aplicação. Este arquivo é responsável por:
1.  Instanciar objetos das classes `Pessoa` e `Suite`.
2.  Criar um ou mais objetos `Reserva`.
3.  Executar os métodos para cadastrar a suíte e os hóspedes.
4.  Chamar os métodos de cálculo e exibir os resultados formatados no console, demonstrando os diferentes cenários (com e sem desconto).
