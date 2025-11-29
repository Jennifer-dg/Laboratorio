using Laboratorio.Models;
using Laboratorio.Services;
using System;

class Program
{
    static void Main()
    {
        var pila = new AccesoStackService();

        // 1. Registrar ingresos
        pila.RegistrarEntrada(new Acceso(101, "Zona Química", "08:10"));
        pila.RegistrarEntrada(new Acceso(204, "Zona Biológica", "08:15"));
        pila.RegistrarEntrada(new Acceso(101, "Zona Esterilización", "08:20"));
        pila.RegistrarEntrada(new Acceso(309, "Zona Química", "08:25"));

        // 2. Salida del trabajador 309
        pila.RegistrarSalida();

        // 3. Nuevo ingreso
        pila.RegistrarEntrada(new Acceso(150, "Zona Láser", "08:30"));

        Console.WriteLine("Estado final de la pila:");
        foreach (var acceso in pila.ObtenerEstadoActual())
        {
            Console.WriteLine(acceso);
        }

        Console.WriteLine($"\nTope actual: {pila.VerTope()}");
    }
}
