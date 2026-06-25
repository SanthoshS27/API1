namespace CoreWebAPI.Models.Requests
{
    public class EmployeeCreateRequest
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public int SalaryAmount { get; set; }
        public int DepartmentId { get; set; }
    }
}
