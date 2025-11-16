using System.Collections.Immutable;

public record Book(Guid id, string Title, ImmutableList<Author> Authors);

public static class BookCreation
{
    extension(Book)
    {
        public static Book New(string title) => new Book(Guid.NewGuid(), title.AsValidTitle(), []);
        public static Book New(string title, IEnumerable<Author> authors) => new Book(Guid.NewGuid(), title.AsValidTitle(), authors.ToImmutableList());
        public static Book Restore(Guid id, string title, IEnumerable<Author> authors) => new Book(id, title.AsValidTitle(), authors.ToImmutableList());
    }

    extension(string title)
    {
        private string AsValidTitle() => string.IsNullOrWhiteSpace(title) ? throw new ArgumentException("Title cannot be empty") : title;
    }
}