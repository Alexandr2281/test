// See https://aka.ms/new-console-template for more information
using ConsoleApp1;

internal class Program
{
    private static void Main(string[] args)
    {
       

        // Создаем экземпляр контроллера

        BookControler controller = new BookControler();
        // Добавляем книги
        controller.AddBook(new Book { Genre = "Фантастика", Author = "Кларк", Title = "Космическая одиссея" });
        controller.AddBook(new Book { Genre = "Детектив", Author = "Дойл", Title = "Собака Баскервилей" });
        controller.AddBook(new Book { Genre = "Научная фантастика", Author = "Хайнлайн", Title = "Звездный десант" });
        controller.AddBook(new Book { Genre = "Исторический роман", Author = "Толстой", Title = "Война и мир" });
        controller.AddBook(new Book { Genre = "Приключения", Author = "Верн", Title = "Таинственный остров" });

        // Сортируем список книг
        controller.SortBooks();

        // Сохраняем в файл
        controller.SaveToFile("sorted_books.txt");
    }
}

public struct Book
{
    public string Genre { get; set; }
    public string Author { get; set; }
    public string Title { get; set; }
}