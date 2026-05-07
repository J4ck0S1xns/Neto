using System;

// N|CLASE CON MALA ARQUITECTURA (Todo es público y desprotegido)
public abstract class Heroe 

    //clase principal tipo abstract

{
    public string nombre; // N|Campo público: Peligroso [cite: 16, 41]

    //N|cambiando de public -> private

    private int puntosVida; // N|Campo público: Peligroso [cite: 16, 41]

    //el campo privado de fuerza
    private int cantidadFuerza;
    
    //clase guerrero heredando heroe
    public class Guerrero : Heroe{

    public string Nombre
    {
        get{return nombre;}
        set{nombre = value;}
    }

    public int PuntosVida
    {
        get{return puntosVida;}
        set{puntosVida = value >= 0 ? value: 0;}
    }

    public int CantidadFuerza
    {
        get{return cantidadFuerza;}
        set{cantidadFuerza = value >= 0 ? value: 0;}
    }
    }

}
//recordatorio que cada apunte sobre el lenguaje C# lo vale para todos los demás lenguajes de programación orientada a objetos, como Java, C++, Python, etc.
class Program 
{
    static void Main() // N|Punto de entrada obligatorio 
    {
        Heroe miHeroe = new Heroe(); // N|Instanciación [cite: 10]
        
        miHeroe.nombre = "Arturo";

        //get {return miHeroe.puntosVida};

        miHeroe.PuntosVida = -500; // N|¡ERROR LÓGICO! La salud no debería ser negativa.
        
        miHeroe.CantidadFuerza = 100;
        
            //se ha agregado fuerza en la salida

        Console.WriteLine("Héroe: "+miHeroe.nombre+", Vida: "+miHeroe.PuntosVida+", Fuerza: " + miHeroe.CantidadFuerza);
    }
}