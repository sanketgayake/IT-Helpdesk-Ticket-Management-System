using Helpdesk.Domain.Entities;

namespace Helpdesk.Domain.Enties
{
    public class Department
    {
        public int Id { get; set; }

        public string DepartmentName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        public ICollection<User> Users { get; set; }  = new List<User>();

    }


}