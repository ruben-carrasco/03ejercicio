using Domain.Entities;
using Domain.UseCases;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace UI.Controllers
{
    /// <summary>
    /// Controlador para gestionar Departamentos.
    /// Todo se obtiene a través del UseCase.
    /// </summary>
    public class DepartamentosController : Controller
    {
        // Caso de uso inyectado
        private readonly IDepartamentoUseCase _deptoUC;

        /// <summary>
        /// Constructor con inyección de dependencias
        /// </summary>
        public DepartamentosController(IDepartamentoUseCase deptoUC)
        {
            _deptoUC = deptoUC;
        }

        /// <summary>
        /// Listado de todos los departamentos
        /// </summary>
        public IActionResult Index()
        {
            List<Departamento> departamentos = _deptoUC.GetDepartamentos();
            return View(departamentos);
        }

        /// <summary>
        /// Detalles de un departamento específico
        /// </summary>
        public IActionResult Details(int id)
        {
            Departamento dept = _deptoUC.GetDepartamento(id);
            if (dept == null)
                return NotFound(); // evita null en la vista
            return View(dept);
        }


        /// <summary>
        /// Mostrar formulario para crear un nuevo departamento
        /// </summary>
        public IActionResult Create()
        {
            return View();
        }

        /// <summary>
        /// Procesar POST para crear un departamento
        /// </summary>
        [HttpPost]
        public IActionResult Create(Departamento depto)
        {
            bool exito = _deptoUC.AddDepartamento(depto);
            if (exito)
            {
                return RedirectToAction("Index");
            }

            ViewBag.Error = "No se pudo crear el departamento.";
            return View(depto);
        }

        /// <summary>
        /// Mostrar formulario para editar un departamento existente
        /// </summary>
        public IActionResult Edit(int id)
        {
            Departamento depto = _deptoUC.GetDepartamento(id);
            return View(depto);
        }

        /// <summary>
        /// Procesar POST para actualizar departamento
        /// </summary>
        [HttpPost]
        public IActionResult Edit(Departamento depto)
        {
            int filasAfectadas = _deptoUC.UpdateDepartamento(depto.Id, depto);

            if (filasAfectadas > 0)
            {
                return RedirectToAction("Index");
            }

            ViewBag.Error = "No se pudo actualizar el departamento.";
            return View(depto);
        }

        /// <summary>
        /// Confirmar eliminación de un departamento
        /// </summary>
        public IActionResult Delete(int id)
        {
            Departamento depto = _deptoUC.GetDepartamento(id);
            return View(depto);
        }

        /// <summary>
        /// Procesar POST para eliminar departamento
        /// </summary>
        [HttpPost, ActionName("Delete")]
        public IActionResult ConfirmDelete(int id)
        {
            _deptoUC.DeleteDepartamento(id);
            return RedirectToAction("Index");
        }
    }
}
