# Bootcamp DIO Avanade - Desenvolvimento C# com IA

Este repositório contém os projetos desenvolvidos durante o bootcamp de C# e Inteligência Artificial da DIO em parceria com a Avanade, focando nos fundamentos da linguagem C# e .NET.

## 📚 Projetos Desenvolvidos

### 1. ExemplosFundamentos
**Descrição:** Projeto introdutório demonstrando os conceitos fundamentais da linguagem C#.

**Funcionalidades:**
- Implementação da classe [`Pessoa`](ExemplosFundamentos/ExemploFundamentos.Common/Models/Pessoa.cs) com propriedades básicas
- Classe [`Calculadora`](ExemplosFundamentos/ExemploFundamentos.Common/Models/Calculadora.cs) com operações matemáticas básicas
- Uso de modificadores `out` em métodos
- Estrutura de projeto modular

**Tecnologias:** .NET 8.0, C#

### 2. ExemploExceptions
**Descrição:** Demonstração do tratamento de exceções em C# através de leitura de arquivos.

**Funcionalidades:**
- Tratamento de [`FileNotFoundException`](ExemploExceptions/ExemploExceptions/Program.cs)
- Tratamento de `DirectoryNotFoundException`
- Uso de blocos `try-catch-finally`
- Leitura de arquivos do sistema

**Tecnologias:** .NET 8.0, C#

### 3. DesafioEstacionamento
**Descrição:** Sistema de gerenciamento de estacionamento com funcionalidades completas de controle de veículos.

**Funcionalidades:**
- Classe [`Estacionamento`](DesafioEstacionamento/DesafioEstacionamento/Models/Estacionamento.cs) para gerenciar veículos
- Adicionar e remover veículos do estacionamento
- Cálculo automático de valores baseado em tempo de permanência
- Validação de placas de veículos
- Interface de usuário via console
- Sistema de menu interativo

**Tecnologias:** .NET 8.0, C#

## 🛠️ Estrutura dos Projetos

Cada projeto segue a estrutura padrão do .NET:
- **Models/**: Classes de domínio e lógica de negócio
- **UI/**: Interfaces de usuário (quando aplicável)
- **bin/**: Arquivos binários compilados
- **obj/**: Arquivos temporários de compilação

## 🚀 Como Executar

### Pré-requisitos
- .NET 8.0 SDK instalado

### Executando os projetos

1. **Clone o repositório:**
```bash
git clone https://github.com/glorylaflare/bootcamp-avanade-ai-csharp.git
```

2. **Navegue até o diretório do projeto desejado:**
```bash
cd DesafioEstacionamento/DesafioEstacionamento
# ou
cd ExemploExceptions/ExemploExceptions
# ou
cd ExemplosFundamentos/ExemploFundamentos
```

3. **Execute o projeto:**
```bash
dotnet run
```

## 📖 Conceitos Aprendidos

- **Fundamentos do C#**: Classes, propriedades, métodos, modificadores de acesso
- **Tratamento de Exceções**: Try-catch-finally, tipos específicos de exceções
- **Estruturas de Dados**: Listas, manipulação de coleções
- **Programação Orientada a Objetos**: Encapsulamento, construtores
- **Entrada e Saída**: Manipulação de arquivos, interação via console
- **Validação de Dados**: Verificação de entrada do usuário

## 🎯 Objetivos do Bootcamp

- Dominar os fundamentos da linguagem C#
- Compreender os conceitos de POO aplicados ao C#
- Implementar tratamento adequado de exceções
- Desenvolver aplicações console robustas
- Preparar base para desenvolvimento com IA usando .NET

## 📝 Licença

Este projeto está sob a licença MIT.

---

**Desenvolvido durante o Bootcamp DIO Avanade - 2025**