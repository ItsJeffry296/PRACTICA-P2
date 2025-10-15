using System;
using System.Collections.Generic;

namespace Parcial1_Polimorfismo
{
    class Program
    {
        static void Main(string[] args)
        {
            // Creamos una lista que puede almacenar distintos tipos de animales
            List<Animal> animales = new List<Animal>();

            // Agregamos objetos de diferentes clases (Perro y Gato)
            animales.Add(new Perro());
            animales.Add(new Gato());

            // Recorremos la lista y llamamos al método HacerSonido()
            // Aquí ocurre el polimorfismo: cada animal ejecuta su versión del método
            foreach (Animal animal in animales)
            {
                animal.HacerSonido();
            }
        }
    }
}
