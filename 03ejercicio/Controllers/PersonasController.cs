using Domain.DTOs;
using Domain.Entities;
using Domain.UseCases;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace UI.Controllers
{
    /// <summary>
    /// Controlador para gestionar Personas.
    /// Todo se obtiene a través de los UseCases, incluyendo DTOs.
    /// </summary>
    public class PersonasController : Controller
    {
        // Casos de uso inyectados
        private readonly IPersonaUseCase _personaUC;
        private readonly IDepartamentoUseCase _deptoUC;

        /// <summary>
        /// Constructor con inyección de dependencias
        /// </summary>
        public PersonasController(IPersonaUseCase personaUC, IDepartamentoUseCase deptoUC)
        {
            _personaUC = personaUC;
            _deptoUC = deptoUC;
        }

        /// <summary>
        /// Listado de todas las personas con nombre de departamento
        /// </summary>
        public IActionResult Index()
        {
            List<PersonaWithNombreDeptDto> personasWithNombreDept = _personaUC.GetPersonasConNombreDept();
            return View(personasWithNombreDept);
        }

        /// <summary>
        /// Detalles de una persona específica con nombre de departamento
        /// </summary>
        public IActionResult Details(int id)
        {
            PersonaWithNombreDeptDto personaDto = _personaUC.GetPersonaConNombreDept(id);
            return View(personaDto);
        }

        /// <summary>
        /// Mostrar formulario para crear una nueva persona con listado de departamentos
        /// </summary>
        public IActionResult Create()
        {
            PersonaWithListadoDeptDto dto = _personaUC.GetPersonaConListaDept(0); // 0 porque es nueva persona
            return View(dto);
        }

        /// <summary>
        /// Procesar POST para crear nueva persona
        [HttpPost]
        public IActionResult Create(PersonaWithListadoDeptDto dto)
        {
            // Intentamos agregar la persona
            bool exito = _personaUC.AddPersona(dto.Persona);

            if (exito)
            {
                // Si se agregó bien → volvemos al listado
                return RedirectToAction("Index");
            }

            // Si falló, recargamos el listado de departamentos
            dto.ListadoDepartamentos = _deptoUC.GetDepartamentos();

            // Y devolvemos la vista con un mensaje muy simple
            ViewBag.Error = "No se pudo crear la persona.";
            return View(dto);
        }


        /// <summary>
        /// Mostrar formulario para editar una persona existente con listado de departamentos
        /// </summary>
        public IActionResult Edit(int id)
        {
            var dto = _personaUC.GetPersonaConListaDept(id);
            return View(dto);
        }

        /// <summary>
        /// Procesar POST para actualizar persona
        /// </summary>
        [HttpPost]
        public IActionResult Edit(PersonaWithListadoDeptDto dto)
        {
            // Siempre recargamos el listado de departamentos para el <select>
            dto.ListadoDepartamentos = _deptoUC.GetDepartamentos();

            // Intentamos actualizar la persona usando el UseCase
            int filasAfectadas = _personaUC.UpdatePersona(dto.Persona.Id, dto.Persona);

            if (filasAfectadas > 0)
            {
                // Si se actualizó correctamente, redirigimos al Index
                return RedirectToAction("Index");
            }
            else
            {
                // Si no se pudo actualizar, mostramos un mensaje de error
                ViewData["Error"] = "No se pudo actualizar la persona. Verifique los datos.";
                return View(dto);
            }
        }

        /// <summary>
        /// Confirmar eliminación de una persona
        /// </summary>
        public IActionResult Delete(int id)
        {
            var personaDto = _personaUC.GetPersonaConNombreDept(id);
            return View(personaDto);
        }

        /// <summary>
        /// Procesar POST para eliminar persona
        /// </summary>
        [HttpPost, ActionName("Delete")]
        public IActionResult ConfirmDelete(int id)
        {
            _personaUC.DeletePersona(id);
            return RedirectToAction("Index");
        }
    }
}
