# GreenDrive Smart Grid & Lifecycle API

API distribuída para gerenciamento do ciclo de vida de baterias de veículos elétricos.

## Tecnologias
- .NET 10 / ASP.NET Core WebAPI
- Entity Framework Core + SQLite
- Swagger / Swashbuckle

## Como executar

```bash
dotnet run
```

Acesse o Swagger em: `http://localhost:5000/swagger`

---

## Questão Teórica — Latência e Sistemas Distribuídos

### Contexto
O endpoint `GET /api/intelligence/carbon-footprint` simula uma latência de **3 segundos** para representar a resposta de um sensor IoT em campo via protocolo MQTT/HTTP lento.

### Impacto com 10.000 veículos simultâneos

Se 10.000 veículos tentassem reportar falhas ao mesmo tempo usando esse modelo síncrono, o sistema sofreria:

1. **Esgotamento de threads**: o servidor ASP.NET mantém cada requisição em espera por 3 segundos. Com 10.000 conexões simultâneas, o pool de threads seria saturado rapidamente, causando timeouts e rejeição de novas requisições.
2. **Degradação em cascata**: a fila de requisições pendentes cresceria indefinidamente, aumentando o tempo de resposta para todos os clientes (thundering herd problem).
3. **Perda de dados críticos**: falhas de bateria são eventos urgentes. Bloqueios de rede podem atrasar alertas de segurança em situações críticas.

### Estratégia de mitigação: Mensageria com RabbitMQ

A solução recomendada é desacoplar a ingestão de dados da sua persistência usando uma **fila de mensagens**:

```
Veículo → [RabbitMQ Queue: telemetry.events] → Consumer Worker → Banco de Dados
```

- Cada veículo publica seu evento na fila em milissegundos (fire-and-forget).
- Workers assíncronos consomem e processam as mensagens no ritmo que o sistema suporta.
- A fila absorve picos de carga sem perda de dados e sem bloquear os publicadores.

**Alternativa complementar — Cache com Redis:**  
Para leituras frequentes do estado atual das baterias (dashboard em tempo real), um cache Redis evitaria consultas repetidas ao banco, reduzindo a latência de leitura de centenas de milissegundos para sub-milissegundo.

**Conclusão:** Em sistemas distribuídos com alta concorrência e sensores IoT, o padrão **Event-Driven + Message Broker** (RabbitMQ/Kafka) é a estratégia mais eficaz para garantir resiliência, escalabilidade e ausência de perda de dados.
