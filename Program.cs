using System;
using System.Text;

#region Q01
string title1 = "clean code";
string upperTitle = title1.ToUpper();
Console.WriteLine(title1);
Console.WriteLine(upperTitle);
#endregion

#region Q02
string a = "Clean Code";
string b = "Clean Code";
Console.WriteLine(ReferenceEquals(a, b));
#endregion

#region Q03
StringBuilder sb = new StringBuilder();
sb.Append("Book List");
sb.Append(" - Updated");
Console.WriteLine(sb);
#endregion

#region Q04
sb.Replace("Book List", "Library");
Console.WriteLine(sb);
#endregion

#region Q05
string title5 = "Clean Code";
int pages5 = 464;
string sentence5 = "Book: " + title5 + ", Pages: " + pages5;
Console.WriteLine(sentence5);
#endregion

#region Q06
string title6 = "Clean Code";
int pages6 = 464;
string sentence6 = $"Book: {title6}, Pages: {pages6}";
Console.WriteLine(sentence6);
#endregion

#region Q07
string title7 = "Clean Code";
int pages7 = 464;
string sentence7 = string.Format("Book: {0}, Pages: {1}", title7, pages7);
Console.WriteLine(sentence7);
#endregion

#region Q08
int pages8 = 464;
if (pages8 > 300)
{
    Console.WriteLine("Long Book");
}
else
{
    Console.WriteLine("Short Book");
}
#endregion

#region Q09
int pages9 = 464;
bool isAvailable = true;
if (pages9 > 300 && isAvailable)
{
    Console.WriteLine("You can borrow this book");
}
#endregion

#region Q10
string title10 = "Refactoring";
switch (title10)
{
    case "Clean Code":
        Console.WriteLine("Great choice!");
        break;
    case "Refactoring":
        Console.WriteLine("Nice pick!");
        break;
    default:
        Console.WriteLine("Never heard of it");
        break;
}
#endregion

#region Q11
int pages11 = 464;
string sizeLabel = pages11 > 300 ? "Long Book" : "Short Book";
Console.WriteLine(sizeLabel);
#endregion

#region Q12
string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };
for (int i = 0; i < books.Length; i++)
{
    Console.WriteLine((i + 1) + ". " + books[i]);
}
#endregion

#region Q13
int index13 = 0;
while (index13 < books.Length)
{
    Console.WriteLine(books[index13]);
    index13++;
}
#endregion

#region Q14
int count14 = 0;
do
{
    Console.WriteLine("Checking book...");
    count14++;
} while (count14 < 3);
#endregion

#region Q15
foreach (string book15 in books)
{
    Console.WriteLine(book15);
}
#endregion

#region Q16
foreach (string book16 in books)
{
    if (book16 == "Refactoring")
    {
        break;
    }
    Console.WriteLine(book16);
}
#endregion

#region Q17
foreach (string book17 in books)
{
    if (book17 == "The Pragmatic Programmer")
    {
        continue;
    }
    Console.WriteLine(book17);
}
#endregion

#region Q18
void PrintFirstBook()
{
    if (books.Length == 0)
    {
        return;
    }
    Console.WriteLine(books[0]);
}

PrintFirstBook();
#endregion