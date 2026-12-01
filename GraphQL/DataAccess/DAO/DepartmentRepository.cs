using GraphQL.DataAccess.Entity;
using Microsoft.EntityFrameworkCore;

namespace GraphQL.DataAccess.DAO
{
    public class DepartmentRepository
    {
        private readonly AppDbContext _context;
        public DepartmentRepository(AppDbContext context)
        {
            _context = context;
        }
        public List<Department> GetAllDepartmentOnly()
        {
            return _context.Department.ToList();
        }
        public List<Department> GetAllDepartmentWithEmployee()
        {
            return _context.Department.Include(d=>d.Employees).ToList();
        }
        public async Task<Department> CreateDepartment(Department department)
        {
            await _context.Department.AddAsync(department);
            await _context.SaveChangesAsync();
            return department;
        }
        public async Task<Department> DeleteDepartment(int id)
        {
            var empDel = await _context.Department.FindAsync(id);
            if (empDel == null) return null!;
            _context.Department.Remove(empDel);
            await _context.SaveChangesAsync();
            return empDel;
        }
    }
}
