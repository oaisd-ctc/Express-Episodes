Intro();

void Intro()
{
    Console.WriteLine("============ Welcome aboard the train! ============");
    Console.WriteLine("Ready to wake up?");
    Console.WriteLine("Y/N");
    if (PlayerInput() == true)
    {
        Console.Clear();
        Console.WriteLine("...You wake up on a train...");
        Console.WriteLine("You must have dozed off!");
        Console.WriteLine("The people around you are all minding their own buisness, waiting for their own stop.");
        Console.WriteLine("...");
        Console.WriteLine("...You dont know where you're going on this train. You're on the run.");
        Console.WriteLine("Oh! The train is approaching a stop. Will you get off...?");
        // go to main loop
    }    
    else
        Console.WriteLine("You'd rather keep dreaming... I see. You can't stay here forever, you gotta wake up at some point...");
}

bool PlayerInput()
{
    string input = Console.ReadLine();
    while (input.ToLower() != "y" && input.ToLower() != "n")
    {
        Console.WriteLine("Neither? That is not an option, silly. Try again!");
        input = Console.ReadLine();
    }
    if (input.ToLower() == "y")
        return true; // returns true if input is "y" or "Y"
    return false; // returns false if input is "n" or "N"
}

string Train()
{
    Console.WriteLine("Are you ready to leave the train? This could be your new start. Leave the train (y), or stay on (n)?");
    string input = Console.ReadLine();
    while (input.ToLower() != "y" && input.ToLower() != "n")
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
    
}
