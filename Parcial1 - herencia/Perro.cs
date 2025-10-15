using System;

namespace Parcial1_Polimorfismo
{
    class Perro : Animal
    {
        // Sobrescribimos el método para que tenga su propio comportamiento
        public override void HacerSonido()
        {
            Console.WriteLine("El Perro dice: Guau, guau");
        }
    }
}
