
string Train()
{
    Console.WriteLine("Would you like to leave the train (y), stay on (n), or exit the game (e)?");
    string input = Console.ReadLine();
    while (input != "y" && input != "n" && input != "e")
    {
        Console.WriteLine("input failed try again");
        input = Console.ReadLine();
    }
    return input;
}

bool gameActive = true;
while (gameActive)
{
    string answer = Train();
    if (answer == "y")
    {
        //visit scene    
    }
    else if (answer == "n")
    {
        //train continues to next stop
    }
    else if (answer == "e")
    {
        gameActive = false;
        continue;
    }
    
}
