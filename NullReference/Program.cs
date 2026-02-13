//Person person = new Person("Juan", new Address("CDMX"));
Person person = null;
//Console.WriteLine($"Hola {person.Name}");
//null condoitional 
Console.WriteLine($"Hola {person?.Name }");

int length = person?.Name?.Length ?? 0;
Console.WriteLine($"El nombre tiene {length} letras");

Console.WriteLine($"Hola {person?.Name} que es de la ciudad {person?.address?.city}");

record Address(string city);
record Person(string Name, Address address);


