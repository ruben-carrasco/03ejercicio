using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repositories
{
    public interface IPersonaRepository
    {
        List<Persona> GetPersonas();
        Persona GetPersona(int id);
        bool AddPersona(Persona persona);
        int UpdatePersona(int id, Persona personaModificada);
        int DeletePersona(int id);
    }
}
