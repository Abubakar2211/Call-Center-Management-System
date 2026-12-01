using System.Collections.ObjectModel;

namespace Call_Center_Management_System.DTO
{
    public class CreatePermissionDTO
    {
        public string role { get; set; }
        public List<string> Permissions { get; set; } = new();
    }
}
