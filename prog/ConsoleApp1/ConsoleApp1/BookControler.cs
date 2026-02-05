using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace ConsoleApp1
{
    internal class BookControler
    {
        private List<Book> books = new List<Book>();

        // Добавляем книгу в коллекцию
        public void AddBook(Book book)
        {
            books.Add(book);
        }

        // Метод сортировки по комбинации поля (жанр, автор, название)
        public void SortBooks()
        {
            bool swapped;
            do
            {
                swapped = false;
                for (int i = 0; i < books.Count - 1; i++)
                {
                    // Изменяем условие на противоположное, чтобы сортировка была правильной
                    if (CompareBooks(books[i], books[i + 1]) > 0)
                    {
                        Swap(i, i + 1); // Передаем индексы, а не сами элементы
                        swapped = true;
                    }
                }
            } while (swapped);
        }

        // Новый вспомогательный метод для обмена позиций элементов по индексам
        private void Swap(int indexA, int indexB)
        {
            var temp = books[indexA];
            books[indexA] = books[indexB];
            books[indexB] = temp;
        }

        // Остальная логика остается прежней

        // Функция сравнения двух книг (учитывая жанр, автора и название)
        private int CompareBooks(Book first, Book second)
        {
            int genreComparison = string.Compare(first.Genre, second.Genre, StringComparison.OrdinalIgnoreCase);

            if (genreComparison != 0)
                return genreComparison;

            int authorComparison = string.Compare(first.Author, second.Author, StringComparison.OrdinalIgnoreCase);

            if (authorComparison != 0)
                return authorComparison;

            return string.Compare(first.Title, second.Title, StringComparison.OrdinalIgnoreCase);
        }

        // Сохранение списка книг в файл
        public void SaveToFile(string filePath)
        {
            using StreamWriter writer = File.CreateText(filePath);
            foreach (var book in books)
            {
                writer.WriteLine($"{book.Genre},{book.Author},{book.Title}");
            }
        }
    }
}
