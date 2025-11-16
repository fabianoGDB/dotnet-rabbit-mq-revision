using RabbitMQ.Client;
using System.Text;
using System.Threading;

var factory = new ConnectionFactory
{
    HostName = "localhost",
    Port = 5672,                 // troque para 8080 se for o seu caso
    UserName = "guest",
    Password = "guest",
    AutomaticRecoveryEnabled = true,
    NetworkRecoveryInterval = TimeSpan.FromSeconds(5)
};

await using var connection = await factory.CreateConnectionAsync();
await using var channel = await connection.CreateChannelAsync();

// Declara a fila
await channel.QueueDeclareAsync(
    queue: "hello",
    durable: false,
    exclusive: false,
    autoDelete: false,
    arguments: null
);

Console.WriteLine("Digite a mensagem e aperte ENTER (vazio para sair):");

while (true)
{
    var message = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(message))
        break;

    var body = Encoding.UTF8.GetBytes(message);

    var props = new BasicProperties();

    try
    {
        await channel.BasicPublishAsync(
            exchange: "",
            routingKey: "hello",
            mandatory: false,
            basicProperties: props,
            body: body,
            cancellationToken: CancellationToken.None
        );

        Console.WriteLine($"[x] Enviado: {message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine("Erro ao enviar mensagem:");
        Console.WriteLine(ex.Message);
        break;
    }
}

Console.WriteLine("Sender finalizado.");
