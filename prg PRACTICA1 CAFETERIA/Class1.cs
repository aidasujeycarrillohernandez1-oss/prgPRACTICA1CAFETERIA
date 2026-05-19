using System;
using System.Collections.Generic;
using System.Text;

namespace prg_PRACTICA1_CAFETERIA
{
    internal class Bebida
    {
        //ATRIBUTOS PRIVADOS
        private string nombre;
        private string tamano;
        private double precio;

        //CONSTRUCTOR 
        public Bebida(string nombre, string tamano, double precio)
        { 
            this.nombre = nombre;
            this.tamano = tamano;
            this.precio = precio;
        }
        //METODO PARA PREPARAR LA BEBIDA
        public void Preparar() 
        {
            Console.WriteLine("Preparando un" + nombre + "Tamano" + tamano + "Con un precio de:" + precio);
        }
        //METODO PARA EL DESCUENTO 
        public void Descuento(double porcentaje)
        {
            double descuento = precio * (porcentaje / 100);
            precio = precio - descuento;
        }
        //METODO PARA MOSTRAR LA DESCRIPCION
        public void MostrarDescripcion()
        {
            Console.WriteLine("Esto es un " + nombre + "Tamano " + tamano +"Con un costo de: $" + precio);
        }

    }
}
