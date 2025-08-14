using System.Collections.Generic;
using System.Web.Http;
using BLL;
using DAL;

namespace WorkersAPI.controllers
{
    public class EmployeesController : ApiController
    {
        public IEnumerable<Employee> Get(string q = "")
        {
            return EmployeeDAL.GetAll(q);
        }
        public Employee Get(int id)
        {
            return EmployeeDAL.GetByID(id);
        }

        public Employee Post([FromBody] Employee e)
        {
            int newId = EmployeeDAL.Insert(e);
            return EmployeeDAL.GetByID(newId);
        }

        public Employee Put(int id, [FromBody] Employee e)
        {
            e.Eid = id;
            EmployeeDAL.Update(e);
            return EmployeeDAL.GetByID(id);
        }

        public int Delete(int id)
        {
            EmployeeDAL.Delete(id);
            return 0;
        }
    }
}
