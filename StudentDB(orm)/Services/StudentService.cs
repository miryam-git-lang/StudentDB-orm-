using System;
using System.Collections.Generic;
using System.Text;
using StudentDB_orm_.Data;
using StudentDB_orm_.Models;

namespace StudentDB_orm_.Services
{
	internal class StudentService : Student
	{
		public void CreateStudent(string name, int age)
		{
			var student = new Student { Name = name, Age = age };

			StudentDBContext dbContext = new StudentDBContext();

			dbContext.Students.Add(student);
			dbContext.SaveChanges();
		}

		public void ReadStudents()
		{
			StudentDBContext dbContext = new StudentDBContext();
			var allStudents = dbContext.Students.ToList();
		}

		public void UpdateStudents(int id, string newName, int newAge)
		{
			StudentDBContext dbContext = new StudentDBContext();
			var studentToUpdate = dbContext.Students.FirstOrDefault(b => b.Id == id);

			if (studentToUpdate != null)
			{
				studentToUpdate.Name = newName;
				studentToUpdate.Age = newAge;
				dbContext.SaveChanges();
			}
		}

		public void DeleteStudents(int id)
		{
			StudentDBContext dbContext = new StudentDBContext();
			var studentToDelete = dbContext.Students.FirstOrDefault(b => b.Id == id);

			if (studentToDelete != null)
			{
				dbContext.Students.Remove(studentToDelete);
				dbContext.SaveChanges();
			}


		}
	}
}
