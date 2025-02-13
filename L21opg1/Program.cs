using L21opg1;

Dog fido = new (1,"Fido");
Dog pølse = new (2,"Pølse");
Dog berta = new (3,"Berta");
Dog plet = new (4,"Plet");
Dog hannibal = new (5,"Hannibal");

Person hans = new ("Hans","123456-7891","12345678");
Person grethe = new ("Grethe","123456-7891","12345678");
Person irma = new ("Irma","123456-7891","12345678");

hans.AddDog(fido);
hans.AddDog(pølse);

grethe.AddDog(berta);
grethe.AddDog(plet);

irma.AddDog(hannibal);

Console.WriteLine(hans.ToString());
Console.WriteLine(hans.Name + "' dogs:");
foreach (var dog in hans.Dogs)
{
    Console.WriteLine(dog.ToString());
}
Console.WriteLine();

Console.WriteLine(grethe.ToString());
Console.WriteLine(grethe.Name + "s dogs:");
foreach (var dog in grethe.Dogs)
{
    Console.WriteLine(dog.ToString());
}
Console.WriteLine();

Console.WriteLine(irma.ToString());
Console.WriteLine(irma.Name + "s dogs:");
foreach (var dog in irma.Dogs)
{
    Console.WriteLine(dog.ToString());
}
Console.WriteLine();

Console.WriteLine(fido.ToString());
Console.WriteLine();
Console.WriteLine(pølse.ToString());
Console.WriteLine();
Console.WriteLine(berta.ToString());
Console.WriteLine();
Console.WriteLine(plet.ToString());
Console.WriteLine();
Console.WriteLine(hannibal.ToString());