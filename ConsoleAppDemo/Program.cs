using Spectre.Console;
using ConsoleAppDemo;

var employees = new List<Employee>();

AnsiConsole.Write(
    new FigletText("Employee Manager")
        .Centered()
        .Color(Color.Green));

AnsiConsole.MarkupLine("[underline yellow]Welcome to the Employee Manager Application![/]");
AnsiConsole.MarkupLine("[grey]Leave name empty to finish input.[/]\n");

while (true)
{
    string name = AnsiConsole.Prompt(
        new TextPrompt<string>("[bold yellow]Name:[/]")
        .AllowEmpty());

    if (string.IsNullOrWhiteSpace(name))
        break;

    string position = AnsiConsole.Prompt(
        new TextPrompt<string>("[bold yellow]Position:[/]")
        .Validate(p =>
        {
            if (string.IsNullOrWhiteSpace(p))
                return ValidationResult.Error("[red]Position is required[/]");

            return ValidationResult.Success();
        }));

    decimal salary = AnsiConsole.Prompt(
        new TextPrompt<decimal>("[bold yellow]Salary:[/]")
        .Validate(p =>
        {
            if (p < 0)
                return ValidationResult.Error("[red]Salary must be >= 0[/]");

            return ValidationResult.Success();
        }));

    employees.Add(new Employee
    {
        Name = name.Trim(),
        Position = position.Trim(),
        Salary = salary
    });

    AnsiConsole.MarkupLine("[green]Employee added successfully![/]\n");
}

if (employees.Count == 0)
{
    AnsiConsole.MarkupLine("[red]No employees entered.[/]");
    return;
}

var table = new Table();
table.Border = TableBorder.Rounded;
table.AddColumn("[yellow]Name[/]");
table.AddColumn("[yellow]Position[/]");
table.AddColumn("[yellow]Salary ($)[/]");

foreach (var emp in employees)
{
    table.AddRow(emp.Name, emp.Position, emp.Salary.ToString("N2"));
}

AnsiConsole.Clear();
AnsiConsole.Write(table);

decimal total = employees.Sum(e => e.Salary);

AnsiConsole.MarkupLine($"\n[bold cyan]Total Salary:[/] {total:N2}");
AnsiConsole.MarkupLine($"[bold cyan]Average Salary:[/] {total / employees.Count:N2}");

Console.ReadKey();