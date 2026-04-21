# 💱 Rastreador de Moeda

Sistema automatizado de captura e disponibilização de cotações de moedas em tempo real, composto por um **RPA Worker** e uma **Web API RESTful**, ambos containerizados com Docker.

---

## 📐 Visão Geral da Solução

O sistema é dividido em dois serviços independentes:

| Serviço       | Tecnologia            | Responsabilidade                                  |
| ------------- | --------------------- | ------------------------------------------------- |
| `CurrencyRpa` | .NET 9 Worker Service | Busca cotações periodicamente e persiste no banco |
| `CurrencyApi` | .NET 9 Web API        | Expõe os dados coletados via endpoints REST       |

**Fonte de dados:** [AwesomeAPI](https://economia.awesomeapi.com.br) — API pública de cotações de moedas brasileiras.

**Moedas monitoradas:** USD → BRL, EUR → BRL, BTC → BRL

---

## 🏗️ Arquitetura

```
currency-tracker/
├── docker-compose.yml
├── CurrencyRpa/
│   ├── Dockerfile
│   ├── Workers/         # BackgroundService que orquestra o ciclo de coleta
│   ├── Services/        # Lógica de fetch com resiliência via Polly
│   ├── Data/            # DbContext (Entity Framework Core + SQLite)
│   └── Models/          # Entidades e DTOs da API externa
├── CurrencyApi/
│   ├── Dockerfile
│   ├── Controllers/     # Endpoints REST
│   ├── Services/        # Queries ao banco de dados
│   ├── Data/            # DbContext compartilhado
│   └── Models/          # Entidades
└── README.md
```

Os dois containers compartilham um **volume Docker** (`currency-data`) onde o arquivo SQLite é armazenado, permitindo que o RPA grave e a API leia do mesmo banco sem necessidade de um servidor de banco de dados externo.

---

## 🚀 Como Rodar o Projeto

### Pré-requisitos

- [Docker Desktop](https://www.docker.com/products/docker-desktop/) instalado e rodando

### Passos

1. Clone o repositório:

```bash
git clone https://github.com/seu-usuario/currency-tracker.git
cd currency-tracker
```

2. Suba os containers:

```bash
docker compose up --build
```

3. Aguarde as mensagens de inicialização. Em poucos segundos você verá:

```
rpa-1 | CurrencyWorker started.
rpa-1 | 3 quotes saved.
```

4. Acesse a API:

| Endpoint                                                | Descrição                                                                |
| ------------------------------------------------------- | ------------------------------------------------------------------------ |
| `GET http://localhost:5000/api/currency/latest`         | Cotação mais recente de cada moeda                                       |
| `GET http://localhost:5000/api/currency/history/{code}` | Histórico das últimas 50 cotações de uma moeda (ex: `USD`, `EUR`, `BTC`) |
| `http://localhost:5000/swagger`                         | Documentação interativa Swagger                                          |

---

## 🔧 Decisões Arquiteturais

### SQLite com volume compartilhado

Optei pelo SQLite como banco embutido para eliminar a necessidade de um terceiro container (PostgreSQL, MySQL, etc.), reduzindo a complexidade da infraestrutura. O volume Docker compartilhado entre os dois serviços resolve a comunicação entre eles de forma simples e eficaz.

### Polly para resiliência

O `CurrencyFetcherService` utiliza o Polly v8 com `ResiliencePipeline` configurado com retry exponencial (3 tentativas, delay de 2s com backoff). Isso garante que falhas temporárias de rede não derrubem o worker.

### Separação de responsabilidades

- **Worker**: única responsabilidade de coletar e persistir dados
- **API**: única responsabilidade de expor dados já coletados
- **Services**: isolam a lógica de negócio dos controllers e workers
- **Data/Models**: camadas compartilháveis e reutilizáveis

### Entity Framework Core com EnsureCreated

Para um desafio técnico, `EnsureCreated()` é suficiente e elimina a necessidade de gerenciar migrations. Em produção, usaria `Migrate()` com migrations versionadas.

---

## 🔮 O que Melhoraria com Mais Tempo

- **Migrations do EF Core** no lugar de `EnsureCreated()` para controle de versão do schema
- **Testes unitários** nos services com xUnit e Moq
- **Health checks** nos dois serviços para monitoramento via Docker
- **Banco de dados dedicado** (PostgreSQL) para maior robustez em produção
- **Configuração via variáveis de ambiente** no `docker-compose.yml` para intervalo de coleta, moedas monitoradas etc.
- **Paginação** no endpoint de histórico
