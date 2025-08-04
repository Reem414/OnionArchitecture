using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Models;
using Task=DAL.Models.Task;

namespace BL.Dto
{
    public class TaskDto
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public DateTime Date { get; set; }
        public TaskDto()
        {

        }
        public TaskDto(Task task)
        {
            Id = task.Id;
            Name = task.Name;
            Date = task.Date;
        }
        public Task convertToModel(TaskDto Dto)
        {
            var Task = new Task();
            {
                Id = Dto.Id;
                Name = Dto.Name;
                Date = Dto.Date;


            }
            return Task;
        }
        public static TaskDto FromModel(Task task)
        {
            return new TaskDto()
            {
                Id = task.Id,
                Name = task.Name,
                Date = task.Date,
            };
        }
    }
}
