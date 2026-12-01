Train();
string Train()
{
    string input = Console.ReadLine();
    while (input != "y" || input != "n" || input != "e")
    {
        input = Console.ReadLine();
    }
    Console.WriteLine(input);
    return input;
}