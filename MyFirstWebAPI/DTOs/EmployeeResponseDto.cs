namespace MyFirstWebAPI.DTOs
{
    public class EmployeeResponseDto
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public decimal Salary { get; set; }

        public DepartmentDto Department { get; set; }

        public List<ProjectDto> Projects { get; set; }
    }
}
