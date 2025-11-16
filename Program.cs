var gamma = Author.New("Erich", "Gamma");
var helm = Author.New("Richard", "Helm");
var johnson = Author.New("Ralph", "Johnsno");
var vlissides = Author.New("John", "Vlissides");

var designPatterns = Book.New("Design Patterns", [ gamma, helm, johnson, vlissides ]);

var keninghan = Author.New("Brian", "Kernighan");
var ritchie = Author.New("Dennis", "Ritchie");

var theCProgrammingLanguage = Book.New("The C programming language")
    .WithAuthor(keninghan)
    .WithAuthor(ritchie);

Console.WriteLine(designPatterns.ToLabel());
Console.WriteLine(theCProgrammingLanguage.ToLabel());