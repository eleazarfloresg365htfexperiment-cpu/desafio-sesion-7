using System;
using System.Collections.Generic;
using System.IO;

public class Auto
{
    protected string archivoReparaciones = "historial_reparaciones.txt";

    public virtual void HistoriaDeReparaciones()
    {
        List<string> reparaciones = new List<string>();

        if (File.Exists(archivoReparaciones))
        {
            reparaciones.AddRange(File.ReadAllLines(archivoReparaciones));

            Console.WriteLine("Historial de reparaciones:");

            foreach (string reparacion in reparaciones)
            {
                Console.WriteLine("- " + reparacion);
            }
        }
        else
        {
            Console.WriteLine("No hay reparaciones registradas.");
        }
    }
}