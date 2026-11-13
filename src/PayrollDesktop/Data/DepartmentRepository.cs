using System.Collections.Generic;
using System.Data;
using PayrollDesktop.Models;

namespace PayrollDesktop.Data
{
    public class DepartmentRepository
    {
        public List<Department> GetAll()
        {
            var list = new List<Department>();
            using (var cn = Database.Open())
            using (var cmd = Database.Command(cn, "SELECT Id, Name, Code, Description FROM Departments ORDER BY Name"))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    list.Add(new Department
                    {
                        Id = r.GetInt("Id"),
                        Name = r.GetString("Name"),
                        Code = r.GetString("Code"),
                        Description = r.GetString("Description")
                    });
                }
            }
            return list;
        }

        public DataTable GetListWithHeadcount()
        {
            using (var cn = Database.Open())
            {
                return Database.Query(cn, @"
SELECT d.Id, d.Code, d.Name, d.Description,
       (SELECT COUNT(*) FROM Employees e WHERE e.DepartmentId = d.Id AND e.IsActive = 1) AS [Active employees]
FROM Departments d ORDER BY d.Name");
            }
        }

        public bool NameExists(string name, int? excludeId)
        {
            using (var cn = Database.Open())
            {
                return Database.Scalar<int>(cn,
                    "SELECT COUNT(*) FROM Departments WHERE Name = @n COLLATE NOCASE AND (@id IS NULL OR Id <> @id)",
                    "@n", name.Trim(), "@id", excludeId) > 0;
            }
        }

        public void Save(Department d, string user)
        {
            using (var cn = Database.Open())
            {
                if (d.Id == 0)
                {
                    d.Id = (int)Database.InsertAndGetId(cn, "INSERT INTO Departments (Name, Code, Description) VALUES (@n, @c, @d)",
                        "@n", d.Name, "@c", d.Code, "@d", d.Description);
                    AuditRepository.Write(cn, user, "Create", "Department", d.Id, d.Name);
                }
                else
                {
                    Database.Execute(cn, "UPDATE Departments SET Name = @n, Code = @c, Description = @d WHERE Id = @id",
                        "@n", d.Name, "@c", d.Code, "@d", d.Description, "@id", d.Id);
                    AuditRepository.Write(cn, user, "Update", "Department", d.Id, d.Name);
                }
            }
        }

        /// <summary>Deletes a department. Returns an error message when it is still in use.</summary>
        public string Delete(int id, string user)
        {
            using (var cn = Database.Open())
            {
                var active = Database.Scalar<int>(cn, "SELECT COUNT(*) FROM Employees WHERE DepartmentId = @id AND IsActive = 1", "@id", id);
                if (active > 0)
                    return string.Format("This department has {0} active employee(s) and cannot be deleted.", active);

                var any = Database.Scalar<int>(cn, "SELECT COUNT(*) FROM Employees WHERE DepartmentId = @id", "@id", id);
                if (any > 0)
                    return "This department still has former employees on record and cannot be deleted.";

                Database.Execute(cn, "DELETE FROM Departments WHERE Id = @id", "@id", id);
                AuditRepository.Write(cn, user, "Delete", "Department", id, null);
                return null;
            }
        }
    }
}
