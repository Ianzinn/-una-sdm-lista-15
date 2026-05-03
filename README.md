# GreenDrive Smart Grid & Lifecycle API

Ecossistema distribuído para gerenciamento do ciclo de vida de baterias de veículos elétricos — da fabricação à reciclagem ou reuso em redes de energia (Second Life) — com controle de telemetria e conformidade ambiental.

> Lista de Exercícios XV — Sistemas Distribuídos e Mobile | Centro Universitário UNA

## Tecnologias

| Tecnologia | Versão |
|---|---|
| .NET | 10.0 |
| ASP.NET Core WebAPI | 10.0 |
| Entity Framework Core | 10.0 |
| SQLite | — |
| Swagger / Swashbuckle | 10.x |

## Como executar

```bash
# Restaurar dependências
dotnet restore

# Rodar a API
dotnet run
```

Acesse o Swagger em: `http://localhost:5185/swagger`

---

## Arquitetura de Dados

```
Bateria ──< RegistroTelemetria
Bateria ──< OrdemReciclagem >── EstacaoCarga
```

| Entidade | Descrição |
|---|---|
| `Bateria` | Ativo principal — armazena número de série, capacidade e estado de saúde (SoH) |
| `EstacaoCarga` | Nó da rede — localização, tipo de carga e capacidade disponível |
| `RegistroTelemetria` | Pulso — leituras de temperatura e voltagem associadas a uma bateria |
| `OrdemReciclagem` | Fim de vida — solicitação de reciclagem vinculando bateria e estação |

---

## Endpoints

### Baterias — `api/Baterias`

| Método | Rota | Descrição |
|---|---|---|
| GET | `/api/Baterias` | Lista todas as baterias |
| GET | `/api/Baterias/{id}` | Retorna uma bateria pelo ID |
| POST | `/api/Baterias` | Cadastra uma nova bateria |
| PATCH | `/api/Baterias/{id}/saude` | Atualiza o SoH da bateria |
| DELETE | `/api/Baterias/{id}` | Remove uma bateria |

### Estações de Carga — `api/EstacoesCarga`

| Método | Rota | Descrição |
|---|---|---|
| GET | `/api/EstacoesCarga` | Lista todas as estações |
| GET | `/api/EstacoesCarga/{id}` | Retorna uma estação pelo ID |
| POST | `/api/EstacoesCarga` | Cadastra uma nova estação |
| PUT | `/api/EstacoesCarga/{id}` | Atualiza uma estação |
| DELETE | `/api/EstacoesCarga/{id}` | Remove uma estação |

### Telemetria — `api/Telemetria`

| Método | Rota | Descrição |
|---|---|---|
| GET | `/api/Telemetria` | Lista todos os registros de telemetria |
| GET | `/api/Telemetria/{id}` | Retorna um registro pelo ID |
| POST | `/api/Telemetria` | Registra uma leitura de telemetria |
| DELETE | `/api/Telemetria/{id}` | Remove um registro |

### Reciclagem — `api/Reciclagem`

| Método | Rota | Descrição |
|---|---|---|
| GET | `/api/Reciclagem` | Lista todas as ordens de reciclagem |
| GET | `/api/Reciclagem/{id}` | Retorna uma ordem pelo ID |
| POST | `/api/Reciclagem` | Cria uma ordem de reciclagem |
| DELETE | `/api/Reciclagem/{id}` | Remove uma ordem |

### Grid Intelligence — `api/intelligence`

| Método | Rota | Descrição |
|---|---|---|
| GET | `/api/intelligence/carbon-footprint` | Custo total de reciclagem agrupado por cidade |

---

## Regras de Negócio

### Monitoramento de Segurança (POST Telemetria)
- Valida se a bateria existe antes de registrar.
- Se `Temperatura > 85°C`, retorna **400 Bad Request** e exibe alerta no console:
  > `⚠ ALERTA DE SEGURANÇA: Risco térmico detectado na bateria {NumeroSerie}! Registro bloqueado para investigação.`

### Solicitação de Reciclagem (POST Reciclagem)
- Se `SaudeBateria > 60%`, retorna **400 Bad Request**:
  > `Bateria com saúde superior a 60%. Encaminhe para o programa de Reuso Doméstico (Second Life) em vez de reciclagem.`
- Se a estação for do tipo `Ultra-Rapida`, adiciona **R$ 250,00** ao `CustoProcessamento` como taxa ambiental.

### Regra de Ouro — Atualização de SoH (PATCH Baterias)
- Baterias com `SaudeBateria < 10%` são consideradas **inativas**.
- Tentar aumentar o SoH de uma bateria inativa retorna **409 Conflict** (suspeita de fraude de dados).

---

## Questão Teórica — Latência e Sistemas Distribuídos

### Contexto

O endpoint `GET /api/intelligence/carbon-footprint` simula **3 segundos de latência** para representar a resposta de um sensor IoT em campo via protocolo MQTT/HTTP lento.

### Impacto com 10.000 veículos simultâneos

Se 10.000 veículos tentassem reportar falhas ao mesmo tempo com esse modelo síncrono, o sistema sofreria:

1. **Esgotamento de threads** — o servidor ASP.NET segura cada requisição em aberto por 3 segundos. Com 10.000 conexões simultâneas, o pool de threads se esgota e novas requisições começam a ser rejeitadas por timeout.
2. **Degradação em cascata** — a fila de requisições pendentes cresce indefinidamente, aumentando o tempo de resposta para todos os clientes (*thundering herd problem*).
3. **Perda de dados críticos** — alertas de falha de bateria são urgentes. Atrasos de rede em picos de carga podem deixar eventos de segurança sem registro.

### Estratégia de mitigação: Mensageria com RabbitMQ

A solução é desacoplar a **ingestão** de dados da sua **persistência** usando uma fila de mensagens:

```
Veículo → [RabbitMQ Queue: telemetry.events] → Consumer Worker → Banco de Dados
```

- Cada veículo publica o evento na fila em milissegundos (*fire-and-forget*) e segue em frente.
- Workers assíncronos consomem e processam as mensagens no ritmo que o sistema suporta.
- A fila absorve picos de carga sem perda de dados e sem bloquear os publicadores.

### Complemento: Cache com Redis

Para leituras frequentes do estado atual das baterias (dashboard em tempo real), um cache Redis evitaria consultas repetidas ao banco, reduzindo a latência de leitura de centenas de milissegundos para sub-milissegundo.

**Conclusão:** Em sistemas distribuídos com alta concorrência e sensores IoT, o padrão **Event-Driven + Message Broker** (RabbitMQ/Kafka) é a estratégia mais eficaz para garantir resiliência, escalabilidade e ausência de perda de dados.

---

## Licença

Distribuído sob a licença MIT. Veja [LICENSE](LICENSE) para mais detalhes.
