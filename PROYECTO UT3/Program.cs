




using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.Http.Headers;


class Program
{

    #region menu principal

    static void Main()
    {


        List<string> nombre = new List<string>();
        List<double> importes = new List<double>();
        Dictionary<int, string> tickets = new Dictionary<int, string>();

        int[,] ventasPorCategoriaYFormatoEntrada = new int[Categorias.Length, FormatosEntrada.Length];

        int opcion;


        do
        {

            MostrarMenu();
            opcion = LeerOpcion("Escoge una opcion", 0, 5);

            switch (opcion)
            {

                case 1:
                    NuevaOperacion(nombre, importes, tickets, ventasPorCategoriaYFormatoEntrada);
                    break;

                case 2:
                    MostrarCaja(nombre, importes);
                    break;

                case 3:
                    MostrarHistorial(nombre, importes, tickets);
                    break;

                case 4:
                    MostrarInforme(ventasPorCategoriaYFormatoEntrada);
                    break;

                case 5:
                    MostrarUltimaOperacion(nombre, importes);
                    break;



            }

        } while (opcion != 0);


        Console.WriteLine("Cerrando DISCOPARTY");
        Console.WriteLine("Operaciones " + importes.Count);
        Console.WriteLine("Dinero ganado " + (SumarImportes(importes)));


    }



    static void MostrarMenu()
    {
        Console.WriteLine("Discoparty");
        Console.WriteLine("1 Nueva operacion");
        Console.WriteLine("2 Caja");
        Console.WriteLine("3 Historial y tickets");
        Console.WriteLine("4 Ver informe");
        Console.WriteLine("5 Ultima operación");
        Console.WriteLine("0 Salir");
    }


    #endregion


    #region tipos y precios 


    static string[] Categorias = { "Entradas", "Bebidas" };

    static string[] Entradas = { "anticipadas", "General", "VIP" };

    static double[] PreciosEntradas = { 10, 15, 25 };

    static string[] Bebidas = { "Cubata", "Chupito", "Cerveza" };

    static double[] PrecioBebidas = { 6, 2, 3 };

    static string[] FormatosEntrada = { "Fisica", "Online" };

    static double CalcularDescuento(int categoria, int cantidad, double subtotal)
    {
        if (categoria == 0 && cantidad >= 5)
        {
            return subtotal * 0.10;
        }

        return 0;

    }


    #endregion





    #region productos

    static int ElegirConPrecio(string titulo, string[] opciones, double[] precios)
    {
        int i = 0;
        Console.WriteLine(titulo);
        for (i = 0; i < opciones.Length; i++)
        {
            Console.WriteLine((i + 1) + " " + opciones[i] + " " + precios[i] + " €");
        }
        return LeerOpcion("Selecciona una opcion:", 1, opciones.Length) - 1;


    }

    static int ElegirProducto(int categoria)
    {
        if (categoria == 0)
        {
            return ElegirConPrecio("Tipo de entrada", Entradas, PreciosEntradas);
        }
        else
        {
            return ElegirConPrecio("Tipo de bebida", Bebidas, PrecioBebidas);
        }


    }

    #endregion


    #region ticket


    static void NuevaOperacion(List<string> clientes, List<double> importes, Dictionary<int, string> tickets, int[,] ventasPorCategoriaYFormatoEntrada)
    {
        Console.WriteLine("Nueva Operacion");
        string nombre = LeerTextoObligatorio("Nombre del cliente");

        Console.WriteLine("1 Entradas");
        Console.WriteLine("2 Bebidas");

        int categoria = LeerOpcion("Selecciona una opcion ", 1, 2) - 1;
        int producto = ElegirProducto(categoria);

        string nombreProducto;
        double precioUnitario;

        if (categoria == 0)
        {
            nombreProducto = Entradas[producto];
            precioUnitario = PreciosEntradas[producto];

        }
        else
        {
            nombreProducto = Entradas[producto];
            precioUnitario = PrecioBebidas[producto];
        }

        int cantidad = LeerOpcion("Cantidad de producctos:", 1, 1000);
        Console.WriteLine("1 Fisca");
        Console.WriteLine("2 Online");

        int FormatoEntrada = LeerOpcion("Selecciona la opcion", 1, 2) - 1;

        double subtotal = precioUnitario * cantidad;
        double descuento = CalcularDescuento(categoria, cantidad, subtotal);
        double total = subtotal - descuento;

        descuento = CalcularDescuento(categoria, cantidad, subtotal);

        string desglose = PrepararDesglose(precioUnitario, cantidad, subtotal, descuento, total);

        Console.WriteLine("Resumen de la operacion");
        Console.WriteLine(desglose);

        double entregado = Cobrar(total);

        int numero = importes.Count + 1;
        string ticket = "Ticket\n"
            + $"Número de operación: {numero}\n"
            + $"Cliente: {nombre}\n"
            + $"Categoría: {Categorias[categoria]}\n"
            + $"Producto: {nombreProducto}\n"
            + $"Formato de entrada: {FormatosEntrada[FormatoEntrada]}\n"
            + desglose
            + $"\nEntregado: {entregado} €"
            + $"\nCambio: {entregado - total} €";


        clientes.Add(nombre);
        importes.Add(total);
        tickets.Add(numero, ticket);

        ventasPorCategoriaYFormatoEntrada[categoria, FormatoEntrada]++;

        Console.WriteLine(ticket);
        Console.WriteLine("Gracias por la compra");

    }

    static double Cobrar(double total)
    {
        double entregado;
        do
        {
            entregado = LeerImporte("Dinero entregado ");
            if (entregado < total)
            {
                Console.WriteLine("No da el dinero ");
            }
        } while (entregado <= total);
        return entregado;
    }




    static string PrepararDesglose(double precioUnitario, int cantidad, double subtotal, double descuento, double total)
    {
        return $"Precio unitario: {(precioUnitario)}\n"
            + $"Cantidad: {cantidad}\n"
            + $"Subtotal: {(subtotal)}\n"
            + $"Descuento: {(descuento)}\n"
            + $"TOTAL: {(total)}";


    }

    #endregion


    #region historial



    static double SumarImportes(List<double> importes)
    {
        double suma = 0;
        foreach (double importe in importes)
        {
            suma += importe;
        }
        return suma;
    }



    static void MostrarCaja(List<string> clientes, List<double> importe)
    {
        Console.WriteLine("--- Caja ---");
        if (importe.Count == 0)
        {
            Console.WriteLine("No hay todavia");
            return;
        }

        double recaudacion = SumarImportes(importe);

        int posicionMaximo = 0;

        int i = 0;

        for (i = 1; i < importe.Count; i++)
        {
            if (importe[i] > importe[posicionMaximo])
            {
                posicionMaximo = i;
            }
        }

        Console.WriteLine($"Operaciones realizadas: {importe.Count}");
        Console.WriteLine($"Recaudación: {(recaudacion)}");
        Console.WriteLine($"Importe medio: {(recaudacion / importe.Count)}");
        Console.WriteLine($"Operación más cara: {(importe[posicionMaximo])}");
        Console.WriteLine($"Cliente: {clientes[posicionMaximo]}");

    }

    static void MostrarHistorial(List<string> clientes, List<double> importes, Dictionary<int, string> tickets)
    {
        Console.WriteLine("Historial");
        if (importes.Count == 0)
        {
            Console.WriteLine("Historial vacio");
            return;
        }

        for (int i = 0; i < importes.Count; i++)
        {
            Console.WriteLine((i + 1) + " " + clientes[i] + " " + importes[i] + " €");
        }
        int numero;

        do
        {
            numero = LeerOpcion("Numero de ticket, 0 para salir ", 0, importes.Count);

            if (numero != 0 && tickets.ContainsKey(numero))
            {
                Console.WriteLine(tickets[numero]);
            }


        } while (numero != 0);

    }


static void MostrarInforme(int[,] ventas)
{
    int[] totalesFormatoEntrada = new int[FormatosEntrada.Length];
    int total = 0;
    int totalFila;
    int cantidad;
    int fila;
    int columna;

    Console.WriteLine("--- Informe ---");
    Console.WriteLine("Categoria | Fisica | Online | Total");

    for (fila = 0; fila < ventas.GetLength(0); fila++)
    {
        Console.Write(Categorias[fila]);
        totalFila = 0;

        for (columna = 0; columna < ventas.GetLength(1); columna++)
        {
            cantidad = ventas[fila, columna];

            Console.Write(" | " + cantidad);

            totalFila += cantidad;
            totalesFormatoEntrada[columna] += cantidad;
        }

        Console.WriteLine(" | " + totalFila);
        total += totalFila;
    }

    Console.Write("Total");

    foreach (int cantidadFormato in totalesFormatoEntrada)
    {
        Console.Write(" | " + cantidadFormato);
    }

    Console.WriteLine(" | " + total);
}




    static void MostrarUltimaOperacion(List<string> clientes, List<double> importes)
    {
        Console.WriteLine("Ultima operacion");
        if (importes.Count == 0)
        {
            Console.WriteLine("No hay operaciones");
            return;
        }
        int ultimo = importes.Count - 1;

        ArrayList ficha = new ArrayList();

        ficha.Add(ultimo + 1);
        ficha.Add(clientes[ultimo]);
        ficha.Add(importes[ultimo]);

        Console.WriteLine("Numero " + ficha[0]);
        Console.WriteLine("Cliente " + ficha[1]);
        Console.WriteLine("Total " + (Convert.ToDouble(ficha[2])));
    }

    #endregion


    #region validacion 

    static string LeerLinea(string mensaje)
    {
        Console.WriteLine(mensaje);
        return Console.ReadLine() ?? "";
    }

    static string LeerTextoObligatorio(string mensaje)
    {
        string texto;

        do
        {
            texto = LeerLinea(mensaje);

            if (texto == "")
            {
                Console.WriteLine("error");
            }

        } while (texto == "");
        return texto;
    }

    static int LeerEntero(string mensaje)
    {
        int numero;

        numero = Convert.ToInt32(LeerLinea(mensaje));

        return numero;
    }


    static int LeerOpcion(string mensaje, int minimo, int maximo)
    {
        int opcion;


        do
        {
            opcion = LeerEntero(mensaje);
            if (opcion < minimo || opcion > maximo)
            {
                Console.WriteLine("Selecciona una opcion entre " + minimo + " y " + maximo);
            }
        } while (opcion < minimo || opcion > maximo);

        return opcion;
    }

    static double LeerImporte(string mensaje)
    {
        double importe;
        importe = Convert.ToDouble(LeerLinea(mensaje));
        return importe;
    }

    #endregion


}











