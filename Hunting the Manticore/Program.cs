int player1()
{
    Console.WriteLine("player 1 pls enter your (1 to 100)");
    int range = Convert.ToInt32(Console.ReadLine());
    return range;
}
int range = player1(), Manticore=15,city=10,trun=1;
while (true) { 
    if(range<1 && range > 100)
    {
        Console.WriteLine(" pls enter a num 1 to 100");
        range = player1();
    }
    else {
        Console.Clear();
        break;
    }
}
int player2()
{
    Console.WriteLine("player 2 pls enter the num 1 to 100");
    int ShotRange = Convert.ToInt32(Console.ReadLine());
    return ShotRange;
}
while (true)
{
    Console.WriteLine("-----------------------------------------------------------------------------------");
    Console.Write("STATUS: " + "Round: " + trun + " city: " + city + "/10  Manticore: " + Manticore + "/15");
    if (trun % 3 != 0 && trun % 5 != 0)
    {
        Console.WriteLine("The cannon is expected to deal 1 damage this round." + '\n' + "Enter desired cannon range: ");
        int shotrange = player2();
        if (game(range, shotrange) == 1)
        {
            Console.WriteLine("That round was a DIRECT HIT!");
            Manticore--;
        }
        else
        {
            city--;
        }
    }
    else if (trun % 3 == 0 && trun % 5 != 0 || trun % 3 != 0 && trun % 5 == 0)
    {
        Console.WriteLine("The cannon is expected to deal 3 damage this round." + '\n' + "Enter desired cannon range: ");
        int shotrange = player2();
        if (game(range, shotrange) == 1)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("That round was a DIRECT HIT!");
            Manticore -= 3;
            Console.ResetColor();
        }
        else
        {
            city--;
        }
    }
    else
    {
        Console.WriteLine("The cannon is expected to deal 5 damage this round." + '\n' + "Enter desired cannon range: ");
        int shotrange = player2();
        if (game(range, shotrange) == 1)
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("That round was a DIRECT HIT!");
            Manticore -= 5;
            Console.ResetColor();
        }
        else { 
            city--;
        }
    }
    trun++;
    Console.WriteLine("-----------------------------------------------------------------------------------");
    if(Manticore<0 ||  city < 0)
    {
        break;
    }
}
int game(int range ,int shotrange)
{
    if (range == shotrange)
    {
        return 1;
    }
    else if (range > shotrange)
    {
        Console.WriteLine("That round FELL SHORT of the target.");
        return 0;
    }
    else {
        Console.WriteLine("That round OVERSHOT the target.");
        return 0;
    }
}
Console.Clear();
if(Manticore <= 0)
{
    Console.WriteLine("The Manticore has been destroyed! The city of Consolas has been saved!");
}
if(city <= 0)
{
    Console.WriteLine("City has been destroyed! ");
}