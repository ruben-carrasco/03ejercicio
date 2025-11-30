using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTOs
{
    public class PersonaWithNombreDeptDto
    {
        // Propiedades solo de lectura
        public Persona Persona { get; set; }
        public string NombreDepartamento { get; }

        // Constructor vacío opcional
        public PersonaWithNombreDeptDto() { }

        // Constructor que recibe los datos ya preparados
        public PersonaWithNombreDeptDto(Persona persona, string nombreDepartamento)
        {
            Persona = persona;
            NombreDepartamento = nombreDepartamento;
        }
    }
}
