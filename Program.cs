void AbandonedCity()
{
    // ================================= //
    // ================================= //

    // Abandoned City
    // 3 Endings

    // ================================= //
    // ================================= //
    // Start
    Console.WriteLine("As you trip off the train, you see a destroyed and abandoned city.");
    Console.WriteLine("You look around for any sign of life.");
    Console.WriteLine("In the distance, you see a bright light right in the middle of town square.");
    Console.WriteLine("");
    Console.WriteLine("Check out the light?");
    Console.WriteLine("Y/N");
    // read user input
    // if Y, then go check the light
    // if N, then go search somewhere else
    bool checkLight = YesOrNo();
    if (checkLight)
    {
        Light();
    }
    else
    {
        // I don't know what goes here
    }
    
    void Light()
    {
        // Light
        Console.WriteLine("You decide to go for the light!");
        Console.WriteLine("On your right, you see an store with snacks.");
        Console.WriteLine("");
        Console.WriteLine("Check out the light or get some snacks?");
        Console.WriteLine("C/S");
        // read user input
        // if C, then go check the light (Light 2)
        // if S, then go for the snacks (Right)
        bool lightOverSnacks = YesOrNo();
        if (lightOverSnacks)
        {
            Light2();
        }
        else
        {
            Right(); // This isn't meant to be snacks?
        }
    }
    
    void Light2()
    {
        // Light 2
        Console.WriteLine("As you trip off the train, you see a destroyed and abandoned city.");
        Console.WriteLine("You seem closer to the bright light.");
        Console.WriteLine("You wonder if there is anyone over there.");
        Console.WriteLine("");
        Console.WriteLine("Continue to the light?");
        Console.WriteLine("Y/N");
        // read user input
        // if Y, then go check the light (Light 3)
        // if N, then go search somewhere else (Middle)
        bool continueLight = YesOrNo();
        if (continueLight)
        {
            Light3();
        }
        else
        {
            Middle();
        }
    }

    void Right()
    {
        // Right
        Console.WriteLine(".");
        Console.WriteLine("You look around for any sign of life.");
        Console.WriteLine("In the distance, you see a bright light.");
        Console.WriteLine("");
        Console.WriteLine("Check out the light?");
        Console.WriteLine("Y/N");
        // read user input
        // if Y, then go check the light ()
        // if N, then go search somewhere else ()
        bool checkLight = YesOrNo();
        if (checkLight)
        {
            Light();
        }
        else
        {
            // I don't know what goes here
        }
    }

    void Snacks()
    {
        // Snacks
        Console.WriteLine("You find a place full of snacks!");
        Console.WriteLine("You take as many as possible just in case you get hungry later.");
        Console.WriteLine("In the distance, you see what looks to be a safe house!");
        Console.WriteLine("");
        Console.WriteLine("Check out the safe house?");
        Console.WriteLine("Y/N");
        // read user input
        // if Y, then go check the safe house (Safe House)
        // if N, then go search somewhere else (Middle)
        bool checkSafeHouse = YesOrNo();
        if (checkSafeHouse)
        {
            SafeHouse();
        }
        else
        {
            Middle();
        }
    }

    void Light3()
    {
        // Light 3
        Console.WriteLine("As you trip off the train, you see a destroyed and abandoned city.");
        Console.WriteLine("You look around for any sign of life.");
        Console.WriteLine("You are finaly almost at the light!");
        Console.WriteLine("");
        Console.WriteLine("Check out the light?");
        Console.WriteLine("Y/N");
        // read user input
        // if Y, then go check the light (Light?)
        // if N, then go search somewhere else (Safe House)
        bool lightQ = YesOrNo();
        if (lightQ)
        {
            FalseHope(); // If this is the wrong path let me know
        }
        else
        {
            SafeHouse();
        }
    }

    void Middle()
    {
        // Middle
        Console.WriteLine("Infront of you stands a locked door.");
        Console.WriteLine("With enough force, you might be able to break it down.");
        Console.WriteLine("");
        Console.WriteLine("Try to break it down?");
        Console.WriteLine("Y/N");
        // read user input
        // if Y, then break it down (Hurt)
        // if N, then go somewhere else (Safe House)
        bool breakDoor = YesOrNo();
        if (breakDoor)
        {
            Hurt();
        }
        else
        {
            SafeHouse();
        }
    }

    void Hurt()
    {
        // Hurt
        Console.WriteLine("You try and ram into the door by yourself and end up getting hurt!");
        Console.WriteLine("In the distance, you see what looks to be a safe house!");
        Console.WriteLine("");
        Console.WriteLine("Go to the safe house?");
        Console.WriteLine("Y/N");
        // read user input
        // if Y, then go to the safe house (Safe House When Hurt)
        // if N, then don't (Death)
        bool safeHouse = YesOrNo();
        if (safeHouse)
        {
            SafeHouseWhenHurt();
        }
        else
        {
            Death();
        }
    }

    void SafeHouse()
    {
        // Safe House
        Console.WriteLine("You decide to go what looks to be a safe house.");
        Console.WriteLine("Sadly, there are no people here...");
        Console.WriteLine("");
        Console.WriteLine("Look harder?");
        Console.WriteLine("Y/N");
        // read user input
        // if Y, then break it down (Look)
        // if N, then don't (Lonely)
        bool lookHarder = YesOrNo();
        if (lookHarder)
        {
            Look();
        }
        else
        {
            Lonely();
        }
    }

    void SafeHouseWhenHurt()
    {
        // Safe House When Hurt
        Console.WriteLine("You decide to go what looks to be a safe house.");
        Console.WriteLine("Inside you find some stuff to patch up with.");
        Console.WriteLine("Sadly, there are no people here...");
        Console.WriteLine("");
        Console.WriteLine("Look harder?");
        Console.WriteLine("Y/N");
        // read user input
        // if Y, then break it down (Look)
        // if N, then don't (Lonely)
        bool lookHarder = YesOrNo();
        if (lookHarder)
        {
            Look();
        }
        else
        {
            Lonely();
        }
    }

    void FalseHope()
    {
        // Light?
        Console.WriteLine("By the time you make it, the day has long been over");
        Console.WriteLine("You see what was making the bright light.");
        Console.WriteLine("It was a dying street light that is slowly flickering out.");
        Console.WriteLine("...");
        Console.WriteLine("You look around for any sign of life.");
        Console.WriteLine("");
        Console.WriteLine("However, no one is here.");
        Console.WriteLine("You call out to see if anyone is here.");
        Console.WriteLine("");
        Console.WriteLine("No one hears your call.");
        Console.WriteLine("");
        Console.WriteLine("Ending 1: False Hope");
    }

    void Look()
    {
        // Look
        Console.WriteLine("You decide to just look harder.");
        Console.WriteLine("Sadly, there are no people anywhere...");
        Console.WriteLine("");
        Console.WriteLine("Look harder?");
        Console.WriteLine("Y/N");
        // read user input
        // if Y, then break it down (Look)
        // if N, then don't (Lonely)
        bool lookHarder = YesOrNo();
        if (lookHarder)
        {
            Look();
        }
        else
        {
            Lonely();
        }
    }

    void Lonely()
    {
        // Lonely
        Console.WriteLine("You decide to give up.");
        Console.WriteLine("You accept that there is no one here.");
        Console.WriteLine("When you go back to the staion, you notice that it has collapsed in on itself.");
        Console.WriteLine("");
        Console.WriteLine("You relize you are traped here...");
        Console.WriteLine("");
        Console.WriteLine("Forever.");
        Console.WriteLine("");
        Console.WriteLine("Ending 2: Lonely");
    }    

    void Death()
    {
        // Death
        Console.WriteLine("You decide to give up.");
        Console.WriteLine("In the distance, you think you see someone walking twords you.");
        Console.WriteLine("maybe it's an illusion");
        Console.WriteLine("");
        Console.WriteLine("but you will never get to know...");
        Console.WriteLine("");
        Console.WriteLine("Ending 3: Death");
    }
}
// ================================= //
// ================================= //

// Empty Room
// 2 Endings

// ================================= //
// ================================= //
// Start
Console.WriteLine("When you get off the train, you are meet with an empty waiting room.");
Console.WriteLine("Near a door, you see some snacks on a table.");
Console.WriteLine("");
Console.WriteLine("What do you want to do first?");
Console.WriteLine("W/F");
// read user input
// if W, then continue to wait
// if F, then go get some Food

// --------------------------------- //

// Waiting
Console.WriteLine("You stare at seemingly nothing as you wait.");
Console.WriteLine("Maybe there might be something to look at in here.");
Console.WriteLine("");
Console.WriteLine("Continue waiting or look around the room?");
Console.WriteLine("Y/N");
// read user input
// if Y, then continue to wait (Waiting 2)
// if N, then start looking around (Food)

// Back to Waiting 
Console.WriteLine("You stare at seemingly nothing as you wait.");
Console.WriteLine("You look back at the clock on the wall, but when you read it you cant seem to tell the time.");
Console.WriteLine("");
Console.WriteLine("Continue waiting?");
Console.WriteLine("Y/N");
// read user input
// if Y, then continue to wait (Back to Waiting 2)
// if N, then start looking around (Escape)


// Food
Console.WriteLine("On a nearby table there are a few snacks.");
Console.WriteLine("Apples, cookies and milk lay on the table for your enjoyment.");
Console.WriteLine("You wonder if they were left out for you or not.");
Console.WriteLine("");
Console.WriteLine("Continue waiting or look around the room?");
Console.WriteLine("Y/N");
// read user input
// if Y, then continue to wait (Waiting 2)
// if N, then start looking around (Door)

// --------------------------------- //

// Waiting 2
Console.WriteLine("You stare at seemingly nothing as you wait.");
Console.WriteLine("Even as the train comes back to your station, you aren't sure if you should get back on just yet...");
Console.WriteLine("");
Console.WriteLine("Continue waiting or go back on the train?");
Console.WriteLine("W/T");
// read user input
// if W, then continue to wait (Waiting 3)
// if T, then go back on to the train (go to next place)

// Back to Waiting 2
Console.WriteLine("You stare at seemingly nothing as you wait.");
Console.WriteLine("Even as the train comes back to your station, you aren't sure if you should get back on just yet...");
Console.WriteLine("");
Console.WriteLine("Continue waiting?");
Console.WriteLine("Y/N");
// read user input
// if Y, then continue to wait (Back to Waiting 3)
// if N, then start looking around (Escape)

// Door
Console.WriteLine("You check the door near the table.");
Console.WriteLine("it seem to be locked...");
Console.WriteLine("");
Console.WriteLine("Look for the key or break in?");
Console.WriteLine("L/B");
// read user input
// if L, then look for the key (Key)
// if B, then try and break in (Break)

// --------------------------------- //

// Key
Console.WriteLine("You notice that the clock and the rug look a little off");
Console.WriteLine("You wonder to yourself where to look...");
Console.WriteLine("");
Console.WriteLine("Clock or Rug?");
Console.WriteLine("C/R");
// read user input
// if C, then check the clock (Clock)
// if T, then check the rug (Rug)

// Break
Console.WriteLine("As you look around, your relize everything disapering.");
Console.WriteLine("You run at the door with a chair in your hands...");
Console.WriteLine("");
Console.WriteLine("*WHAM*");
Console.WriteLine("");
Console.WriteLine("When your eyes open, you are greeted with a very shocked woman in a suit");
Console.WriteLine("'WHY WOULD YOU DO THAT!' she screams at you. 'NOW IM NOT SAFE!'");
Console.WriteLine("");
Console.WriteLine("By opening the door, you doomed the woman and yourself.");
Console.WriteLine("");
Console.WriteLine("Now this will never happen again.");
Console.WriteLine("");
Console.WriteLine("Ending 5: Savior");

// --------------------------------- //

// Clock
Console.WriteLine("You look behind the clock and find the key!");
Console.WriteLine("");
Console.WriteLine("Use on the door or wait for the train?");
Console.WriteLine("D/T");
// read user input
// if D, then use the key on the door (Door 2)
// if T, then wait for the next train (go to next place)

// Rug
Console.WriteLine("You look under the rug and sadly don't find the key.");
Console.WriteLine("");
Console.WriteLine("Check the clock or continue waiting?");
Console.WriteLine("C/W");
// read user input
// if C, then check the clock (Clock)
// if W, then continue waiting (Back to Waiting)

// --------------------------------- //

// Waiting 3
Console.WriteLine("You stare at seemingly nothing as you wait.");
Console.WriteLine("You try to find a clock on the wall, but when you find one you cant seem to tell the time.");
Console.WriteLine("");
Console.WriteLine("Continue waiting or look around the room?");
Console.WriteLine("Y/N");
// read user input
// if Y, then continue to wait (Waiting 4)
// if N, then start looking around (Food)

// Back to Waiting 3
Console.WriteLine("You stare at seemingly nothing as you wait.");
Console.WriteLine("Even as the train comes back to your station, you aren't sure if you should get back on just yet...");
Console.WriteLine("");
Console.WriteLine("Continue waiting?");
Console.WriteLine("Y/N");
// read user input
// if Y, then continue to wait (Waiting 4)
// if N, then start looking around (Escape)

// --------------------------------- //

// Waiting 4
Console.WriteLine("You stare at seemingly nothing as you wait.");
Console.WriteLine("...");
Console.WriteLine("Even as the train returns again, you still feel someing in the back of your mind...");
Console.WriteLine("");
Console.WriteLine("Continue waiting or go back on the train?");
Console.WriteLine("W/T");
// read user input
// if W, then continue to wait (Waiting 5)
// if T, then go back on to the train (go to next place)

// --------------------------------- //

// Waiting 5
Console.WriteLine("You stare at seemingly nothing as you wait.");
Console.WriteLine("...");
Console.WriteLine("You look at the rug on the floor, but you notice it's starting to fuse with the floor.");
Console.WriteLine("");
Console.WriteLine("Continue waiting?");
Console.WriteLine("Y/N");
// read user input
// if Y, then continue to wait (Waiting 6)
// if N, then try to escape (Escape)

// --------------------------------- //

// Escape?
Console.WriteLine("You try and look for a way out.");
Console.WriteLine("There are none.");
Console.WriteLine("The door is gone.");
Console.WriteLine("Even the station disapered without a trase.");
Console.WriteLine("");
Console.WriteLine("Continue waiting?");
Console.WriteLine("Y");
// read user input
// if Y, then continue to wait (Waiting 6)


// Waiting 6
Console.WriteLine("You stare at nothing as you wait.");
Console.WriteLine("...");
Console.WriteLine("As you continue to wait, everything around you starts to shift in odd ways.");
Console.WriteLine("");
Console.WriteLine("Continue waiting.");
Console.WriteLine("Y");
// read user input
// if Y, then continue to wait (Waiting 7)

// --------------------------------- //

// Waiting 7
Console.WriteLine("You stare at nothing as you wait.");
Console.WriteLine("Everything is gone now.");
Console.WriteLine("The clock on the wall...");
Console.WriteLine("");
Console.WriteLine("The rug...");
Console.WriteLine("");
Console.WriteLine("The chair that you feel yourself sitting on is not there...");
Console.WriteLine("");
Console.WriteLine("...");
Console.WriteLine("");
Console.WriteLine("You are gone.");
Console.WriteLine("");
Console.WriteLine("Ending 4: Empty Room");
// ================================= //
// ================================= //

// Your House!
// 2 Endings

// ================================= //
// ================================= //
// Start
Console.WriteLine("As you jump off the train, you see your house in the distance!");
Console.WriteLine("You can't wait to get to your bed and have some rest.");
Console.WriteLine("You open the door and to your surprize you see a group of complete strangers on your couch...");
Console.WriteLine("");
Console.WriteLine("Ingnore them?");
Console.WriteLine("Y/N");
// read user input
// if Y, then try to go upstairs (Upstairs)
// if N, then go into the living room (Living Room)

// --------------------------------- //

// Upstairs
Console.WriteLine("You go upstairs to gt away from the odd situation.");
Console.WriteLine("Twisting and turning in your bed, you try to calm your mind and go to sleep.");
Console.WriteLine("");
Console.WriteLine("Go to bed?");
Console.WriteLine("Y/N");
// read user input
// if Y, then go to bed (Bed)
// if N, then don't go to bed (Awake)

// Living Room
Console.WriteLine("The strangers call out your name like you know each other as they ivite you onto the couch.");
Console.WriteLine("'Ain't this show just the best!' the man in a sweater says.");
Console.WriteLine("You respond with a restrained nod.");
Console.WriteLine("You continue to watch the show with them and eventualy it starsts feeling like you've known these people forever.");
Console.WriteLine("");
Console.WriteLine("Ending 6: New Family");

// --------------------------------- //

// Bed
Console.WriteLine("You decide the best thing to do for now is to go to bed.");
Console.WriteLine("Somehow, you slowly drift off to sleep...");
Console.WriteLine("");
Console.WriteLine("You wake up in a cold sweat.");
Console.WriteLine("You have a really bad feeling about this place...");
Console.WriteLine("");
Console.WriteLine("Get out or stay?");
Console.WriteLine("G/S");
// read user input
// if G, then get outta there (got to the next place)
// if S, then don't go to bed (Awake)

// Awake
Console.WriteLine("You try to fall asleep, but you can't.");
Console.WriteLine("You have no idea who these people in you house are or where your real family went.");
Console.WriteLine("...");
Console.WriteLine("You look twords the door of your room and see a little girl.");
Console.WriteLine("'You ask to many questions' she says before you final go to sleep.");
Console.WriteLine("");
Console.WriteLine("Ending 7: Questions");
// ================================= //
// ================================= //

// Mr. Fish's Abode
// 1 Ending

// ================================= //
// ================================= //
// Start
Console.WriteLine("As you fall off the train, you find yourself in the ocean with some special gear.");
Console.WriteLine("You look around for any sign of life.");
Console.WriteLine("In the distance, you see a small house.");
Console.WriteLine("");
Console.WriteLine("Check out the house?");
Console.WriteLine("Y/N");
// read user input
// if Y, then go check the house (House)
// if N, come on dude (really)

// --------------------------------- //

// House
Console.WriteLine("You decide to swim over to the house.");
Console.WriteLine("Inside, you find a fish siting at a table.");
Console.WriteLine("You decide to approch the fish.");
Console.WriteLine("As you swim twords the table the fish greets you with a 'How do you do?'");
Console.WriteLine("");
Console.WriteLine("Good or Bad?");
Console.WriteLine("G/B");
// read user input
// if G, then you are feeling good! (Good)
// if B, then you are feeling bad :( (Bad)

// really
Console.WriteLine("come on");
Console.WriteLine("you gotta go to the house");
Console.WriteLine("");
Console.WriteLine("Go to the house?");
Console.WriteLine("Y");
// read user input
// if Y, then go check the house (House)

// --------------------------------- //

// Good
Console.WriteLine("'That's just great to hear!' the fish says, 'Let's celebrate over a nice cup tea!'");
Console.WriteLine("You decide to sit down and take a break.");
Console.WriteLine("");
Console.WriteLine("After a while, the sun goes down and the last train starts to approch.");
Console.WriteLine("");
Console.WriteLine("Go to the train or stay the night?");
Console.WriteLine("T,S");
// read user input
// if T, then go back to the train (Leave)
// if S, then go stay the night (Staying Over)

// Bad
Console.WriteLine("'I'm so sorry to hear that.' the fish says, 'Would a cup tea cheer you up?'");
Console.WriteLine("You decide to sit down and take a break.");
Console.WriteLine("");
Console.WriteLine("After a while, the sun goes down and the last train starts to approch.");
Console.WriteLine("");
Console.WriteLine("Go to the train or stay the night?");
Console.WriteLine("T,S");
// read user input
// if T, then go back to the train (Leave)
// if S, then go stay the night (Staying Over)

// --------------------------------- //

// Leave
Console.WriteLine("You decide to swim back to the train.");
Console.WriteLine("As a thank you gift, the fish gave you a starfish shaped hair clip!");
Console.WriteLine("");
Console.WriteLine("Time to go?");
Console.WriteLine("Y");
// read user input
// if Y, then it's time to get on the train! (go to next pace)

// Stay
Console.WriteLine("As the last train passes by, you decide to stay the night here.");
Console.WriteLine("You and the fish stay up late talking about your journey here and what brought him here.");
Console.WriteLine("");
Console.WriteLine("As he rambles on and on, you start to feel yourself drift off to sleep.");
Console.WriteLine("");
Console.WriteLine("Ending 8: Mr. Fish");
// ================================= //
﻿bool gameActive = true;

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

int nextScene = scenes.Length; // this sets the next scene to the size of the scenes array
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

