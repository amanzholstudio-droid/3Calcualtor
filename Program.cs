class Calculator
{

    public void Start()
    {
        Menu();

        while (true)
        {
            bool isNumber = int.TryParse(Console.ReadLine(), out int choose);

            if (!isNumber)
            {
                Console.WriteLine("Please enter number");
                continue;
            }

            if (choose == 0)
            {
                Console.WriteLine("Shutting down systems... Goodbye.");
                break; // Выход из калькулятора
            }

            if (choose < 1 || choose > 4)
            {
                Console.WriteLine("Wrong choice. Try again.");
                continue;
            }

            int first = GetNumberInput("First Number: ");
            int second = GetNumberInput("Second Number: ");

            switch (choose)
            {
                case 1:
                    Console.WriteLine($"Result: {first} + {second} = {Addition(first, second)}");
                    break;

                case 2:
                    Console.WriteLine($"Result: {first} - {second} = {Subtraction(first, second)}");
                    break;

                case 3:
                    Console.WriteLine($"Result: {first} * {second} = {Multiplication(first, second)}");
                    break;

                case 4:
                    // Проверка деления на ноль, чтобы избежать краша системы
                    if (second == 0)
                    {
                        Console.WriteLine("Error: Division by zero is impossible.");
                    }
                    else
                    {
                        // Приведение к double, чтобы деление было точным (например, 5 / 2 = 2.5)
                        double divResult = (double)first / second;
                        Console.WriteLine($"Result: {first} / {second} = {divResult}");
                    }
                    break;
            }
        }
    }
    public int Addition(int a, int b) => a + b;
    public int Subtraction(int a, int b) => a - b;
    public int Multiplication(int a, int b) => a * b;
    public int Divison(int a, int b) => a / b;

    private int GetNumberInput(string message)
    {
        while (true)
        {
            Console.Write(message);
            if (int.TryParse(Console.ReadLine(), out int result))
            {
                return result; // Возврат происходит только при успешном вводе числа
            }
            Console.WriteLine("Invalid input. Please enter a valid integer.");
        }
    }

    public void Menu()
    {
        Console.WriteLine("\n--- Calculator ---");
        Console.WriteLine("1 - [+] Addition");
        Console.WriteLine("2 - [-] Subtraction");
        Console.WriteLine("3 - [*] Multiplication");
        Console.WriteLine("4 - [/] Division");
        Console.WriteLine("0 - Exit");
        Console.Write("Choose an option: ");
    }
}

class Program
{
    static void Main()
    {
        Calculator calc = new Calculator();
        calc.Start();
    }
}