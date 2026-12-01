
using ConsoleApp1.Enums;
using ConsoleApp1.Helpers;
using ConsoleApp1.Models;
using Spectre.Console;
using System.Globalization;

// INITIALIZATION

// Initialize all managers.
UserManager userManager = new UserManager();
JsonHelper jsonHelper = new JsonHelper();
PurchaseManager purchaseManager = new PurchaseManager();

// Load saved application data.
try
{
    await userManager.LoadUsers();

    BookManager.BooksList = await jsonHelper.Load();

    await purchaseManager.LoadPurchases();
}
catch (Exception ex)
{
    AnsiConsole.MarkupLine(
        "[red]Error loading application data![/]");

    AnsiConsole.WriteException(ex);
    return;
}

// Controls the main application loop.
bool isRunning = true;

// MAIN MENU
while (isRunning)
{
    try
    {
        AnsiConsole.Clear();

        AnsiConsole.Write(
            new FigletText("BOOK MANAGER")
                .Centered()
                .Color(Color.Yellow)
        );

        AnsiConsole.Write(
            new Rule("[yellow]Authentication[/]")
                .Centered()
        );

        // Display the authentication options.
        string choice = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[yellow]What would you like to do?[/]")
                .PageSize(5)
                .AddChoices(
                    "Login",
                    "Register",
                    "Exit"
                )
        );

        switch (choice)
        {
            // LOGIN
            case "Login":
                {
                    string username = AnsiConsole.Ask<string>("[green]Enter username:[/]");

                    string password = AnsiConsole.Prompt(new TextPrompt<string>("[green]Enter password:[/]").Secret());

                    // Verify the user's login credentials.
                    User? loggedInUser = userManager.Login(username, password);

                    if (loggedInUser == null)
                    {
                        AnsiConsole.MarkupLine("\n[red]Invalid username or password![/]");

                        Console.ReadKey(true);
                        break;
                    }

                    AnsiConsole.MarkupLine($"\n[green]Welcome, {Markup.Escape(loggedInUser.Username)}![/]");

                    // Redirect the logged-in user according to their role.
                    if (loggedInUser.Role == UserRole.Admin)
                    {
                        await AdminMenu();
                    }
                    else if (loggedInUser.Role == UserRole.User)
                    {
                        await UserMenu(loggedInUser);
                    }

                    break;
                }

            // REGISTER
            case "Register":
                {
                    string username = AnsiConsole.Ask<string>("[green]Choose a username:[/]");

                    string password = AnsiConsole.Prompt(new TextPrompt<string>("[green]Choose a password:[/]").Secret());

                    string confirmPassword = AnsiConsole.Prompt(new TextPrompt<string>("[green]Confirm password:[/]").Secret());

                    // Check whether both passwords match.
                    if (password != confirmPassword)
                    {
                        AnsiConsole.MarkupLine("[red]Passwords do not match![/]");

                        Console.ReadKey(true);
                        break;
                    }

                    UserRole role = UserRole.User;

                    // Save the newly registered account.
                    bool registered = await userManager.Register(username, password, role);

                    if (registered)
                    {
                        AnsiConsole.MarkupLine("\n[green]Registration successful![/]");
                    }
                    else
                    {
                        AnsiConsole.MarkupLine("\n[red]Registration failed! Username may already exist.[/]");
                    }

                    Console.ReadKey(true);
                    break;
                }

            // EXIT
            case "Exit":
                {
                    isRunning = false;

                    AnsiConsole.MarkupLine("[yellow]Goodbye![/]");

                    break;
                }
        }
    }
    catch (Exception ex)
    {
        // Handle unexpected errors in the main menu.
        AnsiConsole.MarkupLine("\n[red]An unexpected error occurred![/]");

        AnsiConsole.WriteException(ex);

        Console.ReadKey(true);
    }
}

// ADMIN MENU
async Task AdminMenu()
{
    // Controls whether the administrator stays in the menu.
    bool adminRunning = true;

    while (adminRunning)
    {
        try
        {
            AnsiConsole.Clear();

            // Display the administrator panel title.
            AnsiConsole.Write(new FigletText("ADMIN PANEL").Centered().Color(Color.Yellow));

            AnsiConsole.MarkupLine("[green]Logged in as Administrator[/]\n");

            // Display all available administrator operations.
            string choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[yellow]Choose an operation:[/]")
                    .PageSize(10)
                    .AddChoices(
                        "Add a book",
                        "Show all books",
                        "Search for a book",
                        "Delete a book",
                        "Update a book",
                        "Show all users",
                        "Show all purchases",
                        "Logout",
                        "Exit application"
                    )
            );

            // Execute the selected operation.
            switch (choice)
            {
                case "Add a book":
                    await AddBook();
                    break;

                case "Show all books":
                    ShowAllBooks();
                    break;

                case "Search for a book":
                    SearchBooks();
                    break;

                case "Delete a book":
                    await DeleteBook();
                    break;

                case "Update a book":
                    await UpdateBook();
                    break;

                case "Show all users":
                    ShowAllUsers();
                    break;

                case "Show all purchases":
                    ShowAllPurchases();
                    break;

                case "Logout":
                    adminRunning = false;
                    break;

                case "Exit application":
                    Environment.Exit(0);
                    break;
            }

            // Wait for the administrator before returning to the menu.
            if (adminRunning)
            {
                AnsiConsole.MarkupLine("\n[grey]Press any key to return to the Admin menu...[/]");

                Console.ReadKey(true);
            }
        }
        catch (Exception ex)
        {
            // Handle unexpected errors in administrator operations.
            AnsiConsole.MarkupLine("[red]An error occurred in the Admin menu![/]");

            AnsiConsole.WriteException(ex);

            Console.ReadKey(true);
        }
    }
}

// USER MENU
async Task UserMenu(User user)
{
    // Controls whether the customer stays logged in.
    bool userRunning = true;

    while (userRunning)
    {
        try
        {
            AnsiConsole.Clear();

            // Display the bookstore title.
            AnsiConsole.Write(new FigletText("BOOKSTORE").Centered().Color(Color.Yellow));

            // Welcome the currently logged-in customer.
            AnsiConsole.MarkupLine($"[green]Welcome, {Markup.Escape(user.Username)}![/]\n");

            // Display all customer operations.
            string choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[yellow]What would you like to do?[/]")
                    .AddChoices(
                        "Browse books",
                        "Search books",
                        "Buy a book",
                        "My purchased books",
                        "Check balance",
                        "Deposit money",
                        "Withdraw money",
                        "Delete Your Account",
                        "Logout",
                        "Exit application"
                    )
            );

            // Execute the selected customer operation.
            switch (choice)
            {
                case "Browse books":
                    ShowAvailableBooks();
                    break;

                case "Search books":
                    SearchBooks();
                    break;

                case "Buy a book":
                    await BuyBook(user);
                    break;

                case "My purchased books":
                    ShowMyPurchases(user);
                    break;

                case "Check balance":
                    CheckBalance(user);
                    break;

                case "Deposit money":
                    await DepositMoney(user);
                    break;

                case "Withdraw money":
                    await WithdrawMoney(user);
                    break;

                case "Delete Your Account":
                    await DeleteYourAccount(user.Id);
                    userRunning = false;
                    break;

                case "Logout":
                    userRunning = false;
                    break;

                case "Exit application":
                    Environment.Exit(0);
                    break;
            }

            // Wait before returning to the customer menu.
            if (userRunning)
            {
                AnsiConsole.MarkupLine("\n[grey]Press any key to continue...[/]");

                Console.ReadKey(true);
            }
        }
        catch (Exception ex)
        {
            // Handle unexpected errors in customer operations.
            AnsiConsole.MarkupLine("[red]An error occurred in the User menu![/]");

            AnsiConsole.WriteException(ex);

            Console.ReadKey(true);
        }
    }
}

// CHECK BALANCE
void CheckBalance(User user)
{
    // Display the customer's current account balance.
    AnsiConsole.Write(new Rule("[green]My balance[/]"));

    AnsiConsole.MarkupLine($"[yellow]Current balance: {user.Balance:F2} GEL[/]");
}

// DEPOSIT MONEY
async Task DepositMoney(User user)
{
    AnsiConsole.Write(new Rule("[green]Deposit money[/]"));

    // Ask the customer how much money they want to deposit.
    decimal amount = AnsiConsole.Prompt(
        new TextPrompt<decimal>("[yellow]Enter deposit amount (GEL):[/]")
        .Validate(value => value > 0
            ? ValidationResult.Success()
            : ValidationResult.Error(
                "[red]Amount must be greater than zero![/]"
            ))
    );

    // Update the customer's balance through UserManager.
    bool success = await userManager.Deposit(user.Id, amount);

    if (success)
    {
        AnsiConsole.MarkupLine($"[green]Successfully deposited {amount:F2} GEL![/]");

        // Display the updated balance.
        CheckBalance(user);
    }
    else
    {
        AnsiConsole.MarkupLine(
            "[red]Deposit failed![/]"
        );
    }
}

// WITHDRAW MONEY
async Task WithdrawMoney(User user)
{
    AnsiConsole.Write(new Rule("[green]Withdraw money[/]"));

    // Show the current balance before withdrawing.
    AnsiConsole.MarkupLine($"Current balance: [yellow]{user.Balance:F2} GEL[/]");

    // Ask how much money the customer wants to withdraw.
    decimal amount = AnsiConsole.Prompt(new TextPrompt<decimal>("[yellow]Enter withdrawal amount (GEL):[/]")
        .Validate(value => value > 0
            ? ValidationResult.Success()
            : ValidationResult.Error(
                "[red]Amount must be greater than zero![/]"
            ))
    );

    // Attempt to withdraw money through UserManager.
    bool success = await userManager.Withdraw(user.Id, amount);

    if (success)
    {
        AnsiConsole.MarkupLine($"[green]Successfully withdrew {amount:F2} GEL![/]");
    }
    else
    {
        AnsiConsole.MarkupLine("[red]Insufficient balance! Withdrawal failed.[/]");
    }

    // Display the remaining balance.
    CheckBalance(user);
}

// ADD BOOK
async Task AddBook()
{
    try
    {
        AnsiConsole.Write(new Rule("[green]Add a new book[/]"));

        // Ask for the book information.
        string title = AnsiConsole.Ask<string>("[yellow]Enter book title:[/]");

        string author = AnsiConsole.Ask<string>("[yellow]Enter book author:[/]");

        string dateInput = AnsiConsole.Ask<string>("[yellow]Enter release date (yyyy/MM/dd):[/]");

        // Validate the release date.
        if (!DateTime.TryParseExact(
            dateInput,
            "yyyy/MM/dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime date))
        {
            throw new FormatException("Invalid date format!");
        }

        if (date.Date > DateTime.Today)
        {
            throw new ArgumentException(
                "Future release dates are not allowed!");
        }

        // Ask for the initial quantity.
        int quantity = AnsiConsole.Prompt(new TextPrompt<int>("[yellow]Enter quantity:[/]")
                .Validate(q => q > 0
                    ? ValidationResult.Success()
                    : ValidationResult.Error("[red]Quantity must be greater than zero![/]"))
        );

        // Ask for the book price.
        decimal price = AnsiConsole.Prompt(new TextPrompt<decimal>("[yellow]Enter price:[/]")
                .Validate(p => p > 0
                    ? ValidationResult.Success()
                    : ValidationResult.Error("[red]Price must be greater than zero![/]"))
        );

        // Create the book and add it to the collection.
        Books book = new Books(title, author, date, quantity, price);

        // Save the updated book collection.
        await jsonHelper.Save(BookManager.BooksList);

        AnsiConsole.MarkupLine("[green]Book added successfully![/]");
    }
    catch (Exception ex)
    {
        AnsiConsole.MarkupLine("[red]Failed to add the book![/]");

        AnsiConsole.WriteException(ex);
    }
}

// SHOW ALL BOOKS
void ShowAllBooks()
{
    try
    {
        AnsiConsole.Write(new Rule("[green]All books[/]"));

        // Check whether the collection is empty.
        if (BookManager.BooksList.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]There are no books available![/]");

            return;
        }

        // Create a table for displaying books.
        Table table = new Table();

        table.AddColumn("ID");
        table.AddColumn("Title");
        table.AddColumn("Author");
        table.AddColumn("Release Date");
        table.AddColumn("Quantity");
        table.AddColumn("Price");

        // Add every book to the table.
        foreach (var book in BookManager.BooksList.Values)
        {
            table.AddRow(
                book.Id.ToString(),
                Markup.Escape(book.Title),
                Markup.Escape(book.AuthorName),
                book.ReleaseDate.ToString("yyyy/MM/dd"),
                book.Quantity.ToString(),
                $"{book.Price:F2} GEL"
            );
        }

        AnsiConsole.Write(table);
    }
    catch (Exception ex)
    {
        AnsiConsole.MarkupLine("[red]Failed to display books![/]");

        AnsiConsole.WriteException(ex);
    }
}

// SEARCH BOOKS
void SearchBooks()
{
    try
    {
        AnsiConsole.Write(new Rule("[green]Search books[/]"));

        // Ask the user for a book title.
        string search = AnsiConsole.Ask<string>("[yellow]Enter book title:[/]");

        if (string.IsNullOrWhiteSpace(search))
        {
            throw new ArgumentException("Search input cannot be empty!");
        }

        // Find books containing the entered title.
        var results = BookManager.BooksList.Values
            .Where(book => book.Title.Contains(
                search.Trim(),
                StringComparison.OrdinalIgnoreCase))
            .ToList();

        // Check whether any matching books were found.
        if (results.Count == 0)
        {
            AnsiConsole.MarkupLine("[red]No books found![/]");

            return;
        }

        // Create a table for the search results.
        Table table = new Table();

        table.AddColumn("ID");
        table.AddColumn("Title");
        table.AddColumn("Author");
        table.AddColumn("Release Date");
        table.AddColumn("Quantity");
        table.AddColumn("Price");

        foreach (var book in results)
        {
            table.AddRow(
                book.Id.ToString(),
                Markup.Escape(book.Title),
                Markup.Escape(book.AuthorName),
                book.ReleaseDate.ToString("yyyy/MM/dd"),
                book.Quantity.ToString(),
                $"{book.Price:F2} GEL"
            );
        }

        AnsiConsole.Write(table);
    }
    catch (Exception ex)
    {
        AnsiConsole.MarkupLine("[red]An error occurred while searching![/]");

        AnsiConsole.WriteException(ex);
    }
}

// DELETE BOOK
async Task DeleteBook()
{
    try
    {
        AnsiConsole.Write(new Rule("[red]Delete a book[/]"));

        // Check whether any books exist.
        if (BookManager.BooksList.Count == 0)
        {
            AnsiConsole.MarkupLine("[red]No books available![/]");

            return;
        }

        // Display books before selecting one.
        ShowAllBooks();

        int id = AnsiConsole.Ask<int>("\n[yellow]Enter the ID of the book to delete:[/]");

        // Verify that the selected book exists.
        if (!BookManager.BooksList.ContainsKey(id))
        {
            throw new KeyNotFoundException("Book with this ID was not found!");
        }

        // Confirm the deletion.
        bool confirm = AnsiConsole.Confirm("[red]Are you sure you want to delete this book?[/]");

        if (confirm)
        {
            await BookManager.DeleteBooks(id);
        }
        else
        {
            AnsiConsole.MarkupLine("[yellow]Deletion cancelled.[/]");
        }
    }
    catch (Exception ex)
    {
        AnsiConsole.MarkupLine("[red]Failed to delete the book![/]");

        AnsiConsole.WriteException(ex);
    }
}

// UPDATE BOOK
async Task UpdateBook()
{
    try
    {
        AnsiConsole.Write(new Rule("[green]Update a book[/]"));

        // Check whether books exist.
        if (BookManager.BooksList.Count == 0)
        {
            AnsiConsole.MarkupLine("[red]No books available![/]");

            return;
        }

        // Display all books.
        ShowAllBooks();

        int id = AnsiConsole.Ask<int>("\n[yellow]Enter the ID of the book to update:[/]");

        // Find the selected book.
        if (!BookManager.BooksList.TryGetValue(id, out Books? book))
        {
            throw new KeyNotFoundException("Book not found!");
        }

        // Ask for the updated book information.
        // Existing values are used as defaults.
        string title = AnsiConsole.Ask<string>("[yellow]New title:[/]", book.Title);

        string author = AnsiConsole.Ask<string>("[yellow]New author:[/]", book.AuthorName);

        string dateInput = AnsiConsole.Ask<string>("[yellow]New release date (yyyy/MM/dd):[/]", book.ReleaseDate.ToString("yyyy/MM/dd"));

        // Validate the new date.
        if (!DateTime.TryParseExact(
            dateInput,
            "yyyy/MM/dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime date))
        {
            throw new FormatException("Invalid date format!");
        }

        if (date.Date > DateTime.Today)
        {
            throw new ArgumentException("Future dates are not allowed!");
        }

        // Ask for the new quantity.
        int quantity = AnsiConsole.Prompt(new TextPrompt<int>("[yellow]New quantity:[/]")
                .DefaultValue(book.Quantity)
                .Validate(q => q > 0
                    ? ValidationResult.Success()
                    : ValidationResult.Error("[red]Quantity must be greater than zero![/]"))
        );

        // Ask for the new price.
        decimal price = AnsiConsole.Prompt(new TextPrompt<decimal>("[yellow]New price:[/]")
                .DefaultValue(book.Price)
                .Validate(p => p > 0
                    ? ValidationResult.Success()
                    : ValidationResult.Error("[red]Price must be greater than zero![/]"))
        );

        // Save all updated properties.
        await BookManager.UpdateBook(id, title, author, date, quantity, price);
    }
    catch (Exception ex)
    {
        AnsiConsole.MarkupLine("[red]Failed to update the book![/]");

        AnsiConsole.WriteException(ex);
    }
}

// SHOW ALL USERS
void ShowAllUsers()
{
    try
    {
        AnsiConsole.Write(new Rule("[green]Registered users[/]"));

        // Check whether any users are registered.
        if (UserManager.UsersList.Count == 0)
        {
            AnsiConsole.MarkupLine("[red]No users registered![/]");

            return;
        }

        // Create a table for registered users.
        Table table = new Table();

        table.AddColumn("ID");
        table.AddColumn("Username");
        table.AddColumn("Role");
        table.AddColumn("Balance");

        // Display each registered user's information.
        foreach (var user in UserManager.UsersList.Values)
        {
            table.AddRow(
                user.Id.ToString(),
                Markup.Escape(user.Username),
                user.Role.ToString(),
                $"{user.Balance:F2} GEL"
            );
        }

        AnsiConsole.Write(table);
    }
    catch (Exception ex)
    {
        AnsiConsole.MarkupLine("[red]Failed to display users![/]");

        AnsiConsole.WriteException(ex);
    }
}

// DELETE YOUR ACCOUNT
async Task DeleteYourAccount(int id)
{
    try
    {
        AnsiConsole.Write(new Rule("[red]Delete your account?[/]"));

        // Confirm the deletion.
        bool confirm = AnsiConsole.Confirm("[red]Are you sure you want to delete your account?[/]");

        if (confirm)
        {
            await UserManager.DeleteUsers(id);
        }
        else
        {
            AnsiConsole.MarkupLine("[yellow]Deletion cancelled.[/]");
        }
    }
    catch (Exception ex)
    {
        AnsiConsole.MarkupLine("[red]Failed to delete the book![/]");

        AnsiConsole.WriteException(ex);
    }
}

// SHOW AVAILABLE BOOKS
void ShowAvailableBooks()
{
    try
    {
        AnsiConsole.Write(new Rule("[green]Available books[/]"));

        // Retrieve only books that have stock available.
        var availableBooks = BookManager.BooksList.Values
            .Where(book => book.Quantity > 0)
            .ToList();

        // Check whether any books are available.
        if (availableBooks.Count == 0)
        {
            AnsiConsole.MarkupLine("[red]There are no available books![/]");

            return;
        }

        // Create a table to display available books.
        Table table = new Table();

        table.AddColumn("ID");
        table.AddColumn("Title");
        table.AddColumn("Author");
        table.AddColumn("Price");
        table.AddColumn("Available quantity");

        // Add each available book to the table.
        foreach (var book in availableBooks)
        {
            table.AddRow(
                book.Id.ToString(),
                Markup.Escape(book.Title),
                Markup.Escape(book.AuthorName),
                $"{book.Price:F2} GEL",
                book.Quantity.ToString()
            );
        }

        AnsiConsole.Write(table);
    }
    catch (Exception ex)
    {
        AnsiConsole.MarkupLine("[red]Failed to display available books![/]");

        AnsiConsole.WriteException(ex);
    }
}

// BUY BOOK
async Task BuyBook(User user)
{
    try
    {
        AnsiConsole.Write(new Rule("[green]Buy a book[/]"));

        // Display the available books before purchasing.
        ShowAvailableBooks();

        // Retrieve books that are currently in stock.
        var availableBooks = BookManager.BooksList.Values
            .Where(book => book.Quantity > 0)
            .ToList();

        // Stop if there are no books available.
        if (availableBooks.Count == 0)
        {
            return;
        }

        // Ask which book the customer wants to purchase.
        int bookId = AnsiConsole.Ask<int>("\n[yellow]Enter the ID of the book you want to buy:[/]");

        // Find the selected book.
        if (!BookManager.BooksList.TryGetValue(bookId, out Books? book))
        {
            throw new KeyNotFoundException("Book not found!");
        }

        // Make sure the selected book is in stock.
        if (book.Quantity <= 0)
        {
            throw new InvalidOperationException("This book is out of stock!");
        }

        // Ask how many copies the customer wants.
        int quantity = AnsiConsole.Prompt(new TextPrompt<int>("[yellow]How many copies would you like to buy?[/]")
            .Validate(q => q > 0 && q <= book.Quantity
                ? ValidationResult.Success()
                : ValidationResult.Error($"[red]Enter a quantity between 1 and {book.Quantity}.[/]")));

        // Calculate the total purchase cost.
        decimal totalPrice = book.Price * quantity;

        // Check whether the customer has enough money.
        if (user.Balance < totalPrice)
        {
            AnsiConsole.MarkupLine("[red]Insufficient balance![/]");

            AnsiConsole.MarkupLine($"Your balance: {user.Balance:F2} GEL");

            AnsiConsole.MarkupLine($"Required amount: {totalPrice:F2} GEL");

            return;
        }

        // Display a summary before completing the purchase.
        AnsiConsole.Write(
            new Panel(
                $"Book: {Markup.Escape(book.Title)}\n" +
                $"Quantity: {quantity}\n" +
                $"Price per copy: {book.Price:F2} GEL\n" +
                $"Total: {totalPrice:F2} GEL"
            )
            .Header("[yellow]Purchase summary[/]")
            .BorderColor(Color.Green)
        );

        // Ask the customer to confirm the purchase.
        bool confirm = AnsiConsole.Confirm("[green]Confirm purchase?[/]");

        if (!confirm)
        {
            AnsiConsole.MarkupLine("[yellow]Purchase cancelled.[/]");

            return;
        }

        // Process the purchase through PurchaseManager.
        bool purchased = await purchaseManager.BuyBook(
            user,
            bookId,
            quantity
        );

        if (purchased)
        {
            AnsiConsole.MarkupLine("\n[green]Purchase successful! Thank you for shopping![/]");
        }
        else
        {
            AnsiConsole.MarkupLine("\n[red]Purchase failed! Please check your balance and available stock.[/]");
        }
    }
    catch (Exception ex)
    {
        AnsiConsole.MarkupLine("[red]An error occurred during the purchase![/]");

        AnsiConsole.WriteException(ex);
    }
}

// SHOW MY PURCHASED BOOKS
void ShowMyPurchases(User user)
{
    try
    {
        AnsiConsole.Write(new Rule("[green]My purchased books[/]"));

        // Retrieve purchases belonging to the logged-in user.
        var purchases = purchaseManager
            .GetUserPurchases(user.Id)
            .ToList();

        // Check whether the user has made any purchases.
        if (purchases.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]You haven't purchased any books yet![/]");

            return;
        }

        // Create a table for the customer's purchase history.
        Table table = new Table();

        table.AddColumn("Purchase ID");
        table.AddColumn("Book");
        table.AddColumn("Quantity");
        table.AddColumn("Unit price");
        table.AddColumn("Total");
        table.AddColumn("Purchase date");

        // Display each purchase.
        foreach (var purchase in purchases)
        {
            table.AddRow(
                purchase.Id.ToString(),
                Markup.Escape(purchase.BookTitle),
                purchase.Quantity.ToString(),
                $"{purchase.UnitPrice:F2} GEL",
                $"{purchase.TotalPrice:F2} GEL",
                purchase.PurchaseDate.ToString(
                    "yyyy/MM/dd HH:mm"
                )
            );
        }

        AnsiConsole.Write(table);

        // Calculate how much the customer has spent.
        decimal totalSpent = purchases.Sum(purchase => purchase.TotalPrice);

        AnsiConsole.MarkupLine($"\n[green]Total spent: {totalSpent:F2} GEL[/]");
    }
    catch (Exception ex)
    {
        AnsiConsole.MarkupLine("[red]Failed to display purchase history![/]");

        AnsiConsole.WriteException(ex);
    }
}

// SHOW ALL PURCHASES (ADMIN ONLY)
void ShowAllPurchases()
{
    try
    {
        AnsiConsole.Write(new Rule("[green]All customer purchases[/]"));

        // Retrieve all purchases from PurchaseManager.
        var purchases = purchaseManager
            .GetAllPurchases()
            .ToList();

        // Check whether any purchases exist.
        if (purchases.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]No purchases have been made yet![/]");

            return;
        }

        // Create a table containing every purchase.
        Table table = new Table();

        table.AddColumn("Purchase ID");
        table.AddColumn("Username");
        table.AddColumn("Book");
        table.AddColumn("Quantity");
        table.AddColumn("Unit price");
        table.AddColumn("Total");
        table.AddColumn("Date");

        // Add every purchase to the table.
        foreach (var purchase in purchases)
        {
            table.AddRow(
                purchase.Id.ToString(),
                Markup.Escape(purchase.Username),
                Markup.Escape(purchase.BookTitle),
                purchase.Quantity.ToString(),
                $"{purchase.UnitPrice:F2} GEL",
                $"{purchase.TotalPrice:F2} GEL",
                purchase.PurchaseDate.ToString(
                    "yyyy/MM/dd HH:mm"
                )
            );
        }

        AnsiConsole.Write(table);

        // Calculate the total revenue generated by purchases.
        decimal totalRevenue = purchases.Sum(purchase => purchase.TotalPrice);

        AnsiConsole.MarkupLine($"\n[green]Total revenue: {totalRevenue:F2} GEL[/]");
    }
    catch (Exception ex)
    {
        AnsiConsole.MarkupLine("[red]Failed to display all purchases![/]");

        AnsiConsole.WriteException(ex);
    }
}
