namespace PracticaBasica
{
    using System;

    /*
        public class Libro
        {
            public string Titulo { get; set; } = "";
            public string Autor { get; set; } = "";
            public int Paginas { get; set; }

            public void MostrarInformacion()
            {
                Console.WriteLine($"Título: {Titulo}, Autor: {Autor}, Páginas: {Paginas}");
            }
        }

    class Program
    {
        static void Main(string[] args)
        {
            // Crear objeto Libro
            Libro miLibro = new Libro();
            miLibro.Titulo = "25 maneras de ganarse a la gente";
            miLibro.Autor = "John C. Maxwell";
            miLibro.Paginas = 90;

            // Mostrar datos
            miLibro.MostrarInformacion();

            Console.ReadKey();
        }
    }
    


    public class Persona
    {
        public string Nombre { get; set; }
        public int Edad { get; set; }
    }

    public class Estudiante : Persona
    {
        public string Grado { get; set; }

        public void MostrarInformacionEstudiante()
        {
            Console.WriteLine($"Nombre: {Nombre}, Edad: {Edad}, Grado: {Grado}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Estudiante estudiante1 = new Estudiante();
            estudiante1.Nombre = "Justin Mercado";
            estudiante1.Edad = 14;
            estudiante1.Grado = "3ero Secundaria";

            estudiante1.MostrarInformacionEstudiante();
            Console.ReadKey();
        }
    }
*/
    public class InstrumentoMusical
    {
        public virtual void Tocar()
        {
            Console.WriteLine("Tocando un instrumento musical...");
        }
    }

    public class Guitarra : InstrumentoMusical
    {
        public override void Tocar()
        {
            Console.WriteLine(" Tocando la guitarra negra.");
        }
    }

    public class Piano : InstrumentoMusical
    {
        public override void Tocar()
        {
            Console.WriteLine(" Tocando el piano Casio CTS200.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<InstrumentoMusical> instrumentos = new List<InstrumentoMusical>();

            instrumentos.Add(new Guitarra());
            instrumentos.Add(new Piano());

            foreach (InstrumentoMusical instrumento in instrumentos)
            {
                instrumento.Tocar();
            }

            Console.ReadKey();
        }
    }

}
