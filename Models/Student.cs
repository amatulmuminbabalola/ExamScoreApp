public class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public double MathScore { get; set; }
    public double EnglishScore { get; set; }
    public double PhysicsScore { get; set; }
    public double ChemistryScore { get; set; }
    public double BiologyScore { get; set; }
    public double StoredTotal { get; set; }
    public double StoredAverage { get; set; }
    public string StoredGrade { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

}



// // }using System.ComponentModel.DataAnnotations;
// using System.ComponentModel.DataAnnotations.Schema;

// namespace ExamScoreApp.Models
// {
//     public class Student
//     {
//         public int Id { get; set; }

//         [Required(ErrorMessage = "Student name is required.")]
//         [StringLength(100)]
//         [Display(Name = "Student Name")]
//         public string Name { get; set; } = string.Empty;

//         [Required, Range(0, 100)]
//         [Display(Name = "Math")]
//         public double MathScore { get; set; }

//         [Required, Range(0, 100)]
//         [Display(Name = "English")]
//         public double EnglishScore { get; set; }

//         [Required, Range(0, 100)]
//         [Display(Name = "Physics")]
//         public double PhysicsScore { get; set; }

//         [Required, Range(0, 100)]
//         [Display(Name = "Chemistry")]
//         public double ChemistryScore { get; set; }

//         [Required, Range(0, 100)]
//         [Display(Name = "History")]
//         public double HistoryScore { get; set; }

//         [NotMapped]
//         public double Total => MathScore + EnglishScore + PhysicsScore + ChemistryScore + HistoryScore;

//         [NotMapped]
//         public double Average => Total / 5.0;

//         [NotMapped]
//         public string Grade => Average switch
//         {
//             >= 90 => "A",
//             >= 80 => "B",
//             >= 70 => "C",
//             >= 60 => "D",
//             _      => "F"
//         };

//         // Stored in DB for list page sorting/display
//         public double StoredTotal { get; set; }
//         public double StoredAverage { get; set; }
//         public string StoredGrade { get; set; } = string.Empty;

//         public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
//     }
// }