using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Case_Study_01
{
    public abstract class Library
    {
        public abstract Dictionary<int, string> books { get; set; }
        public abstract Dictionary<int, string> available_books { get; set; }

        public abstract Dictionary<int, int> issued_books { get; set; }

        public abstract void add_book(string book_name);
        public abstract Dictionary<int, string> display_total_books();
        public abstract Dictionary<int, string> display_available_books();
        public abstract Dictionary<int, int> display_issued_books();

        public abstract void issue_books_to_students(int book_id, int student_id); // each book issued once per student, but a student can upto 3 books at a time.


        public abstract void returned_book_by_student(int student_id, int book_id);



    }
}
