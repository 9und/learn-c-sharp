// for loop
for (int i = 0; i < 5; i++)
{
    Console.WriteLine(i);
}

// while loop
int health = 3;

while (health >= 0)
{
    Console.WriteLine($"Player is alive. Health: {health}");
    if (health == 0)
    {
        Console.WriteLine("You're Dead !!!");
    }
    health--;
}

// do-while loop
int attempts = 0;

do
{
    attempts++;
    Console.WriteLine($"Attempt number {attempts}");
} while (attempts < 3);

// break
for (int count = 0; count < 10; count++)
{
    if (count == 5)
    {
        break;
    }
    Console.WriteLine(count);
}
Console.WriteLine("Loop ended.");

// continue
for (int count = 0; count < 6; count++)
{
    if (count == 3)
    {
        continue;
    }
    Console.WriteLine(count);
}

// while loops with break
while (true)
{
    Console.Write("Type 'exit' to stop the loop: ");
    string userInput = Console.ReadLine();

    if (userInput.ToLower() == "exit")
    {
        break;
    }
    Console.WriteLine($"You entered: {userInput}");
}
Console.WriteLine("Goodbye!");

// continue in while loops
int currentSlot = 0;

while (currentSlot < 5)
{
    currentSlot++;

    if (currentSlot == 3)
    {
        Console.WriteLine($"Skipping item slot {currentSlot}.");
        continue;
    }

    Console.WriteLine($"Successfully processed item in slot {currentSlot}");
}

Console.WriteLine("Inventory scan complete");