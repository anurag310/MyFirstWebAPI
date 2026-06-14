namespace MyFirstWebAPI.DTOs
{
    public class EmployeeCreateDto
    {
        public string Name { get; set; }

        public decimal Salary { get; set; }

        public int DepartmentId { get; set; }
    }
}
