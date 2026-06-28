using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OpenAI;
using OpenAI.Chat;
using System.ClientModel;
using System.ComponentModel;

namespace AiAgentProject;


public class Program
{

    static async Task Main(string[] args)
    {
        //Console.WriteLine("Hello, World!");

        [Description("Verilen Müşteri İçin Bugünkü Sipariş Sayısını Döndür")]
        static int GetOrderCountToday([Description("Müşteri Adı")] string customerName)
        {
            Console.WriteLine("Tool Working");
            return 12;


        }


        var configuration = new ConfigurationBuilder()
     .AddUserSecrets<Program>()
     .Build();

        var githubToken = configuration["GitHubModels:Token"]
            ?? throw new InvalidOperationException("Token bulunamadı.");

        var endPoint = new Uri(
            configuration["GitHubModels:Endpoint"]
            ?? throw new InvalidOperationException("Endpoint bulunamadı.")
        );

        var model = configuration["GitHubModels:Model"]
            ?? throw new InvalidOperationException("Model bulunamadı.");

        var openAIClientOptions = new OpenAIClientOptions
        {
            Endpoint = endPoint
        };

        AIAgent aIAgent = new ChatClient(model, new ApiKeyCredential(githubToken), openAIClientOptions).AsAIAgent(instructions: "Sen Yardımcı Bir Asistansın Kısa Cevaplar Ver", "Test Agent", tools: [AIFunctionFactory.Create(GetOrderCountToday)]);


        while (true)
        {

            Console.WriteLine("--------------------------------");
            Console.WriteLine("Size Nasıl Yardımcı Olabilirim ?");
            Console.WriteLine("--------------------------------");
            string msg = Console.ReadLine()!;

            var response = await aIAgent.RunAsync(msg);

            Console.WriteLine(response);
        }


    }
}









