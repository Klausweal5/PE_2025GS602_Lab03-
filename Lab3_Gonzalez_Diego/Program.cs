/*
 * Lab3_ApellidoNombre - Panel de Control Numérico
 * -------------------------------------------------
 * Explicación de estructuras repetitivas usadas por módulo:
 * - Menú principal: do-while, porque el menú debe mostrarse al menos una vez
 *   y seguir repitiéndose hasta que el usuario elija salir (condición evaluada al final).
 * - Módulo 1 (Tablas en lote): for anidado, porque se conoce con exactitud
 *   cuántas bases y cuántos multiplicadores se van a recorrer.
 * - Módulo 2 (Carga y estadísticas): while con centinela, porque no se sabe
 *   de antemano cuántos números va a ingresar el usuario.
 * - Módulo 3 (Búsqueda avanzada): for con break/continue, porque se recorre
 *   un arreglo de tamaño conocido y se necesita detener o saltar iteraciones.
 * - Módulo 4 (Primos): foreach para recorrer el conjunto y for anidado para
 *   probar divisores, deteniéndose con break al hallar un divisor exacto.
 * - Módulo 5 (Pirámide): for anidado, porque las filas y columnas dependen
 *   de un número exacto de repeticiones (la altura calculada).
 * - Resumen final: foreach, porque solo se necesita recorrer el arreglo de
 *   contadores sin modificar su índice.
 */

using System;
using System.Collections.Generic;

class Program
{
    // Contador de uso de cada opción del menú (posiciones 0 a 5 -> opciones 1 a 6)
    static int[] contadoresOpciones = new int[6];

    // Conjunto de números cargado en el Módulo 2, reutilizado por los módulos 3, 4 y 5
    static List<int> conjunto = new List<int>();
    static bool conjuntoCargado = false;

    const int VALOR_CENTINELA = -9999;

    static void Main(string[] args)
    {
        int opcion;

        do
        {
            MostrarMenu();
            string entrada = Console.ReadLine()!;

            if (!int.TryParse(entrada, out opcion))
            {
                Console.WriteLine("\n[ERROR] Debe ingresar un número. Intente de nuevo.\n");
                continue;
            }

            if (opcion < 1 || opcion > 6)
            {
                Console.WriteLine("\n[ERROR] Opción fuera de rango (1-6). Intente de nuevo.\n");
                continue;
            }

            contadoresOpciones[opcion - 1]++;

            switch (opcion)
            {
                case 1:
                    GenerarTablasEnLote();
                    break;
                case 2:
                    CargarYAnalizarEstadisticas();
                    break;
                case 3:
                    BusquedaAvanzada();
                    break;
                case 4:
                    DetectarPrimos();
                    break;
                case 5:
                    ReporteVisual();
                    break;
                case 6:
                    Console.WriteLine("\nSaliendo del sistema...\n");
                    break;
            }

        } while (opcion != 6);

        MostrarResumenFinal();
    }

    // ---------------------------------------------------------
    // Menú principal
    // ---------------------------------------------------------
    static void MostrarMenu()
    {
        Console.WriteLine("=========================================");
        Console.WriteLine("        PANEL DE CONTROL NUMÉRICO");
        Console.WriteLine("=========================================");
        Console.WriteLine("1) Generador de tablas en lote");
        Console.WriteLine("2) Carga y análisis estadístico de números");
        Console.WriteLine("3) Búsqueda avanzada dentro del conjunto");
        Console.WriteLine("4) Detección de números primos");
        Console.WriteLine("5) Reporte visual (pirámide numérica)");
        Console.WriteLine("6) Salir y mostrar resumen de uso");
        Console.WriteLine("=========================================");
        Console.Write("Seleccione una opción: ");
    }

    // ---------------------------------------------------------
    // Módulo 1 - Generador de tablas en lote (for anidado)
    // ---------------------------------------------------------
    static void GenerarTablasEnLote()
    {
        Console.WriteLine("\n--- MÓDULO 1: Generador de tablas en lote ---");

        int baseInicial = LeerEnteroValidado("Ingrese la base inicial (positiva): ", v => v > 0,
            "La base inicial debe ser un entero positivo.");

        int baseFinal;
        do
        {
            baseFinal = LeerEnteroValidado("Ingrese la base final (positiva): ", v => v > 0,
                "La base final debe ser un entero positivo.");

            if (baseFinal < baseInicial)
            {
                Console.WriteLine("[ERROR] La base final no puede ser menor que la base inicial. Intente de nuevo.");
            }
        } while (baseFinal < baseInicial);

        int limiteMultiplicador = LeerEnteroValidado("Ingrese el límite del multiplicador (positivo): ", v => v > 0,
            "El límite debe ser un entero positivo.");

        int totalOperaciones = 0;

        for (int b = baseInicial; b <= baseFinal; b++)
        {
            Console.WriteLine($"\nTabla del {b}:");
            for (int m = 1; m <= limiteMultiplicador; m++)
            {
                Console.WriteLine($"  {b} x {m} = {b * m}");
                totalOperaciones++;
            }
        }

        Console.WriteLine($"\nSe imprimieron {totalOperaciones} operaciones en total.");
        PausarYVolverAlMenu();
    }

    // ---------------------------------------------------------
    // Módulo 2 - Carga por centinela y estadísticas (while)
    // ---------------------------------------------------------
    static void CargarYAnalizarEstadisticas()
    {
        Console.WriteLine("\n--- MÓDULO 2: Carga y análisis estadístico ---");
        Console.WriteLine($"Ingrese números uno por uno. Escriba {VALOR_CENTINELA} para finalizar la captura.");

        conjunto = new List<int>();
        string entrada;
        int valor;

        entrada = Console.ReadLine()!;
        while (true)
        {
            if (!int.TryParse(entrada, out valor))
            {
                Console.WriteLine("[AVISO] Entrada no numérica descartada. Intente de nuevo.");
                entrada = Console.ReadLine()!;
                continue;
            }

            if (valor == VALOR_CENTINELA)
            {
                break;
            }

            conjunto.Add(valor);
            entrada = Console.ReadLine()!;
        }

        if (conjunto.Count == 0)
        {
            Console.WriteLine("\nNo se ingresó ningún número. No hay estadísticas que calcular.");
            conjuntoCargado = false;
            PausarYVolverAlMenu();
            return;
        }

        conjuntoCargado = true;

        long suma = 0;
        int maximo = conjunto[0];
        int minimo = conjunto[0];
        int pares = 0, impares = 0;
        int positivos = 0, negativos = 0, ceros = 0;

        foreach (int n in conjunto)
        {
            suma += n;

            if (n > maximo) maximo = n;
            if (n < minimo) minimo = n;

            if (n % 2 == 0) pares++;
            else impares++;

            if (n > 0) positivos++;
            else if (n < 0) negativos++;
            else ceros++;
        }

        double promedio = (double)suma / conjunto.Count;

        // Racha más larga de números consecutivos en aumento
        int rachaActual = 1;
        int rachaMasLarga = 1;
        for (int i = 1; i < conjunto.Count; i++)
        {
            if (conjunto[i] > conjunto[i - 1])
            {
                rachaActual++;
                if (rachaActual > rachaMasLarga) rachaMasLarga = rachaActual;
            }
            else
            {
                rachaActual = 1;
            }
        }

        Console.WriteLine("\n--- Resultados estadísticos ---");
        Console.WriteLine($"Cantidad de números: {conjunto.Count}");
        Console.WriteLine($"Suma: {suma}");
        Console.WriteLine($"Promedio: {promedio:F2}");
        Console.WriteLine($"Máximo: {maximo}");
        Console.WriteLine($"Mínimo: {minimo}");
        Console.WriteLine($"Pares: {pares} | Impares: {impares}");
        Console.WriteLine($"Positivos: {positivos} | Negativos: {negativos} | Ceros: {ceros}");
        Console.WriteLine($"Racha más larga en aumento: {rachaMasLarga}");

        PausarYVolverAlMenu();
    }

    // ---------------------------------------------------------
    // Módulo 3 - Búsqueda avanzada (for + break + continue)
    // ---------------------------------------------------------
    static void BusquedaAvanzada()
    {
        Console.WriteLine("\n--- MÓDULO 3: Búsqueda avanzada ---");

        if (!conjuntoCargado)
        {
            Console.WriteLine("[AVISO] Aún no ha cargado un conjunto de números.");
            Console.WriteLine("Ejecute primero el Módulo 2 (Carga y análisis estadístico).");
            PausarYVolverAlMenu();
            return;
        }

        Console.WriteLine("1) Búsqueda exacta");
        Console.WriteLine("2) Primer número mayor que X (ignorando negativos)");
        int tipoBusqueda = LeerEnteroValidado("Seleccione el tipo de búsqueda: ", v => v == 1 || v == 2,
            "Debe ingresar 1 o 2.");

        if (tipoBusqueda == 1)
        {
            int valorBuscado = LeerEnteroValidado("Ingrese el valor a buscar: ", v => true, "");
            bool encontrado = false;

            for (int i = 0; i < conjunto.Count; i++)
            {
                if (conjunto[i] == valorBuscado)
                {
                    Console.WriteLine($"Valor encontrado en la posición {i}.");
                    encontrado = true;
                    break; // se detiene apenas se encuentra
                }
            }

            if (!encontrado)
            {
                Console.WriteLine("El valor no fue hallado en el conjunto.");
            }
        }
        else
        {
            int x = LeerEnteroValidado("Ingrese el valor de X: ", v => true, "");
            bool encontrado = false;

            for (int i = 0; i < conjunto.Count; i++)
            {
                if (conjunto[i] < 0)
                {
                    continue; // se omiten los negativos
                }

                if (conjunto[i] > x)
                {
                    Console.WriteLine($"Primer número mayor que {x}: {conjunto[i]} (posición {i}).");
                    encontrado = true;
                    break;
                }
            }

            if (!encontrado)
            {
                Console.WriteLine($"No se encontró ningún número mayor que {x} (ignorando negativos).");
            }
        }

        PausarYVolverAlMenu();
    }

    // ---------------------------------------------------------
    // Módulo 4 - Detección de números primos (foreach + for anidado)
    // ---------------------------------------------------------
    static void DetectarPrimos()
    {
        Console.WriteLine("\n--- MÓDULO 4: Detección de números primos ---");

        if (!conjuntoCargado)
        {
            Console.WriteLine("[AVISO] Aún no ha cargado un conjunto de números.");
            Console.WriteLine("Ejecute primero el Módulo 2 (Carga y análisis estadístico).");
            PausarYVolverAlMenu();
            return;
        }

        List<int> primos = new List<int>();

        foreach (int n in conjunto)
        {
            if (EsPrimo(n))
            {
                primos.Add(n);
            }
        }

        Console.WriteLine("\nNúmeros primos encontrados:");
        if (primos.Count == 0)
        {
            Console.WriteLine("Ninguno.");
        }
        else
        {
            foreach (int p in primos)
            {
                Console.Write(p + " ");
            }
            Console.WriteLine();
        }
        Console.WriteLine($"Cantidad total de primos: {primos.Count}");

        PausarYVolverAlMenu();
    }

    static bool EsPrimo(int numero)
    {
        if (numero < 2) return false;

        int limite = (int)Math.Sqrt(numero);
        bool esPrimo = true;

        for (int divisor = 2; divisor <= limite; divisor++)
        {
            if (numero % divisor == 0)
            {
                esPrimo = false;
                break; // se detiene apenas se halla un divisor exacto
            }
        }

        return esPrimo;
    }

    // ---------------------------------------------------------
    // Módulo 5 - Reporte visual en pirámide (for anidado)
    // ---------------------------------------------------------
    static void ReporteVisual()
    {
        Console.WriteLine("\n--- MÓDULO 5: Reporte visual (pirámide) ---");

        if (!conjuntoCargado)
        {
            Console.WriteLine("[AVISO] Aún no ha cargado un conjunto de números.");
            Console.WriteLine("Ejecute primero el Módulo 2 (Carga y análisis estadístico).");
            PausarYVolverAlMenu();
            return;
        }

        int altura = 0;
        foreach (int n in conjunto)
        {
            if (n % 2 == 0) altura++;
        }

        if (altura == 0)
        {
            Console.WriteLine("El conjunto cargado no tiene números pares, no se puede generar la pirámide.");
            PausarYVolverAlMenu();
            return;
        }

        Console.WriteLine($"\nAltura de la pirámide (cantidad de pares): {altura}\n");

        for (int fila = 1; fila <= altura; fila++)
        {
            // Espacios para centrar
            for (int espacio = 1; espacio <= altura - fila; espacio++)
            {
                Console.Write("  ");
            }

            // Asteriscos de la fila
            for (int asterisco = 1; asterisco <= (2 * fila - 1); asterisco++)
            {
                Console.Write("* ");
            }

            Console.WriteLine();
        }

        PausarYVolverAlMenu();
    }

    // ---------------------------------------------------------
    // Cierre - resumen de uso (foreach)
    // ---------------------------------------------------------
    static void MostrarResumenFinal()
    {
        string[] nombresOpciones = {
            "Tablas en lote",
            "Estadísticas",
            "Búsqueda avanzada",
            "Números primos",
            "Reporte visual",
            "Salir"
        };

        Console.WriteLine("\n========= RESUMEN DE USO DEL PROGRAMA =========");

        int indice = 0;
        foreach (int veces in contadoresOpciones)
        {
            Console.WriteLine($"Opción {indice + 1} ({nombresOpciones[indice]}): {veces} veces");
            indice++;
        }

        Console.WriteLine("================================================");
        Console.WriteLine("Gracias por usar el Panel de Control Numérico.");
    }

    // ---------------------------------------------------------
    // Utilidades
    // ---------------------------------------------------------

    // Lee un entero validado por consola, mostrando un mensaje de error personalizado
    // hasta que el valor cumpla la condición indicada. Usa do-while para garantizar
    // al menos una lectura y TryParse para no romper el programa con texto inválido.
    static int LeerEnteroValidado(string mensaje, Func<int, bool> esValido, string mensajeError)
    {
        int valor;
        bool exito;

        do
        {
            Console.Write(mensaje);
            string entrada = Console.ReadLine()!;
            exito = int.TryParse(entrada, out valor);

            if (!exito)
            {
                Console.WriteLine("[ERROR] Debe ingresar un valor numérico entero.");
            }
            else if (!esValido(valor))
            {
                Console.WriteLine($"[ERROR] {mensajeError}");
                exito = false;
            }

        } while (!exito);

        return valor;
    }

    static void PausarYVolverAlMenu()
    {
        Console.WriteLine("\nPresione ENTER para volver al menú principal...");
        Console.ReadLine();
    }
}