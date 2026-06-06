using System;

namespace EmployeeDataManagement.ViewModels
{
    public class EmployeeBaseViewModel
    {
        public Guid Id { get; set; }

        public required string Nik { get; set; }

        public required string FullName { get; set; }
        public required string Gender { get; set; }
        public DateOnly BirthDate { get; set; }
        public required string Address { get; set; }
        public required string Nationality { get; set; }
    }
}