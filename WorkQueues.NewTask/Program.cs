using RabbitMQ.Client;

namespace WorkQueues.NewTask
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var factory = new ConnectionFactory();
            factory.HostName = "localhost";
            factory.Port = 5672;
            factory.UserName = "guest";
            factory.Password = "guest";

            using var connection = factory.CreateConnection(); // Bağlantı oluşturma
            using var channel = connection.CreateModel(); // Kanal oluşturma

            channel.QueueDeclare(queue: "task_queue", // Kuyruk adı
                                 durable: true, // Kuyruğun hafızada mı yoksa diskte mi tutulacağını belirler.
                                 exclusive: false, // Kuyruğun sadece bu bağlantı için mi kullanılacağını belirler.
                                 autoDelete: false, // Kuyruğun otomatik olarak silinip silinmeyeceğini belirler.
                                 arguments: null); // Kuyruğa ait özel argümanlar.

            channel.BasicQos(prefetchSize: 0, // Mesaj boyutu için öncelik ayarı
                                 prefetchCount: 1, // Her işçi için bir mesaj önceliği
                                 global: false); // Global ayar


            string message = GetMessage(args);    // Gönderilecek mesaj
            var body = System.Text.Encoding.UTF8.GetBytes(message);     // Mesajı baytlara dönüştürme

            var properties = channel.CreateBasicProperties(); // Mesaj özelliklerini oluşturma
            properties.Persistent = true; // Mesajın kalıcı olmasını sağlar, yani RabbitMQ sunucusu yeniden başlatılsa bile mesaj kaybolmaz.

            channel.BasicPublish(exchange: "",  // Exchange adı, boş bırakılırsa doğrudan kuyruğa gönderilir.
                                 routingKey: "task_queue",   // Routing key, mesajın hangi kuyruğa gideceğini belirler.
                                 basicProperties: properties, // Mesaj özellikleri
                                 body: body);   // Gönderilecek mesajın baytları

            Console.WriteLine($"[*] Send {message}");

            Console.WriteLine("Press [Enter] to exit.");
            Console.ReadLine();
        }

        static string GetMessage(string[] args)
        {
            return (args.Length > 0) ? string.Join(" ", args) : "Hello World!"; // Eğer argüman varsa, onları birleştirir; yoksa varsayılan mesajı döner.
        }
    }
}
