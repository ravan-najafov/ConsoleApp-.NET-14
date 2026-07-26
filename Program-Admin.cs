int choice;
bool adminMenuRunnung = true;

while (adminMenuRunnung)
{
    Console.WriteLine("================ Admin App ================");
    Console.WriteLine("1. Login");
    Console.WriteLine("2. Exit");
    Console.WriteLine("================================");
    Console.Write("Choose an option: ");

    choice = Convert.ToInt32(Console.ReadLine());

    switch (choice)
    {
        case 1:
            Console.Write("Input your login: ");
            string login = Console.ReadLine();
            Console.Write("Input your password: ");
            string password = Console.ReadLine();

            if (Admin.loginCheck(login, password))
            {
                bool adminMenuRunning = true;
                Console.WriteLine($"Welcome Back, {login}!");
                Console.WriteLine();

                while (adminMenuRunning)
                {
                    Console.WriteLine("================ Admin Menu ================");
                    Console.WriteLine("1. Create New Question or Quiz");
                    Console.WriteLine("2. Delete Question");
                    Console.WriteLine("3. Exit");
                    Console.WriteLine("================================");
                    Console.Write("Choose an option: ");

                    int adminChoice = Convert.ToInt32(Console.ReadLine());

                    switch (adminChoice)
                    {
                        case 1:
                            adminSettings.createNewQuestionAndQuiz();
                            break;
                        case 2:
                            adminSettings.deleteQuestion();
                            break;
                        case 3:
                            adminMenuRunning = false;
                            break;
                        default:
                            Console.WriteLine("Invalid choice!");
                            break;
                    }
                }
            }
            else
            {
                Console.WriteLine("You entered wrong password or login!");
            }
            break;
        case 2:
            adminMenuRunnung = false;
            break;
        default:
            Console.WriteLine("Invalid option!");
            break;
    }
}