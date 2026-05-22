using System;

namespace Máquina_Expendedora
{
    internal class Program
    {
        /*Justificacion
         se utilizo el tipo de dato double para los precios porque permite manejar numeros decimales, lo cual representa los precios de los productos
         se utilizo el tipo int para el inventario porque representa cantidades enteras de productos disponibles, ya que el poducto no se maneja en fracciones
         se aplico el encapsulamiento declarando los atributos en estado privado, de esta manera el inventario no puede ser modificado directamente desde program.cs. Solo se puede modificar mediante los metodos comprar y abastecer
         */
        static void Main(string[] args)
        {
            //Productos
            Producto producto1 = new Producto("Coca-Cola", 19.50, 10);
            Producto producto2 = new Producto("Pepsi", 15.50, 8);
            Producto producto3 = new Producto("Chocolate", 17.00, 5);
            Producto producto4 = new Producto("Takis Fuego", 12.00, 20);

            int opcion;
            
            //Inicia el ciclo del menu
            do
            {
                Console.Clear();
                Console.WriteLine("=====================================");
                Console.WriteLine("-- Maquina Expendedora --");
                Console.WriteLine("=====================================\n");
                Console.WriteLine("1.Ver productos");
                Console.WriteLine("2.Comprar producto");
                Console.WriteLine("3.Abastecer producto");
                Console.WriteLine("4.Salir");
                Console.Write("\nSeleccione una opción:");
                opcion= Convert.ToInt32(Console.ReadLine());
                Console.Clear();

                switch (opcion)
                {
                    case 1:
                        //Mostrar productos disponibles
                        Console.WriteLine("-- Productos disponibles --\n");
                        Console.WriteLine("1.");
                        producto1.MostrarProducto();
                        Console.WriteLine("2.");
                        producto2.MostrarProducto();
                        Console.WriteLine("3.");
                        producto3.MostrarProducto();
                        Console.WriteLine("4.");
                        producto4.MostrarProducto();
                        break;

                    case 2:
                        //Menu de compra
                        Console.WriteLine("=========================================");
                        Console.WriteLine("Seleccione el producto que desea comprar:"); 
                        Console.WriteLine("=========================================");
                        Console.WriteLine("1.Coca-Cola");
                        Console.WriteLine("2.Pepsi");
                        Console.WriteLine("3.Chocolate");
                        Console.WriteLine("4.Takis Fuego");

                        Console.Write("\nOpción:");
                        int opcionCompra = Convert.ToInt32(Console.ReadLine());

                        //solicitar cantidad
                        Console.Write("Cantidad a comprar:");
                        int cantidadCompra = Convert.ToInt32(Console.ReadLine());

                        //Realizar compra
                        switch (opcionCompra)
                        {
                            case 1:
                                producto1.Comprar(cantidadCompra);
                                break;
                            case 2:
                                producto2.Comprar(cantidadCompra);
                                break;
                            case 3:
                                producto3.Comprar(cantidadCompra);
                                break;
                            case 4:
                                producto4.Comprar(cantidadCompra);
                                break;
                            case 5:
                                Console.WriteLine("Opción no válida");
                                break;
                        }
                        break;

                    case 3:
                        //Menu de abastecer productos
                        Console.WriteLine("Seleccione un producto para abastecer:");
                        Console.WriteLine("1.Coca-Cola");
                        Console.WriteLine("2.Pepsi");
                        Console.WriteLine("3.Chocolate");
                        Console.WriteLine("4.Sabritas");

                        Console.WriteLine("\nOpción:");
                        int opcionAbastecer = Convert.ToInt32(Console.ReadLine());

                        Console.WriteLine("Cantidad a agregar:");
                        int agregar = Convert.ToInt32(Console.ReadLine());

                        switch (opcionAbastecer)
                        {
                            case 1:
                                producto1.Abastecer(agregar);
                                break;
                            case 2:
                                producto2.Abastecer(agregar);
                                break;
                            case 3:
                                producto3.Abastecer(agregar);
                                break;
                            case 4:
                                producto4.Abastecer(agregar);
                                break;
                            case 5:
                                Console.WriteLine("Opción no válida");
                                break;
                        }
                        break;
                    case 4:
                        //Salir del programa
                        Console.WriteLine("Gracias por comprar en nuestra maquina expendedora");
                        break;
                    case 5:
                        Console.WriteLine("Opción no válida");
                        break;
                }

                Console.WriteLine("\nPresione cualquier tecla para continuar...");
                Console.ReadKey();

            } while(opcion != 4);
        }
    }
}
