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
    Console.WriteLine("A thin layer of fog covers the entire city.");
    Console.WriteLine("You look around for any sign of life. Nothing. Even the trees are leafless with no sign of life.");
    Console.WriteLine("It's just... Empty.");
    Console.WriteLine("Through the haze, you see a bright light but it's hard to tell exactly what it is.");
    Console.WriteLine("...");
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
        Middle();
    }
    // --------------------------------- //

    void Light()
    {
        // Light
        Console.WriteLine("You decide to go for the light!");
        Console.WriteLine("On your right, you see an store with a flickering neon sign that shines through the fog.");
        Console.WriteLine("You wipe some dust off a window and see snacks in the inside the store!");
        Console.WriteLine("...You look back at the light");
        Console.WriteLine("");
        Console.WriteLine("Check out the light (y) or get some snacks?(n)");
        Console.WriteLine("Y/N");
        // read user input
        // if C, then go check the light (Light 2)
        // if S, then go for the snacks (Snacks)
        bool checkLightOverSnacks = YesOrNo();
        if (checkLightOverSnacks)
        {
            Light2();
        }
        else
        {
            Snacks();
        }
        // --------------------------------- //
    }

    void Light2()
    {
        // Light 2
        //Console.WriteLine("As you trip off the train, you see a destroyed and abandoned city.");
        Console.WriteLine("You walk towards the light instead.");
        Console.WriteLine("You seem closer to the bright light...");
        Console.WriteLine("You wonder if there is anyone over there...");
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

    // Right ???
    // Console.WriteLine("");
    // Console.WriteLine("You continue towards the light.");
    // Console.WriteLine("It's getting brighter and brighter, but will this really be worth it?");
    // Console.WriteLine("");
    // Console.WriteLine("Check out the light?");
    // Console.WriteLine("Y/N");
    // read user input
    // if Y, then go check the light ()
    // if N, then go search somewhere else ()

    void Snacks()
    {
        // Snacks
        Console.WriteLine("You enter the store and hear an old song playing through the broken speakers.");
        Console.WriteLine("The place is fully stocked with dusty, expired snacks from... 2008. Yum.");
        Console.WriteLine("You take as many as possible just in case you get hungry later. It's better than nothing.");
        Console.WriteLine("In the distance, you see what looks to be a safe house!");
        Console.WriteLine("");
        Console.WriteLine("Check out the safe house?");
        Console.WriteLine("Y/N");
        // read user input
        // if Y, then go check the safe house (Safe House)
        // if N, then go search somewhere else (Middle)
        bool safeHouse = YesOrNo();
        if (safeHouse)
        {
            SafeHouse();
        }
        else
        {
            Middle();
        }
        // --------------------------------- //
    }

    void Light3()
    {
        // Light 3
        //Console.WriteLine("As you trip off the train, you see a destroyed and abandoned city.");
        Console.WriteLine("Still no sign of life. It's strange... Everyone is just gone. It's uncomfortably quiet.");
        Console.WriteLine("You are almost at the light!");
        Console.WriteLine("...");
        Console.WriteLine("Check out the light?");
        Console.WriteLine("Y/N");
        // read user input
        // if Y, then go check the light (Light?)
        bool lightAgain = YesOrNo();
        if (lightAgain)
        {
            LightQ();
        }
        else
        {
            SafeHouse();   
        }
        // if N, then go search somewhere else (Safe House)
    }
    void Middle()
    {
        // Middle
        Console.WriteLine("After walking for a while, you find a locked door that has decayed over time.");
        Console.WriteLine("With enough force, you might be able to break it down.");
        Console.WriteLine("It's locked for a reason right? Maybe theres something useful in there.");
        Console.WriteLine("...");
        Console.WriteLine("Try to break it down?");
        Console.WriteLine("Y/N");
        // read user input
        // if Y, then break it down (Hurt)
        // if N, then go somewhere else (Safe House)
        bool breakDown = YesOrNo();
        if (breakDown)
        {
            Hurt();
        }
        else
        {
            SafeHouse();
        }

        // --------------------------------- //
    }

    void Hurt()
    {
        // Hurt
        Console.WriteLine("You try and break down the door by yourself and end up getting injured!");
        Console.WriteLine("The door didn't even budge... what a waste of effort!");
        Console.WriteLine("In the distance, you see what looks to be a safe house! It might have supplies that could help you.");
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
        Console.WriteLine("You decide to go to what looks to be a safe house.");
        Console.WriteLine("Sadly, there are no people here...");
        Console.WriteLine("The place looks untouched. Theres just a layer of dust over everything.");
        Console.WriteLine("");
        Console.WriteLine("Look further?");
        Console.WriteLine("Y/N");
        // read user input
        // if Y, then break it down (Look)
        // if N, then don't (Lonely)
        bool look = YesOrNo();
        if (look)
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
        Console.WriteLine("Inside you find some stuff to patch up with. It looks fairly old, but it works and thats what matters.");
        Console.WriteLine("Sadly, there are no people here...");
        Console.WriteLine("The place looks untouched. Theres just a layer of dust over everything.");
        Console.WriteLine("");
        Console.WriteLine("Look further?");
        Console.WriteLine("Y/N");
        // read user input
        // if Y, then break it down (Look)
        // if N, then don't (Lonely)
        bool look = YesOrNo();
        if (look)
        {
            Look();
        }
        else
        {
            Lonely();
        }
    }

    void LightQ()
    {
        // Light?
        Console.WriteLine("By the time you make it, the day has long been over");
        Console.WriteLine("The night sky can hardly be seen with all the fog");
        Console.WriteLine("You see what was making the bright light.");
        Console.WriteLine("It was a dying street light that is slowly flickering out.");
        Console.WriteLine("...");
        Console.WriteLine("You look around for any sign of life.");
        Console.WriteLine("");
        Console.WriteLine("However, no one is here.");
        Console.WriteLine("You call out hoping that maybe somebody out there hears you.");
        Console.WriteLine("");
        Console.WriteLine("No one hears your call.");
        Console.WriteLine("When you look back at the light, it flickers one last time, and never lights up again.");
        Console.WriteLine("");
        Console.WriteLine("============ Ending 1: False Hope ============");

        // --------------------------------- //
    }

    void Look()
    {
        // Look
        Console.WriteLine("You decide to just look further.");
        Console.WriteLine("Not even a hint of life...");
        Console.WriteLine("");
        Console.WriteLine("Look further?");
        Console.WriteLine("Y/N");
        // read user input
        // if Y, then break it down (Look)
        // if N, then don't (Lonely)
        bool look = YesOrNo();
        if (look)
        {
            Light3();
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
        Console.WriteLine("No humans, no animals, just... nothing.");
        Console.WriteLine("When you go back to the train station, you notice that it has collapsed in on itself.");
        Console.WriteLine("");
        Console.WriteLine("You realize you are trapped here...");
        Console.WriteLine("With nothing to do and nobody to talk to.");
        Console.WriteLine("");
        Console.WriteLine("You are stuck with this feeling of perpetual loneliness. Forever.");
        Console.WriteLine("");
        Console.WriteLine("============ Ending 2: Lonely ============");
    }

    void Death()
    {
        // Death
        Console.WriteLine("You decide to give up.");
        Console.WriteLine("Theres nothing left and thats the reality of this place.");
        Console.WriteLine("You sit down and accept your fate.");
        Console.WriteLine("In the distance, you think you see someone walking towards you.");
        Console.WriteLine("maybe it's an illusion.");
        Console.WriteLine("");
        Console.WriteLine("but you will never get to know...");
        Console.WriteLine("");
        Console.WriteLine("============ Ending 3: Death ============");
        // ================================= //
        // ================================= //
    }
}

void EmptyRoom()
{
    // Empty Room
    // 2 Endings

    // ================================= //
    // ================================= //
    // Start
    Console.WriteLine("When you get off the train, you are met with an empty waiting room.");
    Console.WriteLine("Theres a few chairs in the center of the room and a singular bright light.");
    Console.WriteLine("As you look around, you notice a door.");
    Console.WriteLine("You attempt to open it, but it's locked. who coulda guessed that?");
    Console.WriteLine("You also notice some snacks on a table...");
    Console.WriteLine("");
    Console.WriteLine("You're only options are to wait for something... or get a snack.");
    Console.WriteLine("What do you want to do first?");
    Console.WriteLine("Wait (y), or get food (n)");
    // read user input
    // if W, then continue to wait
    // if F, then go get some Food
    bool wait = YesOrNo();
    if (wait)
    {
        Waiting();
    }
    else
    {
        Food();
    }
    // --------------------------------- //



    void Waiting()
    {    
        // Waiting
        Console.WriteLine("You settle into a random chair and... wait.");
        Console.WriteLine("You stare at seemingly nothing as you wait.");
        Console.WriteLine("It's quiet. So quiet, you can even hear the ticking of a clock that you didn't notice before.");
        Console.WriteLine("Was it always there?");
        Console.WriteLine("Maybe there might be something more to look at in here.");
        Console.WriteLine("");
        Console.WriteLine("Continue waiting (y) or look around the room? (n)");
        // read user input
        // if Y, then continue to wait (Waiting 2)
        // if N, then start looking around (Food)
        bool wait = YesOrNo();
        if (wait)
        {
            Waiting2();
        }
        else
        {
            Food();
        }
    }

    void BackWaiting()
    {
        // Back to Waiting 
        Console.WriteLine("You stare at seemingly nothing as you wait.");
        Console.WriteLine("You look back at the clock on the wall, but when you read it you cant seem to tell the time.");
        Console.WriteLine("");
        Console.WriteLine("Continue waiting?");
        Console.WriteLine("Y/N");
        // read user input
        // if Y, then continue to wait (Back to Waiting 2)
        // if N, then start looking around (Escape)
        bool wait = YesOrNo();
        if (wait)
        {
            BackWaiting2();
        }
        else
        {
            Escape();
        }
    }

    void Food()
    {
        // Food
        Console.WriteLine("On a nearby table there are a few snacks.");
        Console.WriteLine("Apples, cookies and milk lay on the table for your enjoyment.");
        Console.WriteLine("You wonder if they were left out for specifically you or not.");
        Console.WriteLine("Someone must have expected somebody to find this place.");
        Console.WriteLine("");
        Console.WriteLine("Continue waiting (y) or look around the room? (n)");
        // read user input
        // if Y, then continue to wait (Waiting 2)
        // if N, then start looking around (Door)
        bool wait = YesOrNo();
        if (wait)
        {
            Waiting2();
        }
        else
        {
            Door();
        }
        // --------------------------------- //
    }

    void Waiting2()
    {
        // Waiting 2
        Console.WriteLine("You stare at seemingly nothing as you wait.");
        Console.WriteLine("Even as the train comes back to your station, you aren't sure if you should get back on just yet...");
        Console.WriteLine("You feel as if you need to stay. It's an odd feeling.");
        Console.WriteLine("");
        Console.WriteLine("Continue waiting (y), or go back on the train? (n)");
        // read user input
        // if W, then continue to wait (Waiting 3)
        // if T, then go back on to the train (go to next place)
        bool wait = YesOrNo();
        if (wait)
        {
            Waiting3();
        }
        else
        {
            Console.WriteLine("You're back on the train.");
        }
    }

    void BackWaiting2()
    {
        // Back to Waiting 2
        Console.WriteLine("You stare at seemingly nothing as you wait.");
        Console.WriteLine("Even as the train comes back to your station, you aren't sure if you should get back on just yet...");
        Console.WriteLine("You feel as if you need to stay. It's an odd feeling.");
        Console.WriteLine("");
        Console.WriteLine("Continue waiting?");
        Console.WriteLine("Y/N");
        // read user input
        // if Y, then continue to wait (Back to Waiting 3)
        // if N, then start looking around (Escape)
        bool wait = YesOrNo();
        if (wait)
        {
            Waiting3();
        }
        else
        {
            Escape();
        }
    }

    void Door()
    {
        // Door
        Console.WriteLine("You start looking around.");
        Console.WriteLine("You look back at the door from earlier");
        Console.WriteLine("Maybe you could find a key...");
        Console.WriteLine("Hmm, You could probably break it down too.");
        Console.WriteLine("");
        Console.WriteLine("Look for the key (y) or break in? (n)");
        // read user input
        // if L, then look for the key (Key)
        // if B, then try and break in (Break)
        bool key = YesOrNo();
        if (key)
        {
            Key();
        }
        else
        {
            Break();
        }
        // --------------------------------- //
    }

    void Key()
    {
        // Key
        Console.WriteLine("You look up at the clock, then at the table.");
        Console.WriteLine("How odd, it feels like the objects in the room are getting blurry...");
        Console.WriteLine("You wonder to yourself where to look...");
        Console.WriteLine("");
        Console.WriteLine("Clock (y) or Rug? (n)");;
        // read user input
        // if C, then check the clock (Clock)
        // if T, then check the rug (Rug)
        bool clock = YesOrNo();
        if (clock)
        {
            Clock();
        }
        else
        {
            Rug();
        }
    }

    void Break()
    {
        // Break
        Console.WriteLine("You decide to break it down. You grab one of the chairs");
        Console.WriteLine("You run at the door with the chair in your hands...");
        Console.WriteLine("");
        Console.WriteLine("*WHAM*");
        Console.WriteLine("");
        Console.WriteLine("The door falls to the ground, you drop the chair and step into the new room.");
        Console.WriteLine("You find a... human? No... its attempting to be human...? It's staring at you.");
        Console.WriteLine("It has no expression. When you try to talk to it... it tilts it head ever so slighty.");
        Console.WriteLine("");
        Console.WriteLine("You feel unsettled... you turn back to walk out... only to run into a wall.");
        Console.WriteLine("What...? did the door just vanish!?");
        Console.WriteLine("");
        Console.WriteLine("You look back at the 'human'. It's gone.");
        Console.WriteLine("...and now instead of being stuck in a waiting room, you are stuck in an empty and dark room with no way out.");
        Console.WriteLine("You cant even get back on the train anymore. You made the wrong choice. Have fun.");
        Console.WriteLine("");
        Console.WriteLine("============ Ending 5: Stuck ============");

        // --------------------------------- //
    }

    void Clock()
    {
        // Clock
        Console.WriteLine("You use a chair to reach the clock.");
        Console.WriteLine("You look behind the clock and find the key!");
        Console.WriteLine("");
        Console.WriteLine("You wonder if you're getting too curious...");
        Console.WriteLine("For all you know, something horrific could be behind that door.");
        Console.WriteLine("");
        Console.WriteLine("Use on the door (y) or wait for the train? (n)");
        // read user input
        // if D, then use the key on the door (Door 2)
        // if T, then wait for the next train (go to next place)
        bool door = YesOrNo();
        if (door)
        {
            Door(); // I don't know what door 2 is
        }
        else
        {
            Console.WriteLine("You're back on the train.");
        }
    }

    void Rug()
    {
        // Rug
        Console.WriteLine("You look under the table and sadly don't find the key.");
        Console.WriteLine("");
        Console.WriteLine("Maybe this search is pointless...");
        Console.WriteLine("");
        Console.WriteLine("Check the clock (y) or continue waiting? (n)");
        // read user input
        // if C, then check the clock (Clock)
        // if W, then continue waiting (Back to Waiting)
        bool clock = YesOrNo();
        if (clock)
        {
            Clock();
        }
        else
        {
            BackWaiting();
        }
        // --------------------------------- //
    }

    void Waiting3()
    {
        // Waiting 3
        Console.WriteLine("You stare at seemingly nothing as you wait.");
        Console.WriteLine("You try to find a clock on the wall, but when you find it again, the clock is completely blank.");
        Console.WriteLine("How much time has passed? You genuinely have no clue.");
        Console.WriteLine("");
        Console.WriteLine("Continue waiting (y) or look around the room? (n)");
        // read user input
        // if Y, then continue to wait (Waiting 4)
        // if N, then start looking around (Food)
        bool wait = YesOrNo();
        if (wait)
        {
            Waiting4();
        }
        else
        {
            Food();
        }
    }

    void BackWaiting3()
    {
        // Back to Waiting 3
        Console.WriteLine("You stare at seemingly nothing as you wait.");
        Console.WriteLine("You try to find a clock on the wall, but when you find it again, the clock is completely blank.");
        Console.WriteLine("How much time has passed? You genuinely have no clue.");
        Console.WriteLine("");
        Console.WriteLine("Continue waiting?");
        Console.WriteLine("Y/N");
        // read user input
        // if Y, then continue to wait (Waiting 4)
        // if N, then start looking around (Escape)
        bool wait = YesOrNo();
        if (wait)
        {
            Waiting4();
        }
        else
        {
            Escape();
        }
        // --------------------------------- //
    }

    void Waiting4()
    {
        // Waiting 4
        Console.WriteLine("You stare at seemingly nothing as you wait.");
        Console.WriteLine("...");
        Console.WriteLine("...It's so quiet you can hear the ringing in your ears.");
        Console.WriteLine("");
        Console.WriteLine("Even as the train returns again, You still feel as if you have to stay... Is there anything truly waiting for you?");
        Console.WriteLine("You might be waiting for nothing at all.");
        Console.WriteLine("");
        Console.WriteLine("Continue waiting (y) or go back on the train? (n)");
        // read user input
        // if W, then continue to wait (Waiting 5)
        // if T, then go back on to the train (go to next place)
        bool wait = YesOrNo();
        if (wait)
        {
            Waiting5();
        }
        else
        {
            
        }
        // --------------------------------- //
    }

    void Waiting5()
    {
        // Waiting 5
        Console.WriteLine("You stare at seemingly nothing as you wait.");
        Console.WriteLine("...");
        Console.WriteLine("You look at the table that once held snacks, but you notice it's starting to fuse with the floor...");
        Console.WriteLine("");
        Console.WriteLine("Continue waiting?");
        Console.WriteLine("Y/N");
        // read user input
        // if Y, then continue to wait (Waiting 6)
        // if N, then try to escape (Escape)
        bool wait = YesOrNo();
        if (wait)
        {
            Waiting6();
        }
        else
        {
            Escape();
        }
        // --------------------------------- //
    }

    void Escape()
    {
        // Escape?
        Console.WriteLine("You finally get up and try to find a way out.");
        Console.WriteLine("...But theres nothing.");
        Console.WriteLine("The door is gone.");
        Console.WriteLine("Even the train station has now suddenly dissapeared without a trace.");
        Console.WriteLine("");
        Console.WriteLine("You have no choice now. This is it. Continue waiting?");
        Console.WriteLine("(Y)");
        // read user input
        // if Y, then continue to wait (Waiting 6)
        Console.ReadLine();
        Waiting6();
    }

    void Waiting6()
    {
        // Waiting 6
        Console.WriteLine("You stare at nothing as you wait.");
        Console.WriteLine("...");
        Console.WriteLine("As you continue to wait, everything around you starts to shift in odd ways...");
        Console.WriteLine("Maybe you've been in here for a little too long...");
        Console.WriteLine("");
        Console.WriteLine("Continue waiting.");
        Console.WriteLine("(Y)");
        // read user input
        // if Y, then continue to wait (Waiting 7)
        Console.ReadLine(); 
        Waiting7();
        // --------------------------------- //
    }

    void Waiting7()
    {
        // Waiting 7
        Console.WriteLine("You stare at nothing as you wait.");
        Console.WriteLine("Everything is gone now.");
        Console.WriteLine("The clock on the wall...");
        Console.WriteLine("");
        Console.WriteLine("The table...");
        Console.WriteLine("");
        Console.WriteLine("The chair that you feel yourself sitting on is no longer there...");
        Console.WriteLine("");
        Console.WriteLine("...");
        Console.WriteLine("");
        Console.WriteLine("You are gone.");
        Console.WriteLine("");
        Console.WriteLine("============ Ending 4: Empty Room ============");
        // ================================= //
        // ================================= //
    }
}


// // Your House!
// // 2 Endings

// // ================================= //
// // ================================= //
// // Start
// Console.WriteLine("As you jump off the train, you see your house in the distance...");
// Console.WriteLine("...There isn't a train station near your house...");
// Console.WriteLine("You got on this train to run away from your home... But maybe this is a sign...");
// Console.WriteLine("A second chance of sorts.");
// Console.WriteLine("You reluctantly walk into your house only to find a group of strangers in the living room...");
// Console.WriteLine("");
// Console.WriteLine("Ignore them? They could just be visitors. how awkward...");
// Console.WriteLine("Y/N");
// // read user input
// // if Y, then try to go upstairs (Upstairs)
// // if N, then go into the living room (Living Room)

// // --------------------------------- //

// // Upstairs
// Console.WriteLine("You go upstairs to get away from the odd situation.");
// Console.WriteLine("You glance at the walls only to see your family portraits... wait- thats not your family...?");
// Console.WriteLine("You're in the picture, but those strangers you saw have replaced your family?");
// Console.WriteLine("...");
// Console.WriteLine("maybe you never actually woke up... maybe you're still sleeping on that train!");
// Console.WriteLine("Or maybe its just been a long day! You must be so tired that you're hallucinating. Right?");
// Console.WriteLine("You quickly run to your room and try going to sleep... maybe that'll fix everything.");
// Console.WriteLine("Tossing and turning in your bed, you try to calm your mind and go to sleep.");
// Console.WriteLine("");
// Console.WriteLine("Go to bed?");
// Console.WriteLine("Y/N");
// // read user input
// // if Y, then go to bed (Bed)
// // if N, then don't go to bed (Awake)

// // Living Room
// Console.WriteLine("The strangers call out your name like you've known each other for years. They invite you onto the couch.");
// Console.WriteLine("You feel sick... What happened to your family? Who on earth are these people!?");
// Console.WriteLine("");
// Console.WriteLine("'Ain't this show just the best!' the man in a sweater says.");
// Console.WriteLine("You respond with a restrained nod.");
// Console.WriteLine("You continue to watch the show with them... you look around yourself just to see the strangers smiling and staring at you.");
// Console.WriteLine("You quickly look back at the TV and try to stay calm. As if that would actually work. Nobody stays calm in a situation like this.");
// Console.WriteLine("");
// Console.WriteLine("...");
// Console.WriteLine("");
// Console.WriteLine("...Where is your real family?");
// Console.WriteLine("");
// Console.WriteLine("...");
// Console.WriteLine("");
// Console.WriteLine("You glance at photos of your family on the wall, the people in the pictures who were once your family...");
// Console.WriteLine("...They are gone. Replaced with these strangers sitting next to you.");
// Console.WriteLine("");
// Console.WriteLine("============ Ending 6: New Family ============");

// // --------------------------------- //

// // Bed
// Console.WriteLine("You decide the best thing to do for now is to go to bed.");
// Console.WriteLine("Somehow, you slowly drift off to sleep...");
// Console.WriteLine("");
// Console.WriteLine("You wake up in a cold sweat.");
// Console.WriteLine("You have intense unease and discomfort about this place...");
// Console.WriteLine("");
// Console.WriteLine("Get out or stay?");
// Console.WriteLine("G/S");
// // read user input
// // if G, then get outta there (got to the next place)
// // if S, then don't go to bed (Awake)

// // Awake
// Console.WriteLine("You try to fall asleep, but you can't.");
// Console.WriteLine("You have no idea who these people in your house are or where your real family went... Thinking about it further scares you.");
// Console.WriteLine("...");
// Console.WriteLine("You look towards the door of your room... maybe you could make a run for it.");
// Console.WriteLine("You open the door... then... you get startled when you see a little girl standing in front of you.");
// // shes just standing there.... MENACINGLY!!
// Console.WriteLine("'You cant leave. This is your home!' she says. What? How did she know? It's almost like these strangers knew you were planning to leave!");
// Console.WriteLine("Are these people... watching you?");
// Console.WriteLine("");
// Console.WriteLine("You look out the window of your room... The train station is gone!");
// Console.WriteLine("...");
// Console.WriteLine("You look around your room. It's the exact same as it always was, but it couldn't feel more unfamiliar to you.");
// Console.WriteLine("...You have no choice but to accept it. This is your home now.");
// Console.WriteLine("");
// Console.WriteLine("============ Ending 7: Alternate Reality ============");
// // ================================= //
// // ================================= //

// // Mr. Fish's Abode
// // 1 Ending

// // ================================= //
// // ================================= //
// // Start
// Console.WriteLine("As you fall off the train, you find yourself in the ocean with some special gear.");
// Console.WriteLine("You look around for any sign of life.");
// Console.WriteLine("In the distance, you see a small house.");
// Console.WriteLine("");
// Console.WriteLine("Check out the house?");
// Console.WriteLine("Y/N");
// // read user input
// // if Y, then go check the house (House)
// // if N, come on dude (really)

// // --------------------------------- //

// // House
// Console.WriteLine("You decide to swim over to the house.");
// Console.WriteLine("Inside, you find a fish sitting at a table.");
// Console.WriteLine("You decide to approch the fish.");
// Console.WriteLine("As you swim towards the table the fish greets you with a 'How do you do?'");
// Console.WriteLine("");
// Console.WriteLine("Good or Bad?");
// Console.WriteLine("G/B");
// // read user input
// // if G, then you are feeling good! (Good)
// // if B, then you are feeling bad :( (Bad)

// // really
// Console.WriteLine("come on");
// Console.WriteLine("you gotta go to the house, I ain't giving you another choice.");
// Console.WriteLine("");
// Console.WriteLine("Go to the house? Pleaseeee...? It's soooo worth it!");
// Console.WriteLine("(Y)");
// // read user input
// // if Y, then go check the house (House)

// // --------------------------------- //

// // Good
// Console.WriteLine("'That's just great to hear!' the fish says, 'Let's celebrate over a nice cup tea!'");
// Console.WriteLine("You decide to sit down and take a break.");
// Console.WriteLine("");
// Console.WriteLine("After a while, the sun goes down and the last train starts to approach.");
// Console.WriteLine("");
// Console.WriteLine("Go to the train or stay the night?");
// Console.WriteLine("T,S");
// // read user input
// // if T, then go back to the train (Leave)
// // if S, then go stay the night (Staying Over)

// // Bad
// Console.WriteLine("'I'm so sorry to hear that.' the fish says, 'Would a cup tea cheer you up?'");
// Console.WriteLine("You decide to sit down and take a break.");
// Console.WriteLine("");
// Console.WriteLine("After a while, the sun goes down and the last train starts to approach.");
// Console.WriteLine("");
// Console.WriteLine("Go to the train or stay the night?");
// Console.WriteLine("T,S");
// read user input
// if T, then go back to the train (Leave)
// if S, then go stay the night (Staying Over)

// --------------------------------- //

// // Leave
// Console.WriteLine("You decide to swim back to the train.");
// Console.WriteLine("As a thank you gift for stopping by, the fish gave you a starfish shaped hair clip!");
// Console.WriteLine("You wear it proudly.");
// Console.WriteLine("");
// Console.WriteLine("Time to go?");
// Console.WriteLine("(Y)");
// // read user input
// // if Y, then it's time to get on the train! (go to next place)

// // Stay
// Console.WriteLine("As the last train passes by, you decide to stay the night here. Its oddly comforting in this place.");
// Console.WriteLine("You and the fish stay up late talking about your journey here and what brought him here.");
// Console.WriteLine("");
// Console.WriteLine("This place is... quiet and peaceful.");
// Console.WriteLine("As he rambles on and on, you start to feel yourself drift off to sleep... ");
// Console.WriteLine("He never stops talking, even when you're sleeping through all of his stories.");
// Console.WriteLine("");
// Console.WriteLine("============ Ending 8: Mr. Fish ============");
// ================================= //

int[] scenes = [4];
int nextScene = scenes.Length;
int currentScene = 0; 
int scenesSkipped = 0;
bool gameActive = true;
SetupScenes();
Intro();

void Intro()
{
    Console.Clear();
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
        Console.WriteLine("You'd rather keep dreaming... I see. You can't stay here forever, you gotta wake up at some point.");
        gameActive = false; // this will end the game
    }
}

void SetupScenes()
{
    scenes = [1,2,3,4]; // add a number here if you add a new scene
    Random.Shared.Shuffle(scenes); // this randomizes the order of scenes

    nextScene = scenes.Length; // this sets the next scene to the size of the scenes array
    currentScene = 0; 
    scenesSkipped = 0; // this tracking how many times the player does not exit the train, for the stayed ending
}

while (gameActive) // main loop
{
    if (scenesSkipped < scenes.Length && nextScene >= 1) // if the player has not skipped all available scenes, and the current scene is not less than 1 (for the next step)
    {
        nextScene -= 1;
        currentScene = scenes[nextScene]; // sets the current scene to the next scene in the order. If it was 0 in the last step it would be -1 now and would try to reach a scene that doesn't exist
    }
    else if (scenesSkipped == scenes.Length) // if the player has skipped all scenes run the stayed ending
    {
        gameActive = false;
        StayedEnding();
        Intro();
        continue;
    }
    else // if the game is out of scenes to visit
    {
        
        gameActive = false;
        continue;
        // other ending
    }
    if (currentScene == 1)
    {
        Console.WriteLine("Outside the train you see an abandoned city.");
    }
    else if (currentScene == 2)
    {
        Console.WriteLine("Outside the train you see an empty room.");
    }
    Console.WriteLine("Are you ready to leave the train? This could be your new start. Leave the train (Y), or stay on (N)?");
    bool leaveTrain = YesOrNo();
    if (leaveTrain == true)
    { // to make the scene visitable add an else if statement here and ask if the scene is the new scene that was added to the scenes array (for example 4)
        Console.Clear();
        if (currentScene == 1)
        { // Add a function here that runs the scene
            AbandonedCity(); 
        }
        else if (currentScene == 2)
        {
            EmptyRoom();
        }
        else if (currentScene == 3)
        {
            Console.WriteLine("scene 3");
            // visit scene 3
        }

    }
    else if (leaveTrain == false) // if the player stays on the train
    {
        Console.WriteLine("You choose to stay on the train.");
        Console.WriteLine("Eventually, the train begins moving again. Are you making the right choice?");
        Console.WriteLine("... The train continues to its next stop ...");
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
Console.Clear();
Console.WriteLine("After everything you decide...");
Console.WriteLine("You'll never leave the train. You'll always stay. You watch other passengers leave, but you always remain.");
Console.WriteLine("You're scared of what will happen if you leave. It seems safe here.");
Console.WriteLine("...");
Console.WriteLine("Eventually, the conductor asks you to leave the train. You refuse.");
Console.WriteLine("The conductor kicks you off the train anyways, it is his train after all.");
Console.WriteLine("... You get pushed out of the train ...");
Console.WriteLine("Then... you're met with complete darkness. Theres nothing here. The train station behind you has vanished.");
Console.WriteLine("You accept your fate. What else can you do?");
Console.WriteLine("============ Ending 9: The Void ============");
Console.WriteLine("It seems you got trapped in the void. How'd you go and do that? Hmm... Would you like a second chance?");
Console.WriteLine("");
Console.WriteLine("Y/N");
bool secondChance = YesOrNo();
// user input here
// if user says yes this message is shown:
if (secondChance)
    {
        Console.WriteLine("Setting it all back to where it started ..."); // if possible, simulate loading times for this message?
        SetupScenes();
        gameActive = true; // restart
    }
else // if user says no:
    {
        Console.WriteLine("Guess you'll stay here then. You must enjoy absoloute misery! Have fun!"); // close
    }
}

