public static class BookManagement
{
    extension(Book book)
    {
        public Book WithAuthor(Author author) => book.Authors.Any(existing => existing.id == author.id) ? book : book with { Authors = book.Authors.Add(author) };
    }
    
}