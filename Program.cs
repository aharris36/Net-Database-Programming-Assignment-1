string? choice;
string file = "superMarioCharacters.txt";
do
{
    // ask user a question
    Console.WriteLine("1) Read data from file.");
    Console.WriteLine("2) Append new character to file.");
    Console.WriteLine("3) Create new file from data.");
    Console.WriteLine("Enter any other key to exit.");
    // input response
    choice = Console.ReadLine();

    if (choice == "1")
    {
        // read data from file
        if (File.Exists(file))
        {
            // read data from file
            StreamReader sr = new(file);
            int? numChars = 0;
            while (!sr.EndOfStream)
            {
                string? line = sr.ReadLine();
                // convert string to array
                string[] arr = String.IsNullOrEmpty(line) ? [] : line.Split(',');
                // display array data
                Console.WriteLine("Id: {0}", arr[0]);
                Console.WriteLine("Name: {0}", arr[1]);
                Console.WriteLine("Relation to Mario: {0}", arr[2]);
                Console.WriteLine("");
                numChars++;
            }
            Console.WriteLine("{0} characters saved to this file.", numChars);
            sr.Close();
        }
        else
        {
            Console.WriteLine("File does not exist");
        }
    }

    else if (choice == "2")
    {
        // grab file
        StreamWriter sw = new(file, append:true);
        // prompt for id name
        Console.WriteLine("Enter the character's ID.");
        // save id name
        string? id = Console.ReadLine();
        // prompt for char name
        Console.WriteLine("Enter the character's name.");
        // save char name
        string? name = Console.ReadLine();
        // prompt for char relation
        Console.WriteLine("Enter the character's relation to mario.");
        // save char relation
        string? relation = Console.ReadLine();
        sw.WriteLine("{0},{1},{2}", id, name, relation);
        sw.Close();
    }

    else if (choice == "3")
    {
        // create file from data
        StreamWriter sw = new(file);
        string? resp = "Y";
        int? numChars = 0;
        while (resp == "Y")
        {
            // generate character ID
            numChars++;
            int? id = numChars;
            // prompt for char name
            Console.WriteLine("Enter the character's name.");
            // save char name
            string? name = Console.ReadLine();
            // prompt for char relation
            Console.WriteLine("Enter the character's relation to mario.");
            // save char relation
            string? relation = Console.ReadLine()?.ToUpper();
            sw.WriteLine("{0},{1},{2}", id, name, relation);
            // ask a question
            Console.WriteLine("Continue entering characters (Y/N)?");
            // input the response
            resp = Console.ReadLine()?.ToUpper();
            }
        sw.Close();
    }

} while (choice == "1" || choice == "2" || choice == "3");
