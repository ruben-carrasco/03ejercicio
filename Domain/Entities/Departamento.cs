using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Departamento
    {
        // Atributos privados
        private int _id;
        private string _nombre;

        // Constructores
        public Departamento() { }

        public Departamento(int id, string nombre)
        {
            _id = id;
            _nombre = nombre;
        }

        // Propiedades públicas
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public string Nombre
        {
            get { return _nombre; }
            set { _nombre = value; }
        }
    }

}
