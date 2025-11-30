using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repositories
{
    public interface IDepartamentoRepository
    {
        List<Departamento> GetDepartamentos();
        Departamento GetDepartamento(int id);
        bool AddDepartamento(Departamento departamento);
        int UpdateDepartamento(int id, Departamento deptModificado);
        int DeleteDepartamento(int id);
    }

}
