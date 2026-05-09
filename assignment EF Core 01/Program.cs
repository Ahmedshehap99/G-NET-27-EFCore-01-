using System.Collections.Generic;

namespace assignment_EF_Core_01
{
    internal class Program
    {
        static void Main(string[] args)
        {

            using Assignment01.Models;
            using System;
            using System.Collections.Generic;
            using Microsoft.EntityFrameworkCore;
            using System.Linq;
            using System.Text;
            using System.Threading.Tasks;

namespace Assignment01
    {
        public class BookStoreContext : DbContext
        {
            public DbSet<Book> Books { get; set; }
            public DbSet<Author> Authors { get; set; }
            public DbSet<Category> Categories { get; set; }

            protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            {
                optionsBuilder.UseSqlServer(
                    "Server=.;Database=ReadMoreBooksDB;Trusted_Connection=True;TrustServerCertificate=True");
            }
        }
    }


    public class Author
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Bio { get; set; }
        public DateTime DateOfBirth { get; set; }

        public List<Book> Books { get; set; }
    }




    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string ISBN { get; set; }
        public decimal Price { get; set; }
        public int NumberOfPages { get; set; }
        public int YearPublished { get; set; }
        public bool IsInStock { get; set; }

        public int AuthorId { get; set; }
        public int CategoryId { get; set; }

        public Author Author { get; set; }
        public Category Category { get; set; }
    }


    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }

        public List<Book> Books { get; set; }
    }
    nternal class Program
    {
        static void Main(string[] args)
        {

        }
    }
    }   
