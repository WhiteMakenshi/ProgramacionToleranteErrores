Console.WriteLine("Escribe tu edads: ");
string sAge = Console.ReadLine();

// Validacion sintactica
if (!int.TryParse(sAge, out int age))
{
    Console.WriteLine($"[{sAge}] no tiene un formato de edad valido");
    return;
}

// Validacion semantica
if (age <= 0 || age > 130)
{
    Console.WriteLine($"[{age}] la edad esta fuera de un rango real");
    return;
}

if (age < 18)
{
    Console.WriteLine("Debes ser mayor de edad");
    return;
}

Console.WriteLine($"Tu edad {sAge} es correcta, continuar...");