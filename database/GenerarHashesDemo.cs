#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

using System.Text;
using Microsoft.AspNetCore.Identity;

if (Console.IsInputRedirected)
{
    Console.Error.WriteLine("Ejecute el auxiliar en una terminal interactiva.");
    return 1;
}

var hasher = new PasswordHasher<string>();
var hashAdmin = CrearHash("admin.demo@inventario.test", hasher);
var hashEmpleado = CrearHash("empleado.demo@inventario.test", hasher);

Console.WriteLine("En la misma sesión de MySQL en que ejecutará 02_datos_demostracion.sql:");
Console.WriteLine($"SET @hash_admin = '{hashAdmin}';");
Console.WriteLine($"SET @hash_empleado = '{hashEmpleado}';");
return 0;

static string CrearHash(string correo, PasswordHasher<string> hasher)
{
    var clave = new StringBuilder();
    do
    {
        clave.Clear();
        Console.Write($"Contraseña de {correo} (entrada oculta): ");
        while (true)
        {
            var tecla = Console.ReadKey(intercept: true);
            if (tecla.Key == ConsoleKey.Enter)
                break;
            if (tecla.Key == ConsoleKey.Backspace && clave.Length > 0)
                clave.Length--;
            else if (!char.IsControl(tecla.KeyChar))
                clave.Append(tecla.KeyChar);
        }
        Console.WriteLine();
    }
    while (string.IsNullOrWhiteSpace(clave.ToString()));

    return hasher.HashPassword(correo, clave.ToString());
}
