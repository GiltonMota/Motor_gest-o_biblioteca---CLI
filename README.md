# Motor de Gestão de Biblioteca

Sistema de linha de comando (Console Application) desenvolvido em C# e .NET para gerenciar o acervo, usuários e empréstimos de uma biblioteca.

## 🎯 Problema e Solução
* **Problema:** Necessidade de controlar o fluxo de entrada e saída de livros, disponibilidade de exemplares e prazos de devolução de forma organizada.
* **Solução:** Aplicação console orientada a objetos que centraliza o cadastro de obras, leitores e regras de empréstimo.

## 🚀 Funcionalidades
- [ ] Cadastro e listagem de livros (título, autor, ISBN, disponibilidade)
- [ ] Cadastro e consulta de usuários/leitores
- [ ] Registro de empréstimo com validação de disponibilidade
- [ ] Registro de devolução e cálculo de status

## 🛠️ Tecnologias Utilizadas
* **Linguagem:** C#
* **Framework:** .NET (Console App)
* **Controle de Versão:** Git & GitHub

## 🏗️ Arquitetura e Organização
```text
MotorGestaoBiblioteca/
├── Models/       # Entidades de domínio (Livro, Usuario, Emprestimo)
├── Services/     # Regras de negócio e controle de operações
└── Program.cs    # Ponto de entrada e menu interativo do console
```

## ▶️ Como Executar o Projeto
1. Certifique-se de ter o [.NET SDK](https://dotnet.microsoft.com/pt-br/download/visual-studio-sdks) instalado.
2. Clone o repositório:
   ```bash
   git clone https://github.com/GiltonMota/Motor_gest-o_biblioteca---CLI
   ```
3. Acesse a pasta do projeto e execute:
   ```bash
   cd Motor_gestão_biblioteca - CLI
   dotnet run
   ```