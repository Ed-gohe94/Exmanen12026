using System;

class Programa
{
    // Definir tamaño máximo
    const int datos = 5;

    // Arreglos para informacion del cliente
    static string[] cedula = new string[datos];
    static string[] nombre = new string[datos];
    static string[] apellidos = new string[datos];
    static float[] peso = new float[datos];
  

    // Matriz para registros 
    static float[,] pagos = new float[datos, 12];

    // Contador para elementos actuales
    static int contador = 0;

    static void Main()
    {
        int opcion;
        do
        {
            Console.WriteLine("\nSistema de Gimnasio:");
            Console.WriteLine("1. Agregar miembro");
            Console.WriteLine("2. Mostrar miembros");
            Console.WriteLine("3. Registrar pago");
            Console.WriteLine("4. Mostrar pagos");
            Console.WriteLine("5. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1: AgregarMiembro(); break;
                case 2: MostrarMiembros(); break;
                case 3: RegistrarPago(); break;
                case 4: MostrarPagos(); break;
                case 5: Console.WriteLine("Saliendo..."); break;
                default: Console.WriteLine("Opción inválida."); break;
            }
        } while (opcion != 5);
    }

    static void AgregarMiembro()
    {
        if (contador >= datos)
        {
            Console.WriteLine("Capacidad máxima alcanzada.");
            return;
        }

        Console.Write("Ingrese cédula: ");
        cedula[contador] = Console.ReadLine();

        Console.Write("Ingrese nombre: ");
        nombre[contador] = Console.ReadLine();

        Console.Write("Ingrese apellidos: ");
        apellidos[contador] = Console.ReadLine();

        Console.Write("Ingrese peso: ");
        peso[contador] = float.Parse(Console.ReadLine());

        // Inicializar pagos en 0 para este usuario
        for (int i = 0; i < 12; i++)
        {
            pagos[contador, i] = 0;
        }

        contador++;
        Console.WriteLine("Miembro agregado con éxito.");
    }

    static void MostrarMiembros()
    {
        if (contador == 0)
        {
            Console.WriteLine("No hay miembros registrados.");
            return;
        }

        Console.WriteLine("\nLista de Miembros:");
        for (int i = 0; i < contador; i++)
        {
            Console.WriteLine($"[{i}] Cédula: {cedula[i]}, Nombre: {nombre[i]} {apellidos[i]}, Peso: {peso[i]} kg");
        }
    }

    static void RegistrarPago()
    {
        if (contador == 0)
        {
            Console.WriteLine("No hay miembros registrados.");
            return;
        }

        MostrarMiembros();

        Console.Write("Seleccione cedula del miembro para registrar pago: ");
        int indice = int.Parse(Console.ReadLine());

        if (indice < 0 || indice >= contador)
        {
            Console.WriteLine("Cedula inválido.");
            return;
        }

        Console.Write("Ingrese el mes del pago (1-12): ");
        int mes = int.Parse(Console.ReadLine());
        if (mes < 1 || mes > 12)
        {
            Console.WriteLine("Mes inválido.");
            return;
        }

        Console.Write("Ingrese monto del pago: ");
        float monto = float.Parse(Console.ReadLine());

        pagos[indice, mes - 1] = monto;
        Console.WriteLine("Pago registrado con éxito.");
    }

    static void MostrarPagos()
    {
        if (contador == 0)
        {
            Console.WriteLine("No hay miembros registrados.");
            return;
        }

        MostrarMiembros();

        Console.Write("Seleccione decula del miembro para ver pagos: ");
        int indice = int.Parse(Console.ReadLine());

        if (indice < 0 || indice >= contador)
        {
            Console.WriteLine("Cedula inválido.");
            return;
        }

        Console.WriteLine($"Pagos para {nombre[indice]} {apellidos[indice]}:");
        for (int i = 0; i < 12; i++)
        {
            Console.WriteLine($"Mes {i + 1}: {pagos[indice, i]}");
        }
    }
}
