using ProjectManagement.Menus;

class Program
{
    static async Task Main()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;

        var mainMenu = new MainMenu();

        await mainMenu.StartAsync();
    }
}
