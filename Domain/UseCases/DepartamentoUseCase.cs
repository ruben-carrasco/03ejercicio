using Domain.Entities;
using Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.UseCases
{
    /// <summary>
    /// Caso de uso para Departamentos.
    /// Implementa la interfaz IDepartamentoUseCase.
    /// </summary>
    public class DepartamentoUseCase : IDepartamentoUseCase
    {
        // Repositorio de departamentos inyectado
        private readonly IDepartamentoRepository _repo;

        /// <summary>
        /// Constructor que recibe el repositorio.
        /// </summary>
        public DepartamentoUseCase(IDepartamentoRepository repo)
        {
            _repo = repo;
        }

        /// <summary>
        /// Devuelve todos los departamentos.
        /// </summary>
        public List<Departamento> GetDepartamentos()
        {
            return _repo.GetDepartamentos();
        }

        /// <summary>
        /// Devuelve un departamento por su Id.
        /// </summary>
        public Departamento GetDepartamento(int id)
        {
            return _repo.GetDepartamento(id);
        }

        /// <summary>
        /// Añade un departamento.
        /// </summary>
        public bool AddDepartamento(Departamento dept)
        {
            return _repo.AddDepartamento(dept);
        }

        /// <summary>
        /// Actualiza un departamento.
        /// </summary>
        public int UpdateDepartamento(int id, Departamento deptModificado)
        {
            return _repo.UpdateDepartamento(id, deptModificado);
        }

        /// <summary>
        /// Elimina un departamento.
        /// </summary>
        public int DeleteDepartamento(int id)
        {
            return _repo.DeleteDepartamento(id);
        }
    }
}
