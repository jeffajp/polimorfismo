class Datos
{
    public virtual void saludar()
    {
        Console.WriteLine("Hola mucho gusto: ");

    }
    class Alumno: Datos
    {
        public override void saludar()
        {
            Console.WriteLine(" mi nombre es: "); 
        }
    }
    class Docente: Datos
    {
        public override void saludar()
        {
            Console.WriteLine("imparto el curso de: ");
        }
    }
    class 
}