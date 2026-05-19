using prg_PRACTICA1_CAFETERIA;
using System;

class Program
{
    static void Main(string[] args)
    {
        string nombre;
        string tamano;
        double precio;

        //BEBIDA 1
        Console.WriteLine("Ingrese el nombre de la bebida elegida");
        nombre = Console.ReadLine();
        Console.WriteLine("Ingrese el tamano:");
        tamano = Console.ReadLine();
        Console.WriteLine("Ingrese el costo de la bebida:");
        precio = Convert.ToDouble(Console.ReadLine());

        Bebida bebida_1= new Bebida(nombre,tamano,precio);
       

        //BEBIDA 2
        Console.WriteLine("Ingrese el nombre de la bebida elegida");
        nombre = Console.ReadLine();
        Console.WriteLine("Ingrese el tamano:");
        tamano = Console.ReadLine();
        Console.WriteLine("Ingrese el costo de la bebida:");
        precio = Convert.ToDouble(Console.ReadLine());

        Bebida bebida_2 = new Bebida(nombre, tamano, precio);

        //BEBIDA 3
        Console.WriteLine("Ingrese el nombre de la bebida elegida");
        nombre = Console.ReadLine();
        Console.WriteLine("Ingrese el tamano:");
        tamano = Console.ReadLine();
        Console.WriteLine("Ingrese el costo de la bebida:");
        precio = Convert.ToDouble(Console.ReadLine());

        Bebida bebida_3 = new Bebida(nombre, tamano, precio);

        //APLICAR DESCUENTO BEBIDA 1
        bebida_1.Descuento(10);

        //METODO DE PREPARAR BEBIDAS
        Console.WriteLine("PREPARACION DE LAS BEBIDAS");
        bebida_1.Preparar();
        bebida_2.Preparar();
        bebida_3.Preparar();

        //METODO DE DESCRIPCION DE LAS BEBIDAS 
        Console.WriteLine("DECRIPCION DE LAS BEBIDAS");
        bebida_1.MostrarDescripcion();
        bebida_2.MostrarDescripcion();
        bebida_3.MostrarDescripcion();

        Console.ReadKey();
    }
}