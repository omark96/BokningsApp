using Microsoft.IdentityModel.Tokens;

namespace BokningsApp.UIComponents.Form;

internal class Table<T>
{
    public string Title { get; set; } = string.Empty;
    public string Header { get; set; } = string.Empty;
    public string Bottom { get; set; } = string.Empty;
    public List<T> Items { get; set; } = [];
    public List<string> Rows { get; set; } = [];
    public Func<T, int, string> RowFormatter { get; set; }
    public int InnerWidth { get; set; }

    public Table(string title, string header, List<T> rows, Func<T, int, string> rowFormatter)
    {
        Header = header;
        Title = title;
        RowFormatter = rowFormatter;
        InnerWidth = int.Max(Header.Length, title.Length);
        Items = rows;
        for (int i = 0; i < Items.Count; i++)
        {
            T item = Items[i];
            string row = RowFormatter(item, i);
            Rows.Add(row);
            if (row.Length > InnerWidth)
            {
                InnerWidth = row.Length;
            }
        }
    }

    public void Draw()
    {
        Console.WriteLine($"┌{Title}{new string('─', InnerWidth - Title.Length)}┐");
        Console.WriteLine($"│{Header}│");
        Console.WriteLine($"├{new string('─', InnerWidth)}┤");
        foreach (string row in Rows)
        {
            Console.WriteLine($"│{row}│");
        }
        if (!Bottom.IsNullOrEmpty())
        {
            Console.WriteLine($"│{Bottom}│");
        }
        Console.WriteLine($"└{new string('─', InnerWidth)}┘");
    }
}
