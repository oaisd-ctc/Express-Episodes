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

int[] scenes = [1,2,3]; // add a number here if you add a new scene
Random.Shared.Shuffle(scenes); // this randomizes the order of scenes

int nextScene = scenes.Length; // this sets the current scene to the size of the scenes array
int currentScene = 0;
int scenesSkipped = 0; // this tracking how many times the player does not exit the train, for the stayed ending

while (gameActive) // main loop
{
    if (scenesSkipped < scenes.Length && nextScene >= 1) // if the player has not skipped all available scenes, and the current scene is not less than 1 (for the next step)
    {
        nextScene -= 1;
        currentScene = scenes[nextScene]; // sets the current scene to the next scene in the order. If it was 0 in the last step it would be -1 now and would try to reach a scene that doesn't exist
    }
    else if (scenesSkipped == scenes.Length) // if the player has skipped all scenes run the stayed ending
    {
        StayedEnding();
        gameActive = false;
        continue;
    }
    else // if the game is out of scenes to visit
    {
        Console.WriteLine("Ending");
        gameActive = false;
        continue;
        // other ending
    }

    Console.WriteLine("Are you ready to leave the train? This could be your new start. Leave the train (y), or stay on (n)?");
    bool leaveTrain = YesOrNo();
    if (leaveTrain == true)
    { // to make the scene visitable add an else if statement here and ask if the scene is the new scene that was added to the scenes array (for example 4)
        Console.WriteLine("Visit scene");
        if (currentScene == 1)
        { // Add a function here that runs the scene
            Console.WriteLine("scene 1");
            // visit scene 1. 
        }
        else if (currentScene == 2)
        {
            // visit scene 2
            Console.WriteLine("scene 2");
        }
        else if (currentScene == 3)
        {
            Console.WriteLine("scene 3");
            // visit scene 3
        }

    }
    else if (leaveTrain == false) // if the player stays on the train
    {
        Console.WriteLine("Train continues to next stop");
        scenesSkipped += 1;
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



void StayedEnding()
{

// if all options are exhausted, this message is shown:

Console.WriteLine("You continue to pass every single stop the train reaches.");
Console.WriteLine("You never leave the train. You always stay. You watch other passengers leave, but you always remain.");
Console.WriteLine("You're scared of what will happen if you leave.");
Console.WriteLine("...");
Console.WriteLine("Eventually, the conductor asks you to leave the train. You refuse.");
Console.WriteLine("The conductor kicks you off the train anyways, it is his train after all.");
Console.WriteLine("... and you are greeted with... Nothing. You're in an void. Forever trapped in this void.");
Console.WriteLine("You accept your fate. What else can you do?");
Console.WriteLine("============ Uh Oh! ============");
Console.WriteLine("It seems you got trapped in the void. Well... Would you like a second chance?");
Console.WriteLine("Y/N");

// user input here
// if user says yes this message is shown:

// if possible, simulate loading times for this message?
Console.WriteLine("Setting it all back to where it started ...");
// restart

// if user says no:

Console.WriteLine("Guess you'll stay here then. Have fun.");

// close
}

