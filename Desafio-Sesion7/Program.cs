using System;

class Program
{
    static void Main(string[] args)
    {
        BMW miBMW = new BMW();

        miBMW.Reparar("Cambio de aceite");
        miBMW.Reparar("Revisión de frenos");

        Console.WriteLine();

        miBMW.HistoriaDeReparaciones();

        Console.WriteLine("\nPresiona una tecla para salir...");
        Console.ReadKey();
    }
}
