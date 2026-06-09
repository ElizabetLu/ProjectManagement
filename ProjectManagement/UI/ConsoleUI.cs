namespace ProjectManagement.UI
{
    public static class ConsoleUI
    {
        public static readonly ConsoleColor Primary = ConsoleColor.Yellow;
        public static readonly ConsoleColor Accent = ConsoleColor.Yellow;
        public static readonly ConsoleColor Success = ConsoleColor.DarkYellow;
        public static readonly ConsoleColor Error = ConsoleColor.Red;
        public static readonly ConsoleColor Warning = ConsoleColor.DarkYellow;
        public static readonly ConsoleColor Muted = ConsoleColor.DarkYellow;
        public static readonly ConsoleColor Admin = ConsoleColor.Yellow;
        public static readonly ConsoleColor Info = ConsoleColor.Yellow;

        private const int ScreenWidth = 86;

        private static void SetColor() => Console.ForegroundColor = Primary;

        public static void Yellow(string text)
        {
            Console.ForegroundColor = Primary;
            Console.WriteLine(text);
            Console.ForegroundColor = Primary;
        }

        public static void YellowInline(string text)
        {
            Console.ForegroundColor = Primary;
            Console.Write(text);
            Console.ForegroundColor = Primary;
        }

        public static void Write(string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.Write(text);
            SetColor();
        }

        public static void WriteLine(string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            SetColor();
        }

        public static void WriteError(string message)
        {
            Console.WriteLine();
            WriteLine($"    {message}", Error);
        }

        public static void WriteSuccess(string message)
        {
            Console.WriteLine();
            WriteLine($"    {message}", Success);
        }

        public static void WriteWarning(string message)
        {
            Console.WriteLine();
            WriteLine($"  ⚠  {message}", Warning);
        }

        public static void WriteInfo(string message)
        {
            WriteLine($"  ℹ  {message}", Primary);
        }

        public static void DrawLine(char ch = '─', ConsoleColor color = ConsoleColor.Yellow, int width = ScreenWidth)
        {
            WriteLine(new string(ch, width), color);
        }

        private static string Center(string text, int width = ScreenWidth)
        {
            int pad = Math.Max(0, (width - text.Length) / 2);

            return new string(' ', pad) + text;
        }

        public static void DrawHeader(string title, bool isAdmin = false)
        {
            Console.Clear();

            Console.Write("\x1b[2J");
            Console.Write("\x1b[3J");
            Console.Write("\x1b[H");

            SetColor();

            Console.Title = title;

            DrawLine('═', Primary);
            WriteLine(Center(title.ToUpper()), Primary);
            DrawLine('═', Primary);
            Console.WriteLine();
        }

        public static void DrawSectionHeader(string title)
        {
            Console.WriteLine();
            WriteLine(Center(title), Primary);
            DrawLine('·', Primary);
        }

        public static void DrawLogo()
        {
            Console.Clear();

            Console.Write("\x1b[2J");
            Console.Write("\x1b[3J");
            Console.Write("\x1b[H");

            SetColor();

            Console.WriteLine();
            WriteLine("  ╔══════════════════════════════════════════════════╗", Primary);
            WriteLine("  ║                                                  ║", Primary);
            WriteLine("  ║          Project Management App                  ║", Primary);
            WriteLine("  ║                                                  ║", Primary);
            WriteLine("  ╚══════════════════════════════════════════════════╝", Primary);
            Console.WriteLine();
        }

        public static void DrawMenuItem(string number, string label,
            ConsoleColor numColor = ConsoleColor.Yellow,
            ConsoleColor lblColor = ConsoleColor.Yellow)
        {
            Write($"  [{number}]", numColor);
            Write("  ", Primary);
            WriteLine(label, lblColor);
        }

        public static void DrawMenuItemExit(string number = "0", string label = "Back")
        {
            Console.WriteLine();
            Write($"  [{number}]", Primary);
            Write("  ", Primary);
            WriteLine(label, Primary);
        }

        public static void DrawListTools(string title, string searchHelp)
        {
            Console.WriteLine();
            DrawLine('─', Primary);
            WriteLine(Center(title), Primary);
            WriteLine(Center($"Search: {searchHelp}"), Primary);
            WriteLine(Center("Leave empty to show all records."), Primary);
            DrawLine('─', Primary);
        }

        public static void DrawSortHeader(string title)
        {
            Console.WriteLine();
            DrawLine('·', Primary);
            WriteLine(Center(title), Primary);
            DrawLine('·', Primary);
        }

        public static void DrawListActionMenu(string searchText, string sortText)
        {
            Console.WriteLine();
            DrawLine('─', Primary);

            if (string.IsNullOrWhiteSpace(searchText))
            {
                WriteLine(Center("Search: all records"), Primary);
            }
            else
            {
                WriteLine(Center($"Search: {searchText}"), Primary);
            }

            WriteLine(Center($"Sort: {sortText}"), Primary);

            DrawLine('─', Primary);
            DrawMenuItem("1", "Search");
            DrawMenuItem("2", "Sort");
            DrawMenuItem("3", "Clear Search");
            DrawMenuItem("4", "Default Sort");
            DrawMenuItemExit();
        }

        public static void DrawPagedListActionMenu(string searchText, string sortText)
        {
            Console.WriteLine();
            DrawLine('─', Primary);

            if (string.IsNullOrWhiteSpace(searchText))
            {
                WriteLine(Center("Search: all records"), Primary);
            }
            else
            {
                WriteLine(Center($"Search: {searchText}"), Primary);
            }

            WriteLine(Center($"Sort: {sortText}"), Primary);

            DrawLine('─', Primary);
            DrawMenuItem("1", "Search");
            DrawMenuItem("2", "Sort");
            DrawMenuItem("3", "Clear Search");
            DrawMenuItem("4", "Default Sort");
            DrawMenuItem("N", "Next Page");
            DrawMenuItem("P", "Previous Page");
            DrawMenuItemExit();
        }

        public static void DrawResultSummary(int totalCount, int shownCount, string searchText)
        {
            Console.WriteLine();
            DrawLine('─', Primary);

            if (string.IsNullOrWhiteSpace(searchText))
            {
                WriteLine(Center($"Showing {shownCount} of {totalCount} records"), Primary);
            }
            else
            {
                WriteLine(Center($"Showing {shownCount} of {totalCount} records for: {searchText}"), Primary);
            }

            DrawLine('─', Primary);
            Console.WriteLine();
        }

        public static string Prompt(string label)
        {
            Console.WriteLine();
            Console.ForegroundColor = Primary;
            Console.Write($"  {label}: ");
            Console.ForegroundColor = Primary;

            string input = Console.ReadLine() ?? string.Empty;

            Console.ForegroundColor = Primary;

            return input;
        }

        public static string PromptInline(string label)
        {
            Console.ForegroundColor = Primary;
            Console.Write($"  {label}: ");
            Console.ForegroundColor = Primary;

            string input = Console.ReadLine() ?? string.Empty;

            Console.ForegroundColor = Primary;

            return input;
        }

        public static void PressEnterToContinue()
        {
            Console.WriteLine();
            Console.ForegroundColor = Primary;
            Console.Write("  Press Enter to continue...");
            Console.ReadLine();
            Console.ForegroundColor = Primary;
        }

        public static void PressEnterToGoBack()
        {
            Console.WriteLine();
            Console.ForegroundColor = Primary;
            Console.Write("  Press Enter to go back...");
            Console.ReadLine();
            Console.ForegroundColor = Primary;
        }

        public static string Choice()
        {
            Console.WriteLine();
            Console.ForegroundColor = Primary;
            Console.Write("    Your choice: ");
            Console.ForegroundColor = Primary;

            string input = Console.ReadLine() ?? string.Empty;

            Console.ForegroundColor = Primary;

            return input.Trim();
        }

        public static void DrawTableRow(string col1, string col2,
            ConsoleColor c1 = ConsoleColor.Yellow,
            ConsoleColor c2 = ConsoleColor.Yellow,
            int width1 = 20)
        {
            Write($"  {col1.PadRight(width1)}", c1);
            WriteLine(col2, c2);
        }

        public static void DrawTableHeader(string col1, string col2, int width1 = 20)
        {
            DrawLine('─', Primary);
            Write($"  {col1.PadRight(width1)}", Primary);
            WriteLine(col2, Primary);
            DrawLine('─', Primary);
        }

        public static string TaskStatusBadge(int status)
        {
            string text = string.Empty;

            switch (status)
            {
                case 1:
                    {
                        text = "[ To Do     ]";
                        break;
                    }
                case 2:
                    {
                        text = "[ In Prog.. ]";
                        break;
                    }
                case 3:
                    {
                        text = "[ Done ✓    ]";
                        break;
                    }
                default:
                    {
                        text = "[ Unknown   ]";
                        break;
                    }
            }

            return text;
        }

        public static ConsoleColor TaskStatusColor(int status)
        {
            ConsoleColor color = ConsoleColor.Yellow;

            switch (status)
            {
                case 1:
                    {
                        color = ConsoleColor.Yellow;
                        break;
                    }
                case 2:
                    {
                        color = ConsoleColor.Yellow;
                        break;
                    }
                case 3:
                    {
                        color = ConsoleColor.Yellow;
                        break;
                    }
                default:
                    {
                        color = ConsoleColor.Yellow;
                        break;
                    }
            }

            return color;
        }

        public static string PriorityBadge(int priority)
        {
            string text = string.Empty;

            switch (priority)
            {
                case 1:
                    {
                        text = " Low";
                        break;
                    }
                case 2:
                    {
                        text = " Med";
                        break;
                    }
                case 3:
                    {
                        text = " High";
                        break;
                    }
                default:
                    {
                        text = "?";
                        break;
                    }
            }

            return text;
        }

        public static ConsoleColor PriorityColor(int priority)
        {
            ConsoleColor color = ConsoleColor.Yellow;

            switch (priority)
            {
                case 1:
                    {
                        color = ConsoleColor.Yellow;
                        break;
                    }
                case 2:
                    {
                        color = ConsoleColor.Yellow;
                        break;
                    }
                case 3:
                    {
                        color = ConsoleColor.Red;
                        break;
                    }
                default:
                    {
                        color = ConsoleColor.Yellow;
                        break;
                    }
            }

            return color;
        }

        public static string RoleBadge(int role)
        {
            string text = string.Empty;

            switch (role)
            {
                case 1:
                    {
                        text = "Owner";
                        break;
                    }
                case 2:
                    {
                        text = "Admin";
                        break;
                    }
                default:
                    {
                        text = "User";
                        break;
                    }
            }

            return text;
        }

        public static bool Confirm(string message)
        {
            Console.WriteLine();
            Console.ForegroundColor = Primary;
            Console.Write($"  ⚠  {message} [y/N]: ");
            Console.ForegroundColor = Primary;

            string input = Console.ReadLine() ?? string.Empty;

            Console.ForegroundColor = Primary;

            return input.Trim().ToLower() == "y";
        }

        public static async Task ShowLoadingAsync(string message, int milliseconds = 600)
        {
            await Task.Delay(milliseconds);
        }

        public static int ReadInt(string text, int defaultValue = 0)
        {
            int number = defaultValue;

            if (!string.IsNullOrEmpty(text))
            {
                bool isNumber = true;

                for (int i = 0; i < text.Length; i++)
                {
                    if (!char.IsDigit(text[i]))
                    {
                        isNumber = false;
                    }
                }

                if (isNumber)
                {
                    number = Convert.ToInt32(text);
                }
            }

            return number;
        }

        public static bool IsInt(string text)
        {
            bool isNumber = true;

            if (string.IsNullOrEmpty(text))
            {
                isNumber = false;
            }
            else
            {
                for (int i = 0; i < text.Length; i++)
                {
                    if (!char.IsDigit(text[i]))
                    {
                        isNumber = false;
                    }
                }
            }

            return isNumber;
        }

        public static DateTime ReadDateTime(string text, DateTime defaultValue)
        {
            DateTime date = defaultValue;

            if (!string.IsNullOrEmpty(text))
            {
                string[] parts = text.Split('-');

                if (parts.Length == 3 &&
                    IsInt(parts[0]) &&
                    IsInt(parts[1]) &&
                    IsInt(parts[2]))
                {
                    int year = Convert.ToInt32(parts[0]);
                    int month = Convert.ToInt32(parts[1]);
                    int day = Convert.ToInt32(parts[2]);

                    if (year >= 1900 &&
                        month >= 1 &&
                        month <= 12 &&
                        day >= 1 &&
                        day <= DateTime.DaysInMonth(year, month))
                    {
                        date = new DateTime(year, month, day);
                    }
                }
            }

            return date;
        }

        public static bool IsDateTime(string text)
        {
            bool isDate = false;

            if (!string.IsNullOrEmpty(text))
            {
                string[] dateParts = text.Split('-');

                if (dateParts.Length == 3 &&
                    IsInt(dateParts[0]) &&
                    IsInt(dateParts[1]) &&
                    IsInt(dateParts[2]))
                {
                    int year = Convert.ToInt32(dateParts[0]);
                    int month = Convert.ToInt32(dateParts[1]);
                    int day = Convert.ToInt32(dateParts[2]);

                    if (year >= 1900 &&
                        month >= 1 &&
                        month <= 12 &&
                        day >= 1 &&
                        day <= DateTime.DaysInMonth(year, month))
                    {
                        isDate = true;
                    }
                }
            }

            return isDate;
        }

        public static void DrawPaginationBar(int currentPage, int totalPages)
        {
            Console.WriteLine();
            DrawLine('─', Primary);
            SetColor();

            Console.Write("  ");
            Write("[N] Next  ", currentPage < totalPages ? Primary : Muted);
            Write("[P] Prev  ", currentPage > 1 ? Primary : Muted);
            WriteLine("[0] Back", Primary);
        }
    }
}