using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.EntityFrameworkCore;
using StudentDB_orm_.Models;

namespace StudentDB_orm_.Data
{
	internal class StudentDBContext : DbContext
	{
		public DbSet<Student> Students { get; set; }

		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			if (!optionsBuilder.IsConfigured)
				optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=Students;Trusted_Connection = True");
		}
	}
}
