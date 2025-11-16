public static class Formatting
{
    extension(Author author)
    {
        public string ToLabel() => (author.FirstName, author.LastName) switch 
        {
            (var first, "") => first,
            (var first, var last) => $"{first}{last}"
        };
    }

    extension(Book book)
    {
        public string ToLabel() => book.Authors switch
        {
            [] => book.Title,
            [var single] => $"{book.Title} by {single.ToLabel()}",
            [var first, var second] => $"{book.Title} by {first.ToLabel()} and {second.ToLabel()}",
            [var first, ..] => $"{book.Title} by {first.ToLabel()} et al."
        };
    }
}