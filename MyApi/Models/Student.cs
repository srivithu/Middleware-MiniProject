namespace MyApi.Models
{
    public class Student
    {
        public Guid Id { get; set; }

        public required string Name { get; set; }

        public string? Address { get; set; }

        public string? Phone { get; set; }

    }
}
