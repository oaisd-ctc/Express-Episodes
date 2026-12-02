bool gameActive = true;

Intro();

void Intro()
{
    Console.WriteLine("============ Welcome aboard the train! ============");
    Console.WriteLine("Ready to wake up?");
    Console.WriteLine("Y/N");
    if (YesOrNo() == true)
    {
        Console.Clear();
        Console.WriteLine("...You wake up on a train...");
        Console.WriteLine("You must have dozed off!");
        Console.WriteLine("The people around you are all minding their own buisness, waiting for their own stop.");
        Console.WriteLine("...");
        Console.WriteLine("...You dont know where you're going on this train. You're on the run.");
        Console.WriteLine("Oh! The train is approaching a stop. Will you get off...?");
        gameActive = true; // this allows the game to continue
    }    
    else
    {
        Console.WriteLine("You'd rather keep dreaming... I see. You can't stay here forever, you gotta wake up at some point...");
        gameActive = false; // this will end the game
    }
}

while (gameActive) // main loop
{
    // check available scenes
    Console.WriteLine("Are you ready to leave the train? This could be your new start. Leave the train (y), or stay on (n)?");
    bool leaveTrain = YesOrNo();
    if (leaveTrain == true)
    {
        Console.WriteLine("Visit scene");
        //visit scene    
    }
    else if (leaveTrain == false)
    {
        Console.WriteLine("Train continues to next stop");
        //train continues to next stop
    }
    
}

bool YesOrNo() // ask the player a yes or no question. Ask the question in the console before using the function. returns true for yes "y", and false for no "n".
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

