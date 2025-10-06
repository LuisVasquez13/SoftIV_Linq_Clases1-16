LinqQueries queries = new LinqQueries(); // instancia de la clase LinqQueries

bool ciclo = true; // variable para controlar el ciclo del menu
int opcion; // variable para almacenar la opcion del usuario
while (ciclo)
{
    // Menu
    Console.WriteLine("\nSeleccione una opcion del menu:");
    Console.WriteLine("1. Toda la coleccion");
    Console.WriteLine("2. Libros publicados despues del 2000");
    Console.WriteLine("3. Libros que tengan mas de 250 paginas y contengan 'in Action' en el titulo");
    Console.WriteLine("4. Todos los libros tienen status?");
    Console.WriteLine("5. Algun libro fue publicado en 2005?");
    Console.WriteLine("6. Libros de Python");
    Console.WriteLine("7. Libros de Java por orden ascendente");
    Console.WriteLine("8. Libros que tienen mas de 450 paginas ordenados por numero de paginas descendente");
    Console.WriteLine("9. Los 3 libros mas recientes de Java");
    Console.WriteLine("10. Tercer y cuarto con mas de 400 paginas");
    Console.WriteLine("11. Tres primeros libros filtrados con Select");
    Console.WriteLine("0. Salir");

    // Leer opcion del usuario
    try{ // manejo de excepcion si el usuario ingresa un valor no numerico
        Console.Write("\nOpcion: ");
        opcion = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine();
    }
    catch (FormatException){ // si el usuario ingresa un valor no numerico
        Console.WriteLine("\nError: Debe ingresar un numero entero.");
        Console.Write("\nPresione cualquier tecla para continuar...");
        Console.ReadKey();
        Console.Clear();
        continue; // volver al inicio del ciclo
    }
    
    // Ejecutar la opcion seleccionada
    switch (opcion)
    {
        case 1: // Toda la coleccion
            ImprimirValores(queries.TodaLaColeccion());
            Console.Write("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
            Console.Clear();
            break;
        case 2: // Libros publicados despues del 2000
            ImprimirValores(queries.LibrosDespuesde2000());
            Console.Write("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
            Console.Clear();
            break;
        case 3: // Libros con mas de 250 paginas y que contengan 'in Action' en el titulo
            ImprimirValores(queries.LibrosConMasde250PagConPalabrasInAction());
            Console.Write("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
            Console.Clear();
            break;
        case 4: // Todos los libros tienen status
            Console.WriteLine($"Todos los libros tienen status? - {queries.TodosLosLibrosTienenStatus()}");
            Console.Write("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
            Console.Clear();
            break;
        case 5: // Algun libro fue publicado en 2005
            Console.WriteLine($"Algun libro fue publicado en 2005? - {queries.SiAlgunLibroFuePublicado2005()}");
            Console.Write("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
            Console.Clear();
            break;
        case 6: // Libros de Python
            ImprimirValores(queries.LibrosdePython());
            Console.Write("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
            Console.Clear();
            break;
        case 7: // Libros de Java por orden ascendente
            ImprimirValores(queries.LibrosdeJavaPorAscendente());
            Console.Write("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
            Console.Clear();
            break;
        case 8: // Libros con mas de 450 paginas ordenados por num de paginas descendente
            ImprimirValores(queries.Librosdemasde450pagOrdenadosPorNumPagDescendente());
            Console.Write("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
            Console.Clear();
            break;
        case 9: // Tres libros mas recientes de Java
            ImprimirValores(queries.TresPrimerosLibrosJavaOrdenadosPorFecha());
            Console.Write("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
            Console.Clear();
            break;
        case 10: // Tercer y cuarto con mas de 400 paginas
            ImprimirValores(queries.TerceryCuartoLibroDeMas400pag());
            Console.Write("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
            Console.Clear();
            break;
        case 11: // Tres primeros libros filtrados con Select
            ImprimirValores(queries.TresPrimerosLibrosDeLaColeccion());
            Console.Write("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
            Console.Clear();
            break;
        case 0: // salir
            ciclo = false;
            Console.Clear();
            break;
        default: // si el usuario ingresa una opcion no valida
            Console.WriteLine("Opcion no valida. Intente de nuevo.");
            Console.Write("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
            Console.Clear();
            break;
    }
}

// IEnumerable es una interfaz que define un metodo GetEnumerator que devuelve un enumerador que itera a traves de una coleccion
void ImprimirValores(IEnumerable<Book> listdelibros) 
{
    // Formato de tabla
    Console.WriteLine("{0, -60} {1, 15} {2, 15}\n", "Titulo", "N. Paginas", "Fecha publicacion");
    // Imprimir cada libro
    foreach (var item in listdelibros)
    {
        Console.WriteLine("{0, -60} {1, 15} {2, 15}", item.Title, item.PageCount, item.PublishedDate.ToShortDateString());
    }
}