# 🚀 Reputation System API

Sistema de reputação com detecção de fraude desenvolvido em **C# com ASP.NET Core**, focado em simular cenários reais de avaliação de usuários e entidades, com regras de negócio avançadas.

---

## 📌 Sobre o Projeto

Este projeto implementa uma API responsável por gerenciar avaliações de usuários sobre entidades (empresas, produtos, serviços), utilizando um sistema de **score ponderado** e **reputação dinâmica**.

Diferente de sistemas simples baseados em média, aqui cada usuário possui um nível de confiança que impacta diretamente no resultado final das avaliações.

Além disso, o sistema inclui mecanismos de **detecção de comportamento suspeito**, reduzindo a influência de avaliações potencialmente fraudulentas.

---

## 🧠 Principais Conceitos Implementados

* ✔️ Score ponderado baseado na reputação do usuário
* ✔️ Sistema de reputação dinâmica (trust score)
* ✔️ Detecção de fraude baseada em comportamento
* ✔️ Redução de impacto de avaliações suspeitas
* ✔️ Arquitetura em camadas (API, Application, Domain, Infrastructure)
* ✔️ Uso de DTOs para comunicação segura
* ✔️ Validação de dados
* ✔️ Testes automatizados

---

## 🏗️ Arquitetura

O projeto segue uma estrutura inspirada em **Clean Architecture**:

```text
ReputationSystem
│
├── API                → Controllers (entrada HTTP)
├── Application        → Regras de negócio
├── Domain             → Entidades do sistema
├── Infrastructure     → Banco de dados (EF Core)
```

---

## ⚙️ Tecnologias Utilizadas

* .NET / C#
* ASP.NET Core Web API
* Entity Framework Core
* InMemory Database (para desenvolvimento)
* xUnit (testes)

---

## 🔥 Funcionalidades

### 👤 Usuários

* Criar usuário
* Consultar usuário por ID
* Listar usuários confiáveis (reputação > 2.0)

### 🏢 Entidades

* Criar entidade
* Consultar entidade por ID
* Visualizar score atual

### ⭐ Avaliações

* Criar avaliação com validação (rating de 1 a 5)
* Listar avaliações por entidade

---

## 🧠 Lógica de Score

O score não é uma média simples.

Cada avaliação possui um peso baseado na reputação do usuário:

```text
Score = Σ(rating * peso) / Σ(peso)
```

Usuários mais confiáveis têm maior influência no resultado final.

---

## 🚨 Detecção de Fraude

O sistema identifica padrões suspeitos, como:

* Múltiplas avaliações em curto período
* Comportamento fora do padrão

Quando detectado:

* A avaliação é marcada como suspeita
* O peso da avaliação é reduzido
* A reputação do usuário é penalizada

---

## 🧪 Testes

O projeto possui testes automatizados cobrindo:

* ✔️ Cálculo de score ponderado
* ✔️ Redução de impacto de avaliações suspeitas
* ✔️ Validação de dados (rating e entrada)

---

## ▶️ Como Executar

```bash
# Clonar repositório
git clone https://github.com/DiegoAndreLeffa/ReputationSystem.git

# Entrar na pasta
cd ReputationSystem

# Executar API
dotnet run --project ReputationSystem.API
```

A API estará disponível em:

```text
https://localhost:xxxx/swagger
```

---

## 📡 Endpoints Principais

### Avaliações

```text
POST   /api/review
GET    /api/review/entity/{entityId}
```

### Usuários

```text
POST   /api/user
GET    /api/user/{id}
GET    /api/user/trusted
```

### Entidades

```text
POST   /api/entity
GET    /api/entity/{id}
```

---

## 💡 Possíveis Melhorias Futuras

* Integração com banco de dados relacional (SQL Server ou PostgreSQL)
* Autenticação e autorização (JWT)
* Logs estruturados (Serilog)
* Processamento assíncrono com Background Services
* Dashboard para visualização de reputação

---

## 👨‍💻 Autor

Desenvolvido por Diego
Focado em backend, arquitetura e sistemas com regras de negócio reais.

---

## 📄 Licença

Este projeto é de uso educacional e para portfólio.
