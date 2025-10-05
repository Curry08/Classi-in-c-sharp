using Classi1;

Persona persona1 = new Persona();

Console.WriteLine("Inserisci nome:");
persona1.Nome = Console.ReadLine();

Console.WriteLine("Inserisci cognome:");
persona1.Cognome = Console.ReadLine();

Console.WriteLine("Inserisci età:");
persona1.Eta = int.Parse(Console.ReadLine());

Console.WriteLine(persona1.ToString());
persona1.BuonCompleanno();
Console.WriteLine(persona1.ToString());

//esempio Parse
Persona persona2 = new Persona();
string dati = "Anwar,Courri,3";
persona2 = Persona.Parse(dati);
Console.WriteLine(persona2.ToString());
