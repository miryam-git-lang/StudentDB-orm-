using System;
using StudentDB_orm_.Services;

namespace StudentDB_orm_
{
	class Program
	{
		static void Main(string[] args)
		{
			StudentService studentService = new StudentService();

			//studentService.CreateStudent("Miriam", 16);
			//studentService.CreateStudent("Leyla", 16);
			//studentService.CreateStudent("Emir", 11);

			//studentService.ReadStudents();

			//studentService.UpdateStudents(1, "Emin", 22);

			studentService.DeleteStudents(1);
		}
	}
}