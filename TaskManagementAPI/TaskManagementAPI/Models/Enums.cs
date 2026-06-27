namespace TaskManagementAPI.Models
{
    public enum Priority
    {
        Low = 1,
        Medium = 2,
        High = 3
    }

    public enum TaskStatus
    {
        Pending = 1,
        InProgress = 2,
        Completed = 3
    }

    public enum UserRole
    {
        Admin = 1,
        Employee = 2
    }
}
