using Humanizer;
using Student_BLL.DTOs;
using Student_DAL.Entities;
using T_DAL.Repository;

namespace Student_BLL
{
    public class StudentService : IStudentService
    {
        private readonly IGenericRepository<Student> _repository;

        public StudentService(IGenericRepository<Student> repository)
        {
            _repository = repository;
        }

        public IEnumerable<StudentDTO> GetAll()
        {
            return _repository.GetAll()
                .Select(s => new StudentDTO
                {
                    Id = s.Id,
                    Name = s.Name,
                    Age = s.Age,
                    Grade = s.Grade
                }).ToList();
        }

        public StudentDTO GetById(int id)
        {
            var std = _repository.GetById(id);
            if (std == null)
                return null;

            return new StudentDTO
            {
                Id = std.Id,
                Name = std.Name,
                Age = std.Age,
                Grade = std.Grade
            };
        }

        public StudentDTO Add(StudentDTO dto)
        {

            var student = new Student
            {        
                Name = dto.Name,     
                Age = dto.Age,     
                Grade = dto.Grade
           };

            _repository.Add(student);

            dto.Id = student.Id;
            return dto;         
        }

        public void Update(StudentDTO dto)
        {

            var existingStudent = _repository.GetById(dto.Id);
            if (existingStudent == null)
                throw new Exception("Student not found");


            existingStudent.Name = dto.Name;
            existingStudent.Age = dto.Age;
            existingStudent.Grade = dto.Grade;

            _repository.Update(existingStudent);
            
        }

        public void Delete(int id)
        {
            var std = _repository.GetById(id);
            if (std == null)
                throw new Exception("Student not found");

            _repository.Delete(id);
        }

        public IEnumerable<StudentDTO> GetPassedStudents()
        {
            return _repository.GetAll()
               .Select(s => new StudentDTO
               {
                   Id = s.Id,
                   Name = s.Name,
                   Age = s.Age,
                   Grade = s.Grade

               }).Where(s=>s.Grade > 50).ToList();
        }

        public decimal GetAllAverage()
        {
            return _repository.GetAll().Average(s => s.Grade);
        }

    }


}
