using System;

namespace Parcial1_Polimorfismo
{
    class Gato : Animal
    {
        public override void HacerSonido()
        {
            Console.WriteLine("El Gato dice: Miauuu");
        }
    }
}
