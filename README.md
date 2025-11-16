# RabbitMQ Sender & Receiver (.NET 8 + RabbitMQ.Client 7.2.0)

Este repositório contém dois projetos **console** em .NET:

- `Sender` → envia mensagens para uma fila no RabbitMQ
- `Receiver` → lê as mensagens dessa fila

A comunicação é feita usando o protocolo **AMQP** através do pacote **RabbitMQ.Client 7.2.0**, utilizando a **nova API assíncrona** (`CreateConnectionAsync`, `CreateChannelAsync`, `QueueDeclareAsync`, `BasicPublishAsync`, `AsyncEventingBasicConsumer`, etc.).

---

## 🧠 Como funciona (visão geral)

1. **RabbitMQ** é um message broker:

   - Ele mantém filas (queues).
   - Aplicações podem **publicar** mensagens em filas.
   - Outras aplicações podem **consumir** essas mensagens depois.

2. **Sender (produtor)**:

   - Abre uma conexão com o RabbitMQ.
   - Cria um canal (channel).
   - Garante que a fila `hello` exista (`QueueDeclareAsync`).
   - Lê mensagens digitadas no console.
   - Para cada mensagem, envia para a fila `hello` usando `BasicPublishAsync`.

3. **Receiver (consumidor)**:

   - Abre a mesma conexão (host/porta/credenciais).
   - Também garante que a fila `hello` exista.
   - Cria um `AsyncEventingBasicConsumer`.
   - Fica escutando a fila `hello` com `BasicConsumeAsync`.
   - Sempre que chega uma mensagem, o evento `Received` é disparado e a mensagem é exibida no console.

4. **Fluxo**:
   - Você digita algo no console do `Sender`.
   - A mensagem vai para a fila `hello` no RabbitMQ.
   - O `Receiver` está “ouvindo” essa fila e mostra a mensagem na tela quando ela chega.

---

## ✅ Requisitos

- **.NET 8 SDK**
- **Docker** (para subir o RabbitMQ rapidamente)
- Pacote NuGet:
  - `RabbitMQ.Client` versão `7.2.0` em **ambos** os projetos (`Sender` e `Receiver`)

---

## 🐳 Subindo o RabbitMQ com Docker

Crie um arquivo `docker-compose.yml` na raiz do projeto (opcional, mas recomendado):

```yaml
services:
  rabbitmq:
    image: rabbitmq:3.12-management
    container_name: rabbitmq
    ports:
      - "5672:5672"    # Porta AMQP (usada pela aplicação .NET)
      - "8080:15672"   # Painel Web em http://localhost:8080
    environment:
      RABBITMQ_DEFAULT_USER: guest
      RABBITMQ_DEFAULT_PASS: guest
Suba o container:

bash
Copiar código
docker compose up -d
Verifique se está rodando:

bash
Copiar código
docker ps
Painel web: http://localhost:8080 (user: guest, pass: guest)

AMQP: localhost:5672 (é essa porta que o código .NET usa)

Se você mapear 5672 para outra porta (ex.: 8081:5672), precisa ajustar a propriedade Port no ConnectionFactory.

📁 Estrutura sugerida do projeto
text
Copiar código
/RabbitMqDemo
   RabbitMqDemo.sln
   /Sender
       Sender.csproj
       Program.cs
   /Receiver
       Receiver.csproj
       Program.cs
Você pode criar tudo via CLI:

bash
Copiar código
dotnet new sln -n RabbitMqDemo

dotnet new console -n Sender
dotnet new console -n Receiver

dotnet sln RabbitMqDemo.sln add Sender/Sender.csproj
dotnet sln RabbitMqDemo.sln add Receiver/Receiver.csproj
Adicionar o pacote em cada projeto:

bash
Copiar código
cd Sender
dotnet add package RabbitMQ.Client --version 7.2.0
cd ..

cd Receiver
dotnet add package RabbitMQ.Client --version 7.2.0
cd ..
```
