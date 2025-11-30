using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTOs
{
 public class PersonaWithListadoDeptDto
    {
        // Propiedades solo de lectura
        public Persona Persona { get; set; }
        public List<Departamento> ListadoDepartamentos { get; set; }

        // Constructor vacío opcional
        public PersonaWithListadoDeptDto() { }

        // Constructor que recibe los datos ya preparados
        public PersonaWithListadoDeptDto(Persona persona, List<Departamento> listadoDepartamentos)
        {
            Persona = persona;
            ListadoDepartamentos = listadoDepartamentos;
        }
    }
}
