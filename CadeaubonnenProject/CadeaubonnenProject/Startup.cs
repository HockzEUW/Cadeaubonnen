using CadeaubonnenProject.Presentatie;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CadeaubonnenProject
{
    internal class Startup
    {
        static void Main(string[] args)
        {
            CadeaubonnenApp ca = new();
            ca.Run();

            //Data Source =.\SQLEXPRESS; Initial Catalog = CadeaubonnenProject - db; Integrated Security = True; Trust Server Certificate = True
        }
    }
}
