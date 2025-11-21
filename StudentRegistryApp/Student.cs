using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Три имена: Йоанис Гергиос Триантос
// Факултетен номер: Ф114191


namespace StudentRegistryApp
{
   
    /// Клас Student представя един студент с име, факултетен номер и оценка.
    public class Student
    {
        // Свойства на студента (информацията за него).
        public string FullName { get; set; }
        public string FacultyNumber { get; set; }
        public double Grade { get; set; }

        /// <summary>
        /// Конструктор без параметри - създава "празен" студент.
        /// </summary>
        public Student()
        {
            FullName = "";
            FacultyNumber = "";
            Grade = 0.0;
        }

        /// <summary>
        /// Конструктор с параметри - създава студент с подадени стойности.
        /// </summary>
        /// <param name="fullName"    >Трите имена на студента.</param>
        /// <param name="facultyNumber" >Факултетен номер.</param>
        /// <param name="grade"    >Оценка (2.00 - 6.00).</param>
        public Student(string fullName, string facultyNumber, double grade)
        {
            FullName = fullName;
            FacultyNumber = facultyNumber;

            // Малка проверка за оценката, за да не е напълно грешна.
            if (grade < 2.0 || grade > 6.0)
            {
                Grade = 2.0; // по подразбиране "слаб 2"
            }
            else
            {
                Grade = grade;
            }
        }

        /// <summary>
        /// Така ще се показва студентът в списъка (ListBox).
        /// </summary>
        /// <returns>Текст с име, фак. номер и оценка.</returns>
        public override string ToString()
        {
            return FullName + " - " + FacultyNumber + " - " + Grade.ToString("F2");
        }
    }
}

