using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ContosoUniversity.Models
{
	public class Student
	{
		public int ID { get; set; }
		[Display(Name ="Фамилия")]
		[StringLength(50)]
		[RegularExpression(@"^[A-ZА-Я]+[a-zа-я]*$")]
		public string LastName { get; set; }
		[Display(Name = "Имя")]
		[StringLength(50)]
		[RegularExpression(@"^[A-ZА-Я]+[a-zа-я]*$")]
		public string FirstName { get; set; }
		[Display(Name = "Дата рождения")]
		[DataType(DataType.Date)]
		[DisplayFormat(DataFormatString = "{0:yyyy.MM.dd}", ApplyFormatInEditMode = true)]
		public DateTime EnrollmentDate { get; set; } //Дата поступления
													 //Calculated propertis
		[DisplayName("Студент")]
		public string FullName
		{
			get => $"{LastName}+{FirstName}";
		}
		//Navigatin propertis
		public ICollection<Enrollment> Enrollments { get; set; }
	}
}
