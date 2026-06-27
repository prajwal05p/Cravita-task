using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TaskManagementAPI.Data;
using TaskManagementAPI.DTOs;
using TaskManagementAPI.Models;
using TaskStatus = TaskManagementAPI.Models.TaskStatus;

namespace TaskManagementAPI.Services
{
    public interface ITaskService
    {
        Task<TaskDto?> CreateAsync(CreateTaskDto dto);
        Task<PagedResult<TaskDto>> GetAllAsync(TaskFilterDto filter, int? employeeId = null);
        Task<TaskDto?> GetByIdAsync(int id);
        Task<TaskDto?> UpdateAsync(int id, UpdateTaskDto dto);
        Task<TaskDto?> UpdateStatusAsync(int id, string status, int requestingUserId);
        Task<bool> DeleteAsync(int id);
        Task<DashboardDto> GetDashboardAsync();
    }

    public class TaskService : ITaskService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public TaskService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<TaskDto?> CreateAsync(CreateTaskDto dto)
        {
            var employee = await _context.Users.FindAsync(dto.AssignedToId);
            if (employee == null) return null;

            var priority = Enum.Parse<Priority>(dto.Priority, true);

            var task = new TaskItem
            {
                Title = dto.Title,
                Description = dto.Description,
                Priority = priority,
                DueDate = dto.DueDate,
                AssignedToId = dto.AssignedToId
            };

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();

            await _context.Entry(task).Reference(t => t.AssignedTo).LoadAsync();
            return _mapper.Map<TaskDto>(task);
        }

        public async Task<PagedResult<TaskDto>> GetAllAsync(TaskFilterDto filter, int? employeeId = null)
        {
            var query = _context.Tasks.Include(t => t.AssignedTo).AsQueryable();

            if (employeeId.HasValue)
                query = query.Where(t => t.AssignedToId == employeeId.Value);

            if (!string.IsNullOrWhiteSpace(filter.Status) &&
                Enum.TryParse<TaskStatus>(filter.Status, true, out var status))
                query = query.Where(t => t.Status == status);

            if (!string.IsNullOrWhiteSpace(filter.Priority) &&
                Enum.TryParse<Priority>(filter.Priority, true, out var priority))
                query = query.Where(t => t.Priority == priority);

            if (filter.DueDate.HasValue)
                query = query.Where(t => t.DueDate.Date == filter.DueDate.Value.Date);

            query = filter.SortBy?.ToLower() == "duedate"
                ? (filter.Descending ? query.OrderByDescending(t => t.DueDate) : query.OrderBy(t => t.DueDate))
                : (filter.Descending ? query.OrderByDescending(t => t.CreatedAt) : query.OrderBy(t => t.CreatedAt));

            var total = await query.CountAsync();
            var items = await query.Skip((filter.Page - 1) * filter.PageSize).Take(filter.PageSize).ToListAsync();

            return new PagedResult<TaskDto>
            {
                Items = _mapper.Map<List<TaskDto>>(items),
                TotalCount = total,
                Page = filter.Page,
                PageSize = filter.PageSize
            };
        }

        public async Task<TaskDto?> GetByIdAsync(int id)
        {
            var task = await _context.Tasks.Include(t => t.AssignedTo).FirstOrDefaultAsync(t => t.Id == id);
            return task == null ? null : _mapper.Map<TaskDto>(task);
        }

        public async Task<TaskDto?> UpdateAsync(int id, UpdateTaskDto dto)
        {
            var task = await _context.Tasks.Include(t => t.AssignedTo).FirstOrDefaultAsync(t => t.Id == id);
            if (task == null) return null;

            task.Title = dto.Title;
            task.Description = dto.Description;
            task.Priority = Enum.Parse<Priority>(dto.Priority, true);
            task.DueDate = dto.DueDate;
            task.AssignedToId = dto.AssignedToId;

            await _context.SaveChangesAsync();
            await _context.Entry(task).Reference(t => t.AssignedTo).LoadAsync();
            return _mapper.Map<TaskDto>(task);
        }

        public async Task<TaskDto?> UpdateStatusAsync(int id, string status, int requestingUserId)
        {
            var task = await _context.Tasks.Include(t => t.AssignedTo).FirstOrDefaultAsync(t => t.Id == id);
            if (task == null) return null;

            // Employees can only update their own tasks
            if (task.AssignedToId != requestingUserId)
                throw new UnauthorizedAccessException("You can only update your own tasks.");

            task.Status = Enum.Parse<TaskStatus>(status, true);
            await _context.SaveChangesAsync();
            return _mapper.Map<TaskDto>(task);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null) return false;

            task.IsDeleted = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<DashboardDto> GetDashboardAsync()
        {
            var now = DateTime.UtcNow;
            var tasks = await _context.Tasks.ToListAsync();
            var employees = await _context.Users.Where(u => u.Role == UserRole.Employee).CountAsync();

            return new DashboardDto
            {
                TotalTasks = tasks.Count,
                PendingTasks = tasks.Count(t => t.Status == TaskStatus.Pending),
                InProgressTasks = tasks.Count(t => t.Status == TaskStatus.InProgress),
                CompletedTasks = tasks.Count(t => t.Status == TaskStatus.Completed),
                OverdueTasks = tasks.Count(t => t.DueDate < now && t.Status != TaskStatus.Completed),
                TotalEmployees = employees
            };
        }
    }
}
