using System.IO;
using System.Text.Json;

namespace Redis 
{
    public class FileHandler
    {
	public Dictionary<string, object> LoadFromFile()
	{
	    string filePath = ("Store.json");
	    Dictionary<string, object> load = new();

	    if (File.Exists(filePath))
	    {
		string jsonString = File.ReadAllText(filePath);

		if (string.IsNullOrWhiteSpace(jsonString))
		{
		    return load;
		}
		else {

		// if deserialization fails use an empty dictionary
		load = JsonSerializer.Deserialize<Dictionary<string, object>>(jsonString)
		    ?? new Dictionary<string, object>();

		}

	    }

	    return load;
	}

	public void WriteToFile(Dictionary<string, object> store)
	{
	    string filePath = ("Store.json");
	    string jsonValue = JsonSerializer.Serialize(store);
	    
	    File.WriteAllText(filePath, jsonValue);
	}
    }
}
