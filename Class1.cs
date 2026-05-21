using System;
using System.Collections.Generic;
using System.Text;

namespace Máquina_Expendedora
{
    public class Producto
    {
        //Atributos
        private string nombre;
        private double precio;
        private int inventario;

        //Constructor para inicializar
        public Producto(string nombre, double precio, int inventario)
        {
            this.nombre = nombre;
            this.precio = precio;
            this.inventario = inventario;
        }

        //Metodo para mostrar el producto
        public void MostrarProducto()
        {
            Console.WriteLine($"Producto: {nombre}");
            Console.WriteLine($"Precio: ${precio}");
            Console.WriteLine($"Inventario: {inventario}\n");
        }

        //Metodo para comprar el producto
        public void Comprar(int cantidad)
        {
            //verificar que la cantidad sea mayor a 0
            if (cantidad <= 0)
            {
                Console.WriteLine("Cantidad mayor a 0");
                return;
            }
            //verificar si hay suficiente inventario
            if (cantidad <= inventario)
            {
                double total = cantidad * precio;
                inventario -= cantidad;
                Console.WriteLine("Compra exitosa...");
                Console.WriteLine("Total a pagar: $" + total);
            }
            else
            {
                Console.WriteLine("No hay suficiente inventario");
            }
            //mostrar inventario actualizado
            Console.WriteLine($"Existencias restantes: {inventario}");
        }

        //Metodo para agregar inventario
        public void Abastecer(int cantidad)
        {
            if (cantidad > 0)
            {
                inventario += cantidad;
                Console.WriteLine("Inventario actualizado");

            }
            else
            {
                Console.WriteLine("Cantidad invalida");
            }
        }
    }
}
