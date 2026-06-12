using System;

// Clase Persona
public class Persona
{
    protected int edad;

    public void Saludar()
    {
        Console.WriteLine("Hola");
    }

    public void SetEdad(int edad)
    {
        this.edad = edad;
    }
}

// Clase Estudiante que hereda de Persona
public class Estudiante : Persona
{
    public void Estudiar()
    {
        Console.WriteLine("Estoy estudiando");
    }

    public void VerEdad()
    {
        Console.WriteLine("Mi edad es: " + edad + " años");
    }
}

// Clase Profesor que hereda de Persona
public class Profesor : Persona
{
    public void Explicar()
    {
        Console.WriteLine("Estoy explicando");
    }
}

// Clase principal
class Program
{
    static void Main(string[] args)
    {
        Estudiante estudiante = new Estudiante();
        estudiante.SetEdad(18);
        estudiante.Saludar();
        estudiante.VerEdad();
        estudiante.Estudiar();

        Console.WriteLine();

        Profesor profesor = new Profesor();
        profesor.SetEdad(40);
        profesor.Saludar();
        profesor.Explicar();

        Console.ReadKey();
    }
}
