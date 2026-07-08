using Case_Study_01;
using System.Diagnostics.Tracing;
using System.Transactions;
namespace Case_Study_01
{
    public class Program
    {
        static Library_Methods lib = new Library_Methods();
        public Program(){
            lib.add_book("The Alchemist");
            lib.add_book("Atomic Habits");
            lib.add_book("The Hobbit");
            lib.add_book("To Kill a Mockingbird");
            lib.add_book("The Psychology of Money");
        }
        public static void DisplayAvailableBooks()
        {
            Dictionary<int, string> dis_avail_books = lib.display_available_books();
            if(dis_avail_books.Count > 0)
            {
                foreach (KeyValuePair<int, string> book in dis_avail_books)
                {
                    Console.WriteLine(book.Value + ":" + book.Key);
                }
            }
            else
            {
                Console.WriteLine("Sorry, No book is available to issue.");
            }
        }
        public static void DisplayIssuedBooks()
        {
            Dictionary<int, string> total_books = lib.display_total_books();
            Dictionary<int, int> issued_books = lib.display_issued_books();
            if (issued_books.Count > 0)
            {
                foreach (KeyValuePair<int, int> book in issued_books)
            {
                Console.WriteLine($"{total_books[book.Key]} has ID:{book.Key} is issued to Student ID:{book.Value}");
            }
            }
            else
            {
                Console.WriteLine("No book is currently issued to any student");
            }

        }
        public static void AddBook()
        {
            Console.WriteLine("Enter the book name: ");
            string s = Console.ReadLine();
            lib.add_book(s);
            Console.WriteLine("Book Successfully Added !!");
        }

        public static void IssueBookToStudent()
        {
            int flag = 3;
            while (flag > 0)
            {
                Dictionary<int, string> avail_books = lib.display_available_books();

                foreach (KeyValuePair<int, string> book in avail_books)
                {
                    Console.WriteLine(book.Value + "is available for issue and it's ID is  " + book.Key);
                }
                Console.Write("Enter the ID to select the book to issue - ");
                int book_id = Convert.ToInt32(Console.ReadLine());
                if (avail_books.ContainsKey(book_id))
                {
                    Console.Write($"Enter the Student ID to issue the book (ID: {book_id}) - ");
                    int student_id = Convert.ToInt32(Console.ReadLine());
                    lib.issue_books_to_students(book_id, student_id);
                    flag = -1;
                }
                else
                {
                    Console.WriteLine($"No book is available with ID:{book_id}");
                    Console.WriteLine("Select from available books only !");
                }
                flag -= 1;
            }
        }

        public static void ReturnBookByStudent()
        {
            int flag = 3;
            while (flag > 0)
            {
                Console.Write("Enter the Book ID:");
                int book_id = Convert.ToInt32(Console.ReadLine());
                Dictionary<int, int> issued_books = lib.display_issued_books();
                if (issued_books.ContainsKey(book_id))
                {
                    Console.Write("Enter the Student ID who return the book:");
                    int student_id = Convert.ToInt32(Console.ReadLine());

                    if (issued_books[book_id] == student_id)
                    {
                        lib.returned_book_by_student(student_id, book_id);
                        flag = -1;
                    }

                    else
                    {
                        Console.WriteLine($"No book with id:{book_id} is issued to student with id:{student_id}.");
                        Console.WriteLine("Please Enter the Correct Details");
                    }

                }
                else
                {
                    Console.WriteLine($"No book with id:{book_id} is issued yet.");
                    Console.WriteLine("Please Enter the Correct Details");
                }
                flag -= 1;
            }
            
        }
        public static void Main(string[] args)
        {
            Program p = new Program();
            Console.WriteLine("What you want to do ?");
            int temp = 1;
            while (temp == 1)
            {
                Console.WriteLine("1. Display Available Books");
                Console.WriteLine("2. Display Issued Books");
                Console.WriteLine("3. Add a Book");
                Console.WriteLine("4. Issue a book to the student");
                Console.WriteLine("5. Return a book by a Student");
                Console.WriteLine("6. Exit");
                Console.WriteLine();
                int opt = Convert.ToInt32(Console.ReadLine()); 

                switch (opt)
                {
                    case 1:
                        DisplayAvailableBooks();
                        break;
                    case 2:
                        DisplayIssuedBooks();
                        break;
                    case 3:
                        AddBook();
                        break;
                    case 4:
                        IssueBookToStudent();
                        break;
                    case 5:
                        ReturnBookByStudent();
                        break;
                    case 6:
                        temp = 0;
                        break;
                    default:
                        Console.WriteLine("Choose from the given options only !!");
                        break;
                }
                Console.WriteLine();
                Console.WriteLine("What you want to do next?");
                Console.WriteLine();
                Console.WriteLine();
            }
        }
    }
}
