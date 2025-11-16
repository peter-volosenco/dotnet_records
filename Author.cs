public record Author(Guid id, string FirstName, string LastName);

public static class AuthorCreation
{
    extension(Author)
    {
        public static Author New(string firstName, string lastName) => new Author(Guid.NewGuid(), firstName.AsValidNane(), lastName);

        public static Author Restore(Guid id, string firstName, string lastName) => new Author(id, firstName.AsValidNane(), lastName);

    }

    extension(string name)
    {
        private string AsValidNane() => string.IsNullOrWhiteSpace(name) ? throw new ArgumentException("Name cannot be empty") : name;
    }
}