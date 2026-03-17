using System.Threading.Tasks;

namespace HintaPalinta
{
    public class Program
    {
        static async Task Main(string[] args)
        {
            ServerConnection conn = new ServerConnection("http://127.1.1.1:3000");
            Gekko lista = await conn.GetGekko();
            //Console.WriteLine(string.Join(" ", lista.data));
            lista.data.ForEach(x => Console.WriteLine(x));

            //bool succes = await conn.DeleteGecko();
            //Console.WriteLine(succes);

            //bool post = await conn.CreateGecko("gekko lol");
            //Console.WriteLine(post);


            //1.: számold meg hány gekkod van
            Console.WriteLine($"ennyi gekkod van {lista.data.Count}");
            //2.:írd ki a leghosszab gekkot
            lista.data.OrderBy(x => x.Length).ToList().ForEach(x => Console.WriteLine(x));


            Gekkos leopard = await conn.GetLeopardGekko();
            Console.WriteLine(leopard);


        }
    }
}
