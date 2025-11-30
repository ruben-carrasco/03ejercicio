using Domain.DTOs;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Mappers
{
    public static class PersonaMapper
    {
        // Convierte una Persona y el nombre del departamento a DTO
        public static PersonaWithNombreDeptDto ToPersonaWithNombreDeptDto(Persona persona, string nombreDepartamento)
        {
            return new PersonaWithNombreDeptDto(persona, nombreDepartamento);
        }

        // Convierte una Persona y un listado de departamentos a DTO
        public static PersonaWithListadoDeptDto ToPersonaWithListadoDeptDto(Persona persona, List<Departamento> listadoDepartamentos)
        {
            return new PersonaWithListadoDeptDto(persona, listadoDepartamentos);
        }
    }
}
