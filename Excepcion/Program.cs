using Excepcion;

bool isOver = false;

do
{
    try
    {
        Console.WriteLine("Escribe un numero: ");
        int a = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Escribe otro numero: ");
        int b = Convert.ToInt32(Console.ReadLine());

        if (a < 0 || b < 0)
        {
            throw new NegativeExcepcion();
        }

        int resultado = a / b;

        Console.WriteLine("El resultado de la division es: " + resultado);

        isOver = true;
    }
    catch (NegativeExcepcion ex)
    {
        Console.WriteLine(ex.Message);
    }
    catch (FormatException ex)
    {
        Console.WriteLine("Debes de introducir solo numeros");
    }
    catch (DivideByZeroException ex)
    {
        Console.WriteLine("Error: No se puede dividir por cero.");
    }
    catch (OverflowException ex)
    {
        Console.WriteLine("Escibe numeros pequeños.");
    }
    catch (Exception ex)
    {
        Console.WriteLine("Ha ocurrido un error: " + ex.Message);

    }
    finally
    {
        Console.WriteLine("..........................................");
    } 
} while (!isOver);

Console.WriteLine("Programa finalizado.");