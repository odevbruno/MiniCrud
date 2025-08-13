# 🗂 MiniCrud - Exemplo de Clean Architecture em C#

Um projeto simples de CRUD desenvolvido em **C#** para praticar **Clean Architecture**, **SOLID** e boas práticas de desenvolvimento.  
A persistência é feita em **arquivos locais (JSON)**, simulando um banco de dados.

---

## 🚀 Funcionalidades

- Criar cliente
- Listar clientes
- Buscar cliente por ID
- Atualizar cliente
- Deletar cliente

---

## 📂 Estrutura do Projeto

```markdown
MiniCrud/
src/
Core/
Entities/        # Entidades do domínio
Interfaces/      # Contratos de repositórios
UseCases/        # Casos de uso (lógica de aplicação)
Infrastructure/    # Implementações concretas (persistência em arquivo)
Program.cs           # Ponto de entrada do sistema

````

---

## 🛠 Tecnologias e Conceitos

- **.NET 8** (compatível com versões anteriores)
- **C# 12**
- **Clean Architecture**
- **SOLID**
- **Repository Pattern**
- **Injeção de Dependência**
- **Persistência em arquivos (JSON)**

---

## 📦 Como Executar

### 1️⃣ Clonar o repositório
```bash
git clone https://github.com/odevbruno/MiniCrud.git
cd MiniCrud
````

### 2️⃣ Restaurar dependências

```bash
dotnet restore
```

### 3️⃣ Executar

```bash
dotnet run
```

---

## 📖 Fluxo de Demonstração

O `Program.cs` executa um exemplo básico:

1. Cria um novo cliente.
2. Busca o cliente pelo ID.
3. Lista todos os clientes.
4. Atualiza o cliente.
5. Deleta o cliente.

📌 **Exemplo de saída no console**:

```
Cadastrando novo cliente: 3f8d...
Dados do novo cliente: Bruno Olv - (92) 9 8203-6244
Clientes Cadastrados: [...]
Cliente deletado: Sim
Novo cliente atualizado: oDevBruno - (92) 9 8203-6244
```

---

## 🧠 Boas Práticas Aplicadas

* **Separação de responsabilidades** (Clean Architecture)
* **Princípio da inversão de dependência** (DIP)
* **Repository Pattern** para abstração da persistência
* **Casos de uso isolados** para cada operação

---

## 📌 Próximos Passos

* Criar testes unitários (TDD)
* Expor funcionalidades via API REST (ASP.NET Core)
* Migrar persistência para banco de dados (PostgreSQL)

---

## 👨‍💻 Autor

Feito com 💙 por [BrunoOliveira](https://www.linkedin.com/odevbruno)
Se gostou, ⭐ no repositório e compartilha no LinkedIn!