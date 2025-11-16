using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

// Configuração da conexão
var factory = new ConnectionFactory
{
    HostName = "localhost",
    Port = 5672,                 // troque para 8080 se o docker mapear assim
    UserName = "guest",
    Password = "guest",
    AutomaticRecoveryEnabled = true,
    NetworkRecoveryInterval = TimeSpan.FromSeconds(5)
};

await using var connection = await factory.CreateConnectionAsync();
await using var channel = await connection.CreateChannelAsync();

await channel.QueueDeclareAsync(
    queue: "hello",
    durable: false,
    exclusive: false,
    autoDelete: false,
    arguments: null
);

Console.WriteLine("[*] Aguardando mensagens. Pressione ENTER para sair.");

// Consumidor assíncrono
var consumer = new AsyncEventingBasicConsumer(channel);

consumer.ReceivedAsync += async (sender, ea) =>
{
    var body = ea.Body.ToArray();
    var message = Encoding.UTF8.GetString(body);

    Console.WriteLine($"[x] Recebido: {message}");
    await Task.Yield();
};

// Inicia consumo
await channel.BasicConsumeAsync(
    queue: "hello",
    autoAck: true,
    consumer: consumer
);

// Mantém a aplicação aberta
Console.ReadLine();
Console.WriteLine("Receiver finalizado.");
