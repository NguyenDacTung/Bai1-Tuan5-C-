using DAL.Models; 
using System;
using System.Collections.Generic;
using System.Linq;

namespace BUS 
{
    public class StudentService
    {
        private readonly Model1 _context;

        public StudentService()
        {
            _context = new Model1();
        }


        public List<Student> GetAll()
        {
            return _context.Students.ToList();
        }

        /// <summary>
        /// </summary>
        public List<Student> GetAllHasNoMajor()
        {
            return _context.Students.Where(s => s.MajorID == null).ToList();
        }

        public List<Student> GetAllByFaculty(int facultyId)
        {
            return _context.Students.Where(s => s.FacultyID == facultyId).ToList();
        }


        public Student FindById(string studentId)
        {
            return _context.Students.FirstOrDefault(s => s.StudentID == studentId);
        }


        public void Add(Student student)
        {
            var existingStudent = FindById(student.StudentID);
            if (existingStudent != null)
            {
                throw new Exception("Mã số sinh viên đã tồn tại!");
            }
            _context.Students.Add(student);
            _context.SaveChanges();
        }

 
        public void Update(Student student)
        {
            var studentDb = FindById(student.StudentID);
            if (studentDb == null)
            {
                throw new Exception("Không tìm thấy sinh viên cần cập nhật!");
            }

            studentDb.FullName = student.FullName;
            studentDb.AverageScore = student.AverageScore;
            studentDb.FacultyID = student.FacultyID;
            studentDb.MajorID = student.MajorID;
            studentDb.Avatar = student.Avatar;

            _context.SaveChanges();
        }


        public void Delete(string studentId)
        {
            var studentDb = FindById(studentId);
            if (studentDb == null)
            {
                throw new Exception("Không tìm thấy sinh viên cần xóa!");
            }
            _context.Students.Remove(studentDb);
            _context.SaveChanges();
        }


 
        public List<Student> GetByFacultyAndNoMajor(int facultyId)
        {
            return _context.Students
                           .Where(s => s.FacultyID == facultyId && s.MajorID == null)
                           .ToList();
        }


        public void AssignMajorToStudents(int majorId, List<string> studentIDs)
        {

            var studentsToUpdate = _context.Students.Where(s => studentIDs.Contains(s.StudentID)).ToList();
            foreach (var student in studentsToUpdate)
            {
                student.MajorID = majorId;
            }
            _context.SaveChanges();
        }

    }
}