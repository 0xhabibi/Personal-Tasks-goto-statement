int ticketNumber = 0;
start:
Console.WriteLine($"Welcome to the Personal Task Manager!, please select a category \n 1- Child(#1000)\n 2- Adult(#2000)\n 3- Aged(#3000) ");
int userNumber = int.Parse(Console.ReadLine());
switch (userNumber)
{
    case 1:
        ticketNumber += 1000;
        break;
    case 2:
        ticketNumber += 2000;
        break;
    case 3:
        ticketNumber += 3000;
        break;
    default:
        Console.WriteLine("your choice {0} is invalid, please selecr a valid number", userNumber);
        goto start;

}
Decide:
Console.WriteLine("Do you still want to make another purchase, Yes or No?");
string userDecision = Console.ReadLine().Trim().ToLower();
switch (userDecision)
{
    case "yes":
        goto start;
    case "no":
        break;
    default:
        Console.WriteLine("your selection {0} was invalid please select a valid input", userDecision);

        goto Decide;
}
Console.WriteLine("Thank you for shopping with us");
Console.WriteLine("Your bill is {0}", ticketNumber);