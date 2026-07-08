using System;
using System.Collections.Generic;
using System.Text;
using Case_Study_01;

namespace Case_Study_01
{
    public class Library_Methods : Library
    {
        private int nextBookId = 1;
        public override Dictionary<int, string> books { get; set; } = new Dictionary<int, string>();
        public override Dictionary<int, string> available_books { get; set; } = new Dictionary<int, string>();
        public override Dictionary<int, int> issued_books { get; set; } = new Dictionary<int, int>();
        public override void add_book(string book_name)
        {
            books.Add(nextBookId, book_name);
            available_books.Add(nextBookId, book_name);
            nextBookId += 1;
        }

        public override Dictionary<int, string> display_total_books()
        {
            return books;
        }

        public override Dictionary<int, string> display_available_books()
        {
            return available_books;
        }

        public override void issue_books_to_students(int book_id, int student_id)
        {
            issued_books.Add(book_id, student_id);
            available_books.Remove(book_id);
        }

        public override Dictionary<int, int> display_issued_books()
        {
            return issued_books;
        }


        public override void returned_book_by_student(int student_id, int book_id)
        {
            issued_books.Remove(book_id);
            available_books.Add(book_id, books[book_id]);
        }
    }
}
