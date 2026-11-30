# ☕ Mokka Café — Sistema Integrado de Autoatendimento e Gestão

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core%20MVC-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![SQLite](https://img.shields.io/badge/SQLite-003B57?style=for-the-badge&logo=sqlite&logoColor=white)
![HTML5](https://img.shields.io/badge/HTML5-E34F26?style=for-the-badge&logo=html5&logoColor=white)
![CSS3](https://img.shields.io/badge/CSS3-1572B6?style=for-the-badge&logo=css3&logoColor=white)
![Figma](https://img.shields.io/badge/Figma-F24E1E?style=for-the-badge&logo=figma&logoColor=white)

> **Projeto Acadêmico — Universidade Nove de Julho (UNINOVE)**  
> Disciplina: *Projeto e Modelagem de Sistemas de Software* — Análise e Desenvolvimento de Sistemas (2026)

---

## 📋 Sobre o Projeto

Desenvolvimento de plataforma web completa para cafeteria, integrando **totem de autoatendimento com programa de fidelidade (CPF)**, **monitor de pedidos para cozinha (KDS)** e **painel administrativo de gestão financeira, cardápio e estoque**. O sistema foi projetado para acelerar o fluxo de serviço de ponta a ponta — desde a entrada do pedido no totem até a preparação na cozinha — eliminando gargalos operacionais.

A construção envolveu engenharia de requisitos (funcionais e não funcionais), análise heurística de concorrentes, modelagem de processos de negócio (**BPMN**), prototipação UI/UX no **Figma** e desenvolvimento da aplicação web em **C# / ASP.NET Core MVC** com persistência em banco de dados **SQLite (`BD_cafeteria.db`)**.

---

## ✨ Principais Funcionalidades

### 🛒 Módulo do Cliente (Totem de Autoatendimento)
- **Identificação e Fidelidade:** Opção de *Pedido Rápido* sem cadastro ou login via **CPF/Telefone** no *Clube de Vantagens* para acúmulo de pontos e resgate de descontos.
- **Modalidade de Consumo:** Seleção entre *"Comer Aqui"* (bandeja no local) ou *"Para Levar"* (embalagem para viagem).
- **Cardápio Digital Interativo:** Navegação por categorias (*Combos, Cafés Quentes, Bebidas Geladas, Salgados, Sobremesas*) com personalização de itens e adicionais.
- **Checkout e Pagamento:** Integração simulada de pagamento via **PIX no Totem**, **Cartão** ou **Pagamento no Balcão (Dinheiro)**, gerando senha de acompanhamento (ex: `#1168`).
- **Acessibilidade e Resiliência:** Modo de acessibilidade com reposicionamento da interface para a metade inferior da tela, preservação do carrinho em caso de falha no pagamento, suporte multilíngue (PT/EN/ES) e reset automático após 60 segundos de inatividade.

### 👨‍🍳 Módulo da Cozinha (KDS — Kitchen Display System)
- **Monitor de Pedidos em Tempo Real:** Quadro operacional dividido em *Na Fila*, *Em Preparo* e *Pronto para Retirada*, com alertas visuais/sonoros de tempo de espera e trava contra toques acidentais.
- **Catálogo Técnico:** Fichas técnicas com ingredientes, tempo estimado de preparo e disponibilidade de itens.
- **Gestão de Insumos e Equipe:** Controle de estoque mínimo de insumos (bloqueio automático de itens indisponíveis no totem), cadastro de funcionários e dashboard de vendas/compras.

### 🛠️ Módulo Administrativo (Back-Office)
- **Dashboard Executivo:** Indicadores de faturamento diário, pedidos concluídos, pedidos em fila e alertas críticos de estoque.
- **Gerenciamento de Cardápio:** CRUD completo de produtos e combos com definição de preços, categorias, imagens, destaques promocionais e log de auditoria de alterações.
- **Controle de Pedidos e Relatórios:** Acompanhamento macro da operação e exportação de dados gerenciais.

---

## 🏗️ Arquitetura do Projeto

O repositório segue o padrão arquitetural **MVC (Model-View-Controller)** com camada de acesso a dados (**DAO**):

```text
Projeto-AutoAtendimento-Cafeteria/
├── Controllers/       # Controladores de fluxo (Totem, Cozinha, Admin e Autenticação)
├── Dao/               # Data Access Objects para consultas e transações SQL
├── Data/              # Contexto e configuração de conexão com o banco
├── Models/            # Entidades de domínio (Produto, Pedido, Cliente, Insumo, Usuário)
├── Views/             # Interfaces Razor/HTML para Totem, Cozinha e Painel Admin
├── wwwroot/           # Arquivos estáticos (CSS, imagens, scripts)
├── BD_cafeteria.db    # Banco de dados relacional SQLite
└── Program.cs         # Configuração inicial e rotas da aplicação ASP.NET Core
