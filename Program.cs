
string Train()
{
    Console.WriteLine("Are you ready to leave the train? This could be your new start. Leave the train (y), Stay on (n), or Exit the game (e)?");
    string input = Console.ReadLine();
    while (input != "y" && input != "n" && input != "e")
    {
        Console.WriteLine("Hmm... that doesnt seem right. Try again.");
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
﻿Console.WriteLine("============ Welcome aboard the train! ============");
Console.WriteLine("Ready to wake up?");
Console.WriteLine("Y/N");
// read user input
// loop here. if user picked y, continue. if user picked n, close the console.
// clear the console if y was picked and continue
Console.WriteLine("...You wake up on a train...");
Console.WriteLine("You must have dozed off!");
Console.WriteLine("The people around you are all minding their own buisness, waiting for their own stop.");
Console.WriteLine("...");
Console.WriteLine("...You dont know where you're going on this train. You're on the run.");
Console.WriteLine("Oh! The train is approaching a stop. Will you get off...?");
// read user input
// loop begins here
