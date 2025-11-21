using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


// Три имена: Йоанис Гергиос Триантос
// Факултетен номер: Ф114191


namespace StudentRegistryApp
{
    
    public partial class Form1 : Form
    {
        // Тук пазим всички студенти, които сме добавили.
        private List<Student> students = new List<Student>();

        // Конструктор 
        public Form1()
        {
            InitializeComponent();
        }

        
        private void btnAdd_Click(object sender, EventArgs e)
        {
            Student s;

            // Опитваме да прочетем данните от полетата.
            if (!ReadStudentFromForm(out s))
            {
                // Ако има грешка във входа, спираме.
                return;
            }

            // Добавяме студента в списъка в паметта.
            students.Add(s);

            // Добавяме студента и в ListBox-а, за да се вижда.
            listBoxStudents.Items.Add(s);

            // Изчистваме полетата.
            ClearInputs();
        }

        // бутона Изтрий
        private void btnRemove_Click(object sender, EventArgs e)
        {
            int index = listBoxStudents.SelectedIndex;

            if (index == -1)
            {
                MessageBox.Show("Моля, изберете студент от списъка.");
                return;
            }

            // Махаме от списъка и от ListBox-а.
            students.RemoveAt(index);
            listBoxStudents.Items.RemoveAt(index);
        }

        // Чете данните от текстовите полета и прави обект Student.
        private bool ReadStudentFromForm(out Student student)
        {
            student = null;

            string name = txtName.Text.Trim();
            string fn = txtFacultyNumber.Text.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(fn))
            {
                MessageBox.Show("Моля, въведете име и факултетен номер.");
                return false;
            }

            double grade;

            try
            {
                // Преобразуваме текста към число (double).
                grade = Convert.ToDouble(txtGrade.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Невалидна оценка.\n" + ex.Message);
                return false;
            }

            // Създаваме студента.
            student = new Student(name, fn, grade);
            return true;
        }

        // Изчиства полетата за въвеждане.
        private void ClearInputs()
        {
            txtName.Clear();
            txtFacultyNumber.Clear();
            txtGrade.Clear();
            txtName.Focus();
        }

        
        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
    }
}
