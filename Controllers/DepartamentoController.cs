using Microsoft.AspNetCore.Mvc;
using RentaDepartamentosWeb.Models;
using RentaDepartamentosWeb.Services;

namespace RentaDepartamentosWeb.Controllers;

public class DepartamentoController : Controller
{
    private readonly IDepartamentoService departamentoService;

    public DepartamentoController(IDepartamentoService departamentoService)
    {
        this.departamentoService = departamentoService;
    }

    public IActionResult Index()
    {
        List<Departamento> departamentos = departamentoService.ObtenerDepartamentos();
        return View(departamentos);
    }

    public IActionResult Details(int id)
    {
    Departamento? departamento = departamentoService.ObtenerDepartamentoPorId(id);

    if (departamento == null)
    {
        return NotFound();
    }

    CargarEstados();

    return View(departamento);
    }

    public IActionResult Create()
    {
        CargarEstados();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Departamento departamento)
    {
        try
        {
            departamentoService.RegistrarDepartamento(departamento);
            TempData["Mensaje"] = "Departamento registrado correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            CargarEstados();
            return View(departamento);
        }
    }

    public IActionResult Edit(int id)
    {
        Departamento? departamento = departamentoService.ObtenerDepartamentoPorId(id);

        if (departamento == null)
        {
            return NotFound();
        }

        CargarEstados();
        return View(departamento);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(Departamento departamento)
    {
        try
        {
            departamentoService.ActualizarDepartamento(departamento);
            TempData["Mensaje"] = "Departamento actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            CargarEstados();
            return View(departamento);
        }
    }

    public IActionResult Delete(int id)
    {
        Departamento? departamento = departamentoService.ObtenerDepartamentoPorId(id);

        if (departamento == null)
        {
            return NotFound();
        }

        return View(departamento);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [ActionName("Delete")]
    public IActionResult DeleteConfirmed(int id)
    {
        try
        {
            departamentoService.EliminarDepartamento(id);
            TempData["Mensaje"] = "Departamento eliminado correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (ArgumentException ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    public IActionResult Disponibles()
    {
        List<Departamento> departamentos = departamentoService.ObtenerDepartamentosDisponibles();
        return View(departamentos);
    }

    public IActionResult Buscar(
        string? ciudad,
        string? colonia,
        string? estado,
        decimal? precioMinimo,
        decimal? precioMaximo
    )
    {
        try
        {
            List<Departamento> departamentos = departamentoService.BuscarDepartamentos(
                ciudad,
                colonia,
                estado,
                precioMinimo,
                precioMaximo
            );

            ViewBag.Ciudad = ciudad;
            ViewBag.Colonia = colonia;
            ViewBag.EstadoSeleccionado = estado;
            ViewBag.PrecioMinimo = precioMinimo;
            ViewBag.PrecioMaximo = precioMaximo;

            CargarEstados();

            return View(departamentos);
        }
        catch (ArgumentException ex)
        {
            TempData["Error"] = ex.Message;
            CargarEstados();
            return View(new List<Departamento>());
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CambiarEstado(
        int id,
        string estado,
        string? arrendatario,
        DateTime? fechaInicioRenta
    )
    {
        try
        {
            departamentoService.CambiarEstado(id, estado, arrendatario, fechaInicioRenta);
            TempData["Mensaje"] = "Estado actualizado correctamente.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (ArgumentException ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    private void CargarEstados()
    {
        ViewBag.Estados = departamentoService.ObtenerEstadosPermitidos();
    }
}