using System;
using System.IO;

class Contact // It has three public fields
{
    public string Name;
    public string Email;
    public string Phone;
}

class Program
{
    static Contact[] contacts = new Contact[100]; // 100 Contact objects to store the contact list.
    static int contactCount = 0;
    const string fileName = "contacts.txt"; // Filename for storing contacts

    static void Main()
    {
        LoadContactsFromFile(); // Load contacts when app starts 
        Console.WriteLine("Saving/Loading contacts file at: " + Path.GetFullPath(fileName));

        Run();
        SaveContactsToFile(); // Save contacts when app exits
    }

    static void Run() // Keeps showing the menu and taking user input in a loop, until the user enters "5"
    {
        string input;
        do
        {
            ShowMenu();
            input = Console.ReadLine();
            HandleInput(input);
        } while (input != "5");
    }

    static void ShowMenu()
    {
        Console.WriteLine("\n1. Add\n2. View\n3. Update\n4. Delete\n5. Exit");
        Console.Write("Choose A Number: ");
    }

    static void HandleInput(string input)
    {
        switch (input) // Calling methods based on user input.
        {
            case "1": AddContact(); break;
            case "2": ShowContacts(); break;
            case "3": UpdateContact(); break;
            case "4": DeleteContact(); break;
            case "5": Console.WriteLine("Goodbye!"); break;
            default: Console.WriteLine("Invalid option."); break;
        }
    }

    static void AddContact()
    {
        Console.Write("Name: ");
        string name = Console.ReadLine();
        Console.Write("Email (example: user@example.com): ");
        string email = Console.ReadLine();
        Console.Write("Phone (digits only, 7-15 numbers): ");
        string phone = Console.ReadLine();

        if (!IsValidEmail(email))
        {
            Console.WriteLine("Invalid email format. Expected: user@example.com");
            return;
        }
        if (!IsValidPhone(phone))
        {
            Console.WriteLine("Invalid phone number. Use digits only, 7 to 15 characters long.");
            return;
        }

        contacts[contactCount++] = new Contact { Name = name, Email = email, Phone = phone };
        Console.WriteLine("Contact added.");
    }

    static void ShowContacts()
    {
        if (contactCount == 0)
        {
            Console.WriteLine("No contacts.");
            return;
        }
        for (int i = 0; i < contactCount; i++)
        {
            var c = contacts[i]; // now, c is just a shortcut for writing contacts[i].
            Console.WriteLine($"{i + 1}. {c.Name} - {c.Email} - {c.Phone}");
        }
    }

    static void UpdateContact()
    {
        ShowContacts();
        int i = GetIndex("Number to update");
        if (i == -1) return; 
        // If the user typed something wrong, just exit this function safely without doing anything
        // What does return; mean here? It means stop executing the current method and go back to the main menu.

        var c = contacts[i];
        Console.Write($"Name ({c.Name}): ");
        string name = Console.ReadLine();
        Console.Write($"Email ({c.Email}) [example: user@example.com]: ");
        string email = Console.ReadLine();
        Console.Write($"Phone ({c.Phone}) [digits only, 7-15 numbers]: ");
        string phone = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(email) && !IsValidEmail(email))
        {
            Console.WriteLine("Invalid email format.");
            return;
        }
        if (!string.IsNullOrWhiteSpace(phone) && !IsValidPhone(phone))
        {
            Console.WriteLine("Invalid phone number.");
            return;
        }

        c.Name = string.IsNullOrWhiteSpace(name) ? c.Name : name;
        c.Email = string.IsNullOrWhiteSpace(email) ? c.Email : email;
        c.Phone = string.IsNullOrWhiteSpace(phone) ? c.Phone : phone;
        Console.WriteLine("Updated.");
    }

    static void DeleteContact()
    {
        ShowContacts();
        int i = GetIndex("Number to delete");
        if (i == -1) return;

        for (int j = i; j < contactCount - 1; j++)
        {
            contacts[j] = contacts[j + 1];
        }
        contactCount--;
        Console.WriteLine("Deleted.");
    }

    static bool IsValidEmail(string email)
    {
        return email.Contains("@") && email.Contains(".") && email.IndexOf("@") < email.LastIndexOf(".");
    }

    static bool IsValidPhone(string phone)
    {
        foreach (char c in phone)
        {
            if (!char.IsDigit(c)) 
                return false; 
            // (char) are individual symbols, like:'3'
            // .IsDigit(c) “Is this character a digit between 0 and 9?”
        }
        return phone.Length >= 7 && phone.Length <= 15;
    }

    static int GetIndex(string message) // This method Prevents code repetition
    {
        Console.Write(message + ": ");
        if (int.TryParse(Console.ReadLine(), out int i) && i >= 1 && i <= contactCount)
            return i - 1;

        Console.WriteLine("Invalid.");
        return -1; 
        // It has to return something — because its return type is int.
        // But if the input is invalid, there is no correct index to return.
        // So instead, we return a special value to indicate:
        // In programming, -1 is often used for this.
    }

    // --- File loading method ---
    static void LoadContactsFromFile()
    {
        if (!File.Exists(fileName)) return;

        string[] lines = File.ReadAllLines(fileName);
        foreach (var line in lines)
        {
            var parts = line.Split(',');
            if (parts.Length == 3)
            {
                contacts[contactCount++] = new Contact
                {
                    Name = parts[0],
                    Email = parts[1],
                    Phone = parts[2]
                };
            }
        }
    }

    // --- File saving method ---
    static void SaveContactsToFile()
    {
        string[] lines = new string[contactCount];
        for (int i = 0; i < contactCount; i++)
        {
            var c = contacts[i];
            lines[i] = $"{c.Name},{c.Email},{c.Phone}";
        }
        File.WriteAllLines(fileName, lines);
    }
}
