using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.UseCases
{
    public interface IDepartamentoUseCase
    {
        List<Departamento> GetDepartamentos();
        Departamento GetDepartamento(int id);
        bool AddDepartamento(Departamento dept);
        int UpdateDepartamento(int id, Departamento deptModificado);
        int DeleteDepartamento(int id);
    }
}
