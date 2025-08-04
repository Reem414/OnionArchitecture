using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BL.Dto;

namespace BL.Service.TaskService
{
    public interface ITaskService
    {
        List<TaskDto> GetAll();
       
    }
}
