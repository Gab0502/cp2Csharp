
# 💊 Sistema de Farmácia — CRUD .NET MVC + API + Oracle (EF Core)

## 🎯 Objetivo

Implementar um sistema **.NET C#** utilizando **MVC + API (CRUD)**, com:

* Telas **MVC** consumindo a **API**;
* **Login** com redirecionamento;
* Banco **Oracle via EF Core** (mapeamento, migração e uso real);
* **Layout simples e organizado**.

---

## 👥 Integrantes

| Nome                          | RM    
| -------------------- ---------| ----- 
| Guilherme Silva Dos Santos    | 551168 
| Gabriel Marquez Trevisan      | 99227

---


### Cadastros 

* Cliente
* Funcionário
* Fornecedor
* Produto
* *(Sugeridos)* Receita / Prescrição e Venda

---

## ⚙️ Estrutura mínima (obrigatória)

### Telas (CRUD completo)

1. **Cliente**
2. **Produto**
3. **Login** (com redirecionamento)

> Acrescente 1–2 entidades extras do tema para dar sentido ao domínio.

---

## 🧠 Regras de Negócio

* Medicamentos controlados **exigem receita**;
* Controlar **validade e lote** dos produtos;
* **Impedir venda** sem estoque disponível.

---

## 💾 Banco de Dados

* Banco: **Oracle Database**
* ORM: **Entity Framework Core (EF Core)**
* Funcionalidades:

  * Mapeamento de entidades;
  * Criação de migrações;
  * Uso real do banco na aplicação.

---

## 🧰 Tecnologias Utilizadas

* **.NET 8 / C#**
* **ASP.NET MVC**
* **Entity Framework Core**
* **Oracle Database**
* **Bootstrap** (para layout)
* **Swagger** (para documentação da API)

---

## 🚀 Passo a Passo para Rodar o Projeto

### 🔧 1. Clonar o repositório

```bash
git clone https://github.com/Gab0502/cp2Csharp
cd cp2Csharp
```

### 📦 2. Restaurar dependências

```bash
dotnet restore
```

### ⚙️ 3. Configurar conexão com o banco Oracle

No arquivo `appsettings.json`, edite a seção de conexão:

```json
"ConnectionStrings": {
  "DefaultConnection": "User Id=USUARIO;Password=SENHA;Data Source=SEU_ORACLE;"
}
```

### 🧱 4. Aplicar as migrações

```bash
dotnet ef database update
```

### ▶️ 5. Executar o projeto

```bash
dotnet run
```

A aplicação estará disponível em:

```
http://localhost:5000
```

