using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContosoUnivercity.Models
{
	public class Course
	{
		[DatabaseGenerated(DatabaseGeneratedOption.None)]
		public int CourseID {  get; set; }
		public string Title { get; set; }
		public int Credits { get; set; }
		//Navigation propertis//
		public ICollection<Enrollment> Enrollments { get; set; }
	}
}
