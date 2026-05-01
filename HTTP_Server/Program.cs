namespace HTTP_Server
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            await new Server().RunServer();
        }
    }
}
