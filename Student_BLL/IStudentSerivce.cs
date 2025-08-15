using Student_BLL.DTOs;
using Student_DAL.Entities;
using System.CodeDom;

namespace Student_BLL
{
    public interface IStudentService
    {
        public IEnumerable<StudentDTO> GetAll();

        public IEnumerable<StudentDTO> GetPassedStudents();

        public decimal GetAllAverage();

        public StudentDTO GetById(int id);

        public StudentDTO Add(StudentDTO dto);

        public void Update(StudentDTO dto);

        public void Delete(int id);
    }

}
