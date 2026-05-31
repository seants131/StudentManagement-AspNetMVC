namespace StudentManagement.Models
{
    public class Grade
    {
        public int Id { get; set; }
        public double Score { get; set; }

        // Khóa ngoại trỏ tới Student
        public int StudentId { get; set; }
        public Student Student { get; set; }

        // Khóa ngoại trỏ tới Subject
        public int SubjectId { get; set; }
        public Subject Subject { get; set; }
    }
}