# ☕ Mokka Café — Sistema Integrado de Autoatendimento e Gestão

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core%20MVC-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![SQLite](https://img.shields.io/badge/SQLite-003B57?style=for-the-badge&logo=sqlite&logoColor=white)
![HTML5](https://img.shields.io/badge/HTML5-E34F26?style=for-the-badge&logo=html5&logoColor=white)
![CSS3](https://img.shields.io/badge/CSS3-1572B6?style=for-the-badge&logo=css3&logoColor=white)
![Figma](https://img.shields.io/badge/Figma-F24E1E?style=for-the-badge&logo=figma&logoColor=white)

> **Projeto Acadêmico — Universidade Nove de Julho (UNINOVE)**  
> Disciplina: *Projeto de Modelagem de Sistemas de Software* — Análise e Desenvolvimento de Sistemas (2026)  
> Orientador: *Prof. Leandro Fernandes da Mota*

---

## 📋 Sobre o Projeto

Desenvolvimento de plataforma web completa para cafeteria, integrando **totem de autoatendimento com programa de fidelidade (CPF)**, **monitor de pedidos para cozinha (KDS)** e **painel administrativo de gestão financeira, cardápio e estoque**. O sistema foi projetado para acelerar o fluxo de serviço de ponta a ponta — desde a entrada do pedido no totem até a preparação na cozinha — eliminando gargalos operacionais.

A construção envolveu engenharia de requisitos (funcionais e não funcionais), análise heurística de concorrentes, modelagem de processos de negócio (**BPMN**), prototipação UI/UX no **Figma** e desenvolvimento da aplicação web em **C# / ASP.NET Core MVC** com persistência em banco de dados **SQLite (`BD_cafeteria.db`)**.

---

## ⚙️ Fluxo Operacional e Responsabilidades

A arquitetura do **Mokka Café** organiza a operação em três perfis de acesso e três frentes técnicas de desenvolvimento:

### 1. Responsabilidades Operacionais por Perfil do Sistema

| Perfil / Módulo | Escopo Operacional | Principais Responsabilidades e Regras |
| :--- | :--- | :--- |
| **👤 Usuário / Cliente** *(Totem)* | Autoatendimento e Fidelidade | Escolher entre *Pedido Rápido* ou *Cliente Fidelidade* (CPF/Telefone), definir consumo (*Comer Aqui* ou *Para Levar*), personalizar itens/adicionais do cardápio digital, pagar via **PIX**, **Cartão** ou **Balcão**, acompanhar senha e utilizar recursos de acessibilidade (interface rebaixada, idiomas PT/EN/ES, retenção de carrinho e reset automático em 60s). |
| **👨‍🍳 Cozinha / Barista** *(KDS)* | Produção e Controle de Insumos | Gerenciar a fila de pedidos em tempo real (*Na Fila*, *Em Preparo*, *Pronto para Retirada*) com alertas visuais/sonoros e trava anti-erro, consultar fichas técnicas, controlar estoque mínimo de insumos (bloqueando itens indisponíveis no totem em < 1s), gerenciar funcionários e acompanhar compras/vendas da operação. |
| **🛠️ Administrador** *(Back-Office)* | Gestão Executiva e Cardápio | Monitorar o dashboard diário (faturamento, pedidos concluídos, fila e alertas de estoque), gerenciar o cadastro/edição/exclusão de produtos e combos com destaques promocionais, registrar logs automáticos de auditoria e exportar relatórios gerenciais (PDF/CSV). |

---

### 2. Equipe e Responsabilidades no Desenvolvimento (UNINOVE — ADS 2026)

| Integrante | RA | Área de Atuação | Responsabilidades no Projeto |
| :--- | :--- | :--- | :--- |
| **João Vitor do Nascimento Saravalli** | 925115398 | Back-End, Banco de Dados & Requisitos | Modelagem do banco relacional (**SQLite**), implementação da camada **DAO** e regras de negócio em **C# / ASP.NET Core MVC**, integração do fluxo de pedidos/pagamentos e levantamento de requisitos funcionais e não funcionais. |
| **Stephanie Lorrane da Silva Melo** | 925114433 | UI/UX Design & Front-End | Prototipação das telas no **Figma**, desenvolvimento das interfaces web (**Razor / HTML5 / CSS3**), responsividade do totem e painéis internos, e aplicação de critérios de acessibilidade e usabilidade. |
| **Débora Sampaio Mesquita de Carvalho** | 925114027 | Processos de Negócio & Documentação | Modelagem do fluxo operacional em **BPMN** (Totem, Cozinha e Barista), análise heurística de concorrência (53 critérios de IHC), validação das regras de negócio e estruturação da documentação técnica. |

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
