# Sistema Bancário

Aplicativo de computador que simula um banco, feito em C# com WPF, Entity Framework Core e SQLite. Projeto acadêmico (Ciência da Computação, UVV).

## O que ele faz

- Cadastro e login. A senha fica guardada como hash (PBKDF2, com um salt por usuário).
- Depósito, saque e transferência para outro usuário. Saque e transferência conferem o saldo antes.
- Histórico da conta. A transferência aparece para quem enviou e para quem recebeu.
- Simulação de quanto o saldo rende a 1% ao mês, com ou sem aporte mensal.
- Tela de administração com a lista de contas e busca por nome ou número.

## Como rodar

Precisa de Windows e do SDK do .NET 9.

```bash
git clone https://github.com/da6zin/SistemaBancarioWPF.git
cd SistemaBancarioWPF
dotnet run
```

O banco (`banco_final.db`) é criado sozinho na primeira vez.

## Organização

```
Model/      Usuario, ContaBancaria e Transacao
Data/       BancoContext (Entity Framework Core)
Service/    regras de login e de conta
Helpers/    senha, valores em reais e conversão para DTO
*.xaml      telas
```

## Limitação conhecida

A tela de administração abre pela tela de login sem pedir senha.
