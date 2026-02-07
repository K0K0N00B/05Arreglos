using System;

class ProgramaFolios
{
    static void Main()
    {
        int[] foliosValidos = { 10, 14, 101, 105, 801, 1607, 2034, 5607 };

        Console.Write("Ingrese el folio:");
        int folioIngresado = int.Parse(Console.ReadLine());

        bool encontrado = false;

        foreach (int f in foliosValidos)
        {
            if (f == folioIngresado)
            {
                encontrado = true;
                break;
            }
        }

        if (encontrado)
        {
            Console.WriteLine("El folio es valido.");
        }
        else
        {
            Console.WriteLine("Folio no es reconocido.");
        }
    }
}

