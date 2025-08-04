using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BL.Dto;
using DAL.Data;
using Microsoft.EntityFrameworkCore;

namespace BL.Service.TaskService
{
    public class TaskService : ITaskService
    {
        private readonly ApplicationDbContext _context;
        public TaskService(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<TaskDto> GetAll()
        {
            var data = _context.Tasks
            .Select(e => new TaskDto(e))
            .ToList();
            return data ?? new List<TaskDto>();
        }

    }
}
