// See https://aka.ms/new-console-template for more information


Console.WriteLine("Svara med 1, 2 eller 3");
int hitpoints = 30;
Console.WriteLine($"Du har {hitpoints} start poäng");



Console.WriteLine("Vart ligger Stockholm?");
Console.WriteLine("1, Sverige 2, Danmark 3, Ryssland");

string q1 = Console.ReadLine();




if (q1 == "1")
{
    hitpoints = hitpoints + 10;
    Console.WriteLine("Rätt svar");
    Console.WriteLine("När pågick Andra världskriget?");
    Console.WriteLine("1, 1500-1520 2, 1939-1945 3, 2006-2012");
}
if (q1 == "2")
{
    hitpoints = hitpoints - 10;
    Console.WriteLine("Fel svar. Sverige är i stockholm för sjutton.");
    Console.WriteLine("När pågick Andra världskriget?");
    Console.WriteLine("1, 1500-1520 2, 1939-1945 3, 2006-2012");
}
if (q1 == "3")
{
    hitpoints = hitpoints - 10;
    Console.WriteLine("Fel svar. Sverige är i stockholm för sjutton.");
    Console.WriteLine("När pågick Andra världskriget?");
    Console.WriteLine("1, 1500-1520 2, 1939-1945 3, 2006-2012");
}
else
{
    Console.WriteLine("Följ instruktionerna och svara med 1, 2 eller 3. :( ");
    hitpoints = hitpoints - 5;
}



string q2 = Console.ReadLine();

if (q2 == "2")
{

    Console.WriteLine("Rätt svar");
    hitpoints = hitpoints + 10;
    Console.WriteLine("När är Vides födelsedag?");
    Console.WriteLine("1, 28 februari 2, 30 april 3, 11 september");
}
if (q2 == "1")
{
    Console.WriteLine("Fel svar. Rätt svar är nr 1939-1945");
    hitpoints = hitpoints - 10;
    Console.WriteLine("När är Vides födelsedag?");
    Console.WriteLine("1, 28 februari 2, 30 april 3, 11 september");

}
if (q2 == "3")
{
    Console.WriteLine("Fel svar. Rätt svar är nr 1939-1945");
    hitpoints = hitpoints - 10;
    Console.WriteLine("När är Vides födelsedag?");
    Console.WriteLine("1, 28 februari 2, 30 april 3, 11 september");

}
else
{
    Console.WriteLine("Följ instruktionerna och svara med 1, 2 eller 3. :( ");
    hitpoints = hitpoints - 5;
}

string q3 = Console.ReadLine(); 
if (q3 == "3")
{
    Console.WriteLine("Rätt svar");
    hitpoints = hitpoints + 10;

}
if (q3 == "2")
{
    hitpoints = hitpoints - 10;
    Console.WriteLine("Fel svar. Rätt svar var 11 september");
}
if (q3 == "1")
{
    hitpoints = hitpoints - 10;
    Console.WriteLine("Fel svar. Rätt svar var 11 september");
}
else
{
    Console.WriteLine("Följ instruktionerna och svara med 1, 2 eller 3. :( ");
    hitpoints = hitpoints - 5;
}

if (hitpoints > 59)
{
    Console.WriteLine($"Grattis! du fick {hitpoints} poäng!");

}
else
{
    Console.WriteLine("Bra kämpat!");
    Console.WriteLine($"Du fick {hitpoints} poäng");
}
if (hitpoints <= 0)
{
    Console.WriteLine("0 poäng? skill issue"); 

}
Console.ReadLine();


//int hitpoints = 100 - 50;

//hitpoints = hitpoints - 10;
//hitpoints -= 5;
//hitpoints--;
//Console.WriteLine(hitpoints);

//if (hitpoints < 100)
{
    //Console.WriteLine("Skill issue");
}
//Console.ReadLine();