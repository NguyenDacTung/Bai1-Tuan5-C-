using DAL.Models;
using System.Collections.Generic;
using System.Linq;

namespace BUS
{
    public class MajorService
    {
        private readonly Model1 _context = new Model1();

        public List<Major> GetByFaculty(int facultyId)
        {
            return _context.Majors.Where(m => m.FacultyID == facultyId).ToList();
        }
    }
}