using System;

namespace Redis 
{
    public class Program
    {
	public static void Main()
	{
	    // initialize classes 
	    FileHandler fileHandler = new FileHandler();
	    CommandHandler commandHandler = new CommandHandler();

	    // create variables
	    Dictionary<string, object> redis = new(){};
	    bool running = true;
	    string input;
	    string result;
	    redis = fileHandler.LoadFromFile();
	    
	    // Program starts 
	    Console.WriteLine("Basic Redis Program: (Type Exit to end program.)\n\n");
	    Console.WriteLine("Commands: SET/GET/DEL: + Key + Value");
	    
	    while(running)
	    {
		input = Console.ReadLine()?.Trim() ?? "";

		if ((input == "Exit") || (input == "exit"))
		{
		    fileHandler.WriteToFile(redis);
		    running = false;
		}
		else 
		{
		    result = commandHandler.ParseText(input, redis);
		    Console.WriteLine(result);
		}
	    }
	}
    }
}
