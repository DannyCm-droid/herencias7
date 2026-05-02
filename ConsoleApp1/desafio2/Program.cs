using System;

// Interfaz
public interface INotificable
{
    void Notificar(string mensaje);
}

// Implementación Email
public class NotificacionEmail : INotificable
{
    public string DireccionCorreo { get; set; }

    public void Notificar(string mensaje)
    {
        Console.WriteLine("Enviando Email a " + DireccionCorreo);
        Console.WriteLine("Mensaje: " + mensaje);
    }
}

// Implementación WhatsApp
public class NotificacionWhatsApp : INotificable
{
    public string NumeroTelefono { get; set; }

    public void Notificar(string mensaje)
    {
        Console.WriteLine("Enviando WhatsApp al número " + NumeroTelefono);
        Console.WriteLine("Mensaje: " + mensaje);
    }
}

// Implementación SMS
public class NotificacionSMS : INotificable
{
    public string NumeroTelefono { get; set; }

    public void Notificar(string mensaje)
    {
        Console.WriteLine("Enviando SMS al número " + NumeroTelefono);
        Console.WriteLine("Mensaje: " + mensaje);
    }
}

// Programa principal
class Program
{
    static void Main(string[] args)
    {
        // Instancias
        NotificacionEmail email = new NotificacionEmail();
        email.DireccionCorreo = "ejemplo@gmail.com";

        NotificacionWhatsApp whatsapp = new NotificacionWhatsApp();
        whatsapp.NumeroTelefono = "12345678";

        NotificacionSMS sms = new NotificacionSMS();
        sms.NumeroTelefono = "87654321";

        // Uso de los métodos
        email.Notificar("Hola desde Email");
        Console.WriteLine();

        whatsapp.Notificar("Hola desde WhatsApp");
        Console.WriteLine();

        sms.Notificar("Hola desde SMS");
    }
}