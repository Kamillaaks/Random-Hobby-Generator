Console.WriteLine("I heard u would like a new hobby! What's ur name?");
string name = Console.ReadLine();
Random rand = new Random();
var randomNumber = rand.Next(0, 5);


if(randomNumber == 0)
{
    Console.WriteLine($"{name}, u r now a magician, avada kedavra");
} else if(randomNumber == 1)
{
    Console.WriteLine( $"Damn {name}, ur new hobby is skiing! R u Norwegian by chance?");
} else if(randomNumber == 2)
{
    Console.WriteLine($"No new hobby for u {name} :/");
} else if(randomNumber == 3)
{
    Console.WriteLine($"Let's go horseback riding, {name}!!! <3");
} else
{
    Console.WriteLine($"{name}, u get all the hobbies!! Way to go glen coco");
}
