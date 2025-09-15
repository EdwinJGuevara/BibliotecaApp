using System;
using System.Collections.Generic;
using System.Linq;
using BibliotecaApp.Data;
using BibliotecaApp.Models;

namespace BibliotecaApp.Services
{
    public class LibraryService
    {
        private readonly DataStore<Book> books;
        private readonly DataStore<Usuario> users;
        private readonly DataStore<Prestamo> loans;

        public LibraryService(DataStore<Book> b, DataStore<Usuario> u, DataStore<Prestamo> l)
        {
            books = b; users = u; loans = l;
        }

        public void AddBook(Book book) => books.Add(book);
        public IEnumerable<Book> GetAllBooks() => books.GetAll();

        public List<Book> GetTopLibrosPrestados(int top = 5)
        {
            return books.GetAll().OrderByDescending(b => b.VecesPrestado).Take(top).ToList();
        }
    }
}
