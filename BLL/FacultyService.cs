using DAL.Models;
using System.Collections.Generic;
using System.Linq;

namespace BUS
{
    public class FacultyService
    {
        private readonly Model1 _context;

        public FacultyService()
        {
            _context = new Model1();
        }

        public List<Faculty> GetAll()
        {
            return _context.Faculties.ToList();
        }

        public Faculty FindById(int facultyId)
        {
            return _context.Faculties.FirstOrDefault(f => f.FacultyID == facultyId);
        }
    }
}