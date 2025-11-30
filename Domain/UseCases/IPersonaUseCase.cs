using Domain.DTOs;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.UseCases
{
    public interface IPersonaUseCase
    {
        List<Persona> GetPersonas();
        Persona GetPersona(int id);
        bool AddPersona(Persona persona);
        int UpdatePersona(int id, Persona personaModificada);
        int DeletePersona(int id);

        // Métodos que devuelven DTOs
        PersonaWithNombreDeptDto GetPersonaConNombreDept(int id);
        PersonaWithListadoDeptDto GetPersonaConListaDept(int id);
        List<PersonaWithNombreDeptDto> GetPersonasConNombreDept();
    }
}
