using System;
using System.IO;

public class BMW : Auto
{
    public void Reparar(string descripcion)
    {
        string reparacion = $"BMW reparado: {descripcion} - Fecha: {DateTime.Now}";

        File.AppendAllText(archivoReparaciones, reparacion + Environment.NewLine);

        Console.WriteLine("La reparación fue guardada correctamente.");
    }
}