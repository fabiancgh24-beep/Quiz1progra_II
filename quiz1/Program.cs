using System;

class ProgramaAumentos
{
    // Arreglos para acumuladores y contadores
    static int[] contadores = new int[3]; // [Operario, Técnico, Profesional]
    static float[] acumuladores = new float[3];
    static string[] tipos = { "Operario", "Técnico", "Profesional" };

    static void Main()
    {
        int opcion;
        do
        {
            opcion = MostrarMenu();

            switch (opcion)
            {
                case 1:
                case 2:
                case 3:
                    ProcesarEmpleado(opcion);
                    break;
                case 9:
                    MostrarResultados();
                    Console.WriteLine("Saliendo del programa...");
                    break;
                default:
                    Console.WriteLine("Opción inválida, intente de nuevo.");
                    break;
            }

        } while (opcion != 9);
    }

    static int MostrarMenu()
    {
        Console.WriteLine("\nPrograma de Aumentos Salariales");
        Console.WriteLine("Ingrese el código de empleado:");
        Console.WriteLine("1. Operario");
        Console.WriteLine("2. Técnico");
        Console.WriteLine("3. Profesional");
        Console.WriteLine("9. Salir");
        Console.Write("Opción: ");

        return int.Parse(Console.ReadLine());
    }

    static void ProcesarEmpleado(int codigo)
    {
        Console.Write("Ingrese el nombre: ");
        string nombre = Console.ReadLine();

        Console.Write("Digite el número de cédula: ");
        string cedula = Console.ReadLine();

        Console.Write("Ingrese cantidad de horas trabajadas: ");
        float horas = float.Parse(Console.ReadLine());

        Console.Write("Ingrese precio por hora: ");
        float precioHora = float.Parse(Console.ReadLine());

        // Cálculos
        float salarioOrdinario = (float)Math.Round(precioHora * horas, 2);
        float aumento = CalcularAumento(salarioOrdinario, codigo);
        float salarioBruto = salarioOrdinario + aumento;
        float deduccionCCSS = (float)Math.Round(salarioBruto * 0.0917f, 2);
        float salarioNeto = (float)Math.Round(salarioBruto - deduccionCCSS, 2);

        // Guardar en el arreglo correspondiente (índice = codigo - 1)
        int indice = codigo - 1;
        contadores[indice]++;
        acumuladores[indice] += salarioNeto;

        // Mostrar datos
        ImprimirEmpleado(cedula, nombre, tipos[indice], precioHora, horas,
                         salarioOrdinario, aumento, salarioBruto, deduccionCCSS, salarioNeto);
    }

    static float CalcularAumento(float salarioOrdinario, int codigo)
    {
        float[] porcentajes = { 0.15f, 0.10f, 0.05f };
        int indice = codigo - 1;
        return (float)Math.Round(salarioOrdinario * porcentajes[indice], 2);
    }

    static void ImprimirEmpleado(string cedula, string nombre, string tipoEmpleado,
                                 float precioHora, float horas, float salarioOrdinario,
                                 float aumento, float salarioBruto, float deduccion, float salarioNeto)
    {
        Console.WriteLine("\n----- Datos del Empleado -----");
        Console.WriteLine($"Cédula: {cedula}");
        Console.WriteLine($"Nombre: {nombre}");
        Console.WriteLine($"Empleado: {tipoEmpleado}");
        Console.WriteLine($"₡/Hora: {precioHora}");
        Console.WriteLine($"Horas trabajadas: {horas}");
        Console.WriteLine($"Salario ordinario: {salarioOrdinario}");
        Console.WriteLine($"Aumento: {aumento}");
        Console.WriteLine($"Salario bruto: {salarioBruto}");
        Console.WriteLine($"Deducciones: {deduccion}");
        Console.WriteLine($"Salario Neto: {salarioNeto}");
    }

    static void MostrarResultados()
    {
        Console.WriteLine("\n===== RESULTADOS FINALES =====");
        for (int i = 0; i < tipos.Length; i++)
        {
            MostrarPromedios(tipos[i], contadores[i], acumuladores[i]);
        }
    }

    static void MostrarPromedios(string tipo, int contador, float acumulador)
    {
        if (contador > 0)
        {
            float promedio = acumulador / contador;
            Console.WriteLine($"{tipo}: {contador} empleados");
            Console.WriteLine($"Salario total {tipo}: {acumulador}");
            Console.WriteLine($"Promedio salario neto {tipo}: {promedio}\n");
        }
        else
        {
            Console.WriteLine($"{tipo}: 0 empleados\n");
        }
    }
}
