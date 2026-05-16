using StudentService.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentService.Application.Interfaces
{
    public interface IStudentService
    {
        Task<List<StudentDto>> GetAllAsync();

        Task<StudentDto> GetByIdAsync(int id);

        Task<StudentDto> AddAsync(CreateStudentDto dto);

        Task<StudentDto> UpdateAsync(int id, UpdateStudentDto dto);

        Task DeleteAsync(int id);
    }
}
