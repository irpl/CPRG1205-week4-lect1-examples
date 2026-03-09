// ask the user to enter a password
// they get three attempts
// the password is secret123
// if they enter the right password, print access granted
// if they enter the wrong password 3 times print account locked

bool go = true;
int attempts = 0;

do {
    Console.WriteLine("Enter password NOW!!!: ");
    string password = Console.ReadLine();

    if (password == "secret123")
    {
        Console.WriteLine("Access Granted");
        go = false;
    }
    else 
    {
        attempts++;
        if (attempts == 3)
        {
            Console.WriteLine("Account Locked.");
            go = false;
        }
    }

}
while (go);