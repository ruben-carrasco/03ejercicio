using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Persona
    {
        // Atributos privados
        private int _id;
        private string _nombre;
        private string _apellidos;
        private DateOnly _fechaNacimiento;
        private string _telefono;
        private string _direccion;
        private string _foto;
        private int _idDepartamento;

        // Constructores
        public Persona() { }

        public Persona(int id, string nombre, string apellidos, DateOnly fechaNacimiento,
                       string telefono, string direccion, string foto, int idDepartamento)
        {
            _id = id;
            _nombre = nombre;
            _apellidos = apellidos;
            _fechaNacimiento = fechaNacimiento;
            _telefono = telefono;
            _direccion = direccion;
            _foto = foto;
            _idDepartamento = idDepartamento;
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

        public string Apellidos
        {
            get { return _apellidos; }
            set { _apellidos = value; }
        }

        public DateOnly FechaNacimiento
        {
            get { return _fechaNacimiento; }
            set { _fechaNacimiento = value; }
        }

        public string Telefono
        {
            get { return _telefono; }
            set { _telefono = value; }
        }

        public string Direccion
        {
            get { return _direccion; }
            set { _direccion = value; }
        }

        public string Foto
        {
            get { return _foto; }
            set { _foto = value; }
        }

        public int IdDepartamento
        {
            get { return _idDepartamento; }
            set { _idDepartamento = value; }
        }
    }

}
