using System;

namespace Redis
{
    public class CommandHandler
    {
	public string ParseText(string input, Dictionary<string, object> store)
	{
	    string[] parts = input.Split(' ');

	    string command = parts[0].ToUpper();
	    string key;
	    string value;

	    switch(command)
	    {
		case "SET":	    
		    if (parts.Length == 3)
		    {
			key = parts[1];
			value = parts[2];

			store[key] = value;
			return "OK";
		    }
		    else 
		    {
			return "SET: requires COMMAND + KEY + Value (Example: SET Name Parker)";
		    }

		case "GET":

		    if (parts.Length == 2)
		    {
			key = parts[1];

			if(store.TryGetValue(key, out var valueFromStore))
			{
			   return valueFromStore?.ToString() ?? "(nil)";
			}
			else 
			{
			    return "(nil)";
			}
		    }
		    else 
		    {
			return "GET: requires COMMAND + KEY (Example: 'GET Name')";
		    }

		case "DEL":
		    if (parts.Length == 2)
		    {
			key = parts[1];

			bool removed = store.Remove(key);
			if(removed)
			{
			    return "1";
			}
			else 
			{
			    return "0";
			}
		    }
		    else 
		    {
			return "DEL: requires COMMAND + KEY (Example: 'DEL Name')";
		    }

		default:
		    return "Invalid Command";
	    }	
	}
    }
}
