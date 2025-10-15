using System;

namespace Parcial1_Polimorfismo
{
    // Clase base
    class Animal
    {
        public virtual void HacerSonido()
        {
            Console.WriteLine("El animal hace un sonido.");
        }
    }
}
