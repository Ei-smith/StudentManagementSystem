using StudentService.Application.DTOs;
using StudentService.Application.Interfaces;
using StudentService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentService.Application.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;
        public StudentService(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }
        public async Task<StudentDto> AddAsync(CreateStudentDto dto)
        {
            var student = new Student
            {
                Name = dto.Name,
                Age = dto.Age,
                Email = dto.Email,
                Course = dto.Course

            };
            await _studentRepository.AddAsync(student);
            return new StudentDto
            {
                Id = student.Id,
                Name = student.Name,
                Age = student.Age,
                Email = student.Email,
                Course = student.Course
            };
        }

        public async Task DeleteAsync(int id)
        {
            var student = await _studentRepository.GetByIdAsync(id);
            if (student == null)
                throw new Exception("Student not found");
            await _studentRepository.DeleteAsync(student);
        }

        public async Task<List<StudentDto>> GetAllAsync()
        {
            var students = await _studentRepository.GetAllAsync();

            return students.Select(x => new StudentDto
            {
                Id = x.Id,
                Name = x.Name,
                Age = x.Age,
                Email = x.Email,
                Course = x.Course
            }).ToList();
        }

        public async Task<StudentDto> GetByIdAsync(int id)
        {
           var student = await _studentRepository.GetByIdAsync(id);
            if(student == null)
                throw new Exception("Student not found");
            return new StudentDto
            {
                Id = student.Id,
                Name = student.Name,
                Age = student.Age,
                Email = student.Email,
                Course = student.Course
            };
        }

        public async Task<StudentDto> UpdateAsync(int id, UpdateStudentDto dto)
        {
            var student = await _studentRepository.GetByIdAsync(id);
            if (student == null)
                throw new Exception("Student not found");
            student.Name = dto.Name ?? student.Name;

            student.Age = dto.Age ?? student.Age;

            student.Email = dto.Email ?? student.Email;

            student.Course = dto.Course ?? student.Course;

            await _studentRepository.UpdateAsync(student);
            return new StudentDto
            {
                Id = student.Id,
                Name = student.Name,
                Age = student.Age,
                Email = student.Email,
                Course = student.Course
            };
        }
    }
}
