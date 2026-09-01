using EmployeeEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeDAL
{
    public class EmployeeDAO
    {
        public static List<Employee> empList = null;
        public EmployeeDAO()
        {
            if (empList == null)
            {
                empList = new List<Employee>()
                {
                    new Employee(){Eid=1,Ename="Alok",Bsal=2500, Dept="Production"},
                    new Employee(){Eid=2,Ename="Sahil",Bsal=3000, Dept="HR"}
                };
            }
        }

        public List<Employee> ShowAllEmployees()
        {
            
            return empList;
        }


        public List<Employee> SearchEmployeesByName(string name)
        {
            List<Employee> tempList = null;
            foreach(var item in empList)
            {
                if (item.Ename == name)
                {
                    if (tempList == null)
                    {
                        tempList = new List<Employee>();
                    }
                    tempList.Add(item);
                }
            }

            return tempList;
        }


        public List<Employee> SearchEmployeeByDepartment(string name)
        {
            
            return empList;
        }

        public Employee SearchEmployeeByID(int empID)
        {
            Employee empObj = null;
            empObj = empList.Find(e => e.Eid == e.empId);
            return empObj;
        }

        public bool AddEmployee(Employee employee)
        {
            bool flag = false;
            if (employee != null)
            {
                empList.Add(employee);
                flag = true;

            }
            flag = false;


        }
        public bool DropEmployee(int empId)
        {
            bool flag = false;
            Employee objToDelete = new Employee();
            if (empId)
            {
                objToDelete = empList.Find(e => e.Eid == empId);
                if (objToDelete != null)
                {
                    empList.Remove(objToDelete);
                    flag = true;
                }
                else
                {
                    flag = false;
                }
            }
        }

    }
}
