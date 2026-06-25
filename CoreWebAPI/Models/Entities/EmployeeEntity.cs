namespace CoreWebAPI.Models.Entities
{
    public class EmployeeEntity 
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public int DepartmentId { get; set; }
        public int Amount { get; set; }
        public int CreatedBy { get; set; }
    }
}
