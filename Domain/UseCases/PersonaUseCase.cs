using Domain.DTOs;
using Domain.Entities;
using Domain.Mappers;
using Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.UseCases
{
    /// <summary>
    /// Caso de uso para Personas.
    /// Implementa IPersonaUseCase.
    /// </summary>
    public class PersonaUseCase : IPersonaUseCase
    {
        // Repositorios inyectados
        private readonly IPersonaRepository _personaRepo;
        private readonly IDepartamentoRepository _departamentoRepo;

        /// <summary>
        /// Constructor que recibe los repositorios de Persona y Departamento.
        /// </summary>
        public PersonaUseCase(IPersonaRepository personaRepo, IDepartamentoRepository departamentoRepo)
        {
            _personaRepo = personaRepo;
            _departamentoRepo = departamentoRepo;
        }

        /// <summary>
        /// Devuelve todas las personas.
        /// </summary>
        public List<Persona> GetPersonas()
        {
            return _personaRepo.GetPersonas();
        }

        /// <summary>
        /// Devuelve una persona por Id.
        /// </summary>
        public Persona GetPersona(int id)
        {
            return _personaRepo.GetPersona(id);
        }

        /// <summary>
        /// Añade una persona.
        /// </summary>
        public bool AddPersona(Persona persona)
        {
            return _personaRepo.AddPersona(persona);
        }

        /// <summary>
        /// Actualiza una persona.
        /// </summary>
        public int UpdatePersona(int id, Persona personaModificada)
        {
            return _personaRepo.UpdatePersona(id, personaModificada);
        }

        /// <summary>
        /// Elimina una persona.
        /// </summary>
        public int DeletePersona(int id)
        {
            return _personaRepo.DeletePersona(id);
        }

        /// <summary>
        /// Devuelve un DTO con la persona y el nombre del departamento.
        /// Se construye todo dentro de un único return.
        /// </summary>
        public PersonaWithNombreDeptDto GetPersonaConNombreDept(int id)
        {
            Persona persona = _personaRepo.GetPersona(id);
            return PersonaMapper.ToPersonaWithNombreDeptDto(
                persona, // Obtiene la persona
                _departamentoRepo.GetDepartamento(persona.IdDepartamento).Nombre // Obtiene el nombre del departamento
            );
        }

        /// <summary>
        /// Devuelve un DTO con la persona y el listado completo de departamentos.
        /// Se construye todo dentro de un único return.
        /// </summary>
        public PersonaWithListadoDeptDto GetPersonaConListaDept(int id)
        {
            return PersonaMapper.ToPersonaWithListadoDeptDto(
                _personaRepo.GetPersona(id), // Obtiene la persona
                _departamentoRepo.GetDepartamentos() // Obtiene la lista de departamentos
            );
        }

        public List<PersonaWithNombreDeptDto> GetPersonasConNombreDept()
        {
            var personas = _personaRepo.GetPersonas();
            var departamentos = _departamentoRepo.GetDepartamentos();

            var listaDto = personas.Select(p =>
                PersonaMapper.ToPersonaWithNombreDeptDto(
                    p,
                    departamentos.First(d => d.Id == p.IdDepartamento).Nombre
                )
            ).ToList();

            return listaDto;
        }

    }
}
