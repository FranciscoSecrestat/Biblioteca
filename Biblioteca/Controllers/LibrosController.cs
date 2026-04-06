using Biblioteca.Data;
using Biblioteca.Models;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Controllers
{
    public class LibrosController : Controller
    {
        public IActionResult Index()
        {
            foreach (var libro in InMemoryRepository.Libros)
            {
                libro.Autor = InMemoryRepository.Autores.FirstOrDefault(a => a.Id == libro.AutorId);
                libro.Editorial = InMemoryRepository.Editoriales.FirstOrDefault(e => e.Id == libro.EditorialId);
                libro.Genero = InMemoryRepository.Generos.FirstOrDefault(g => g.Id == libro.GeneroId);
                libro.Ubicacion = InMemoryRepository.Ubicaciones.FirstOrDefault(u => u.Id == libro.UbicacionId);
            }

            return View(InMemoryRepository.Libros);
        }

        public IActionResult Create()
        {
            ViewBag.Autores = InMemoryRepository.Autores;
            ViewBag.Editoriales = InMemoryRepository.Editoriales;
            ViewBag.Generos = InMemoryRepository.Generos;
            ViewBag.Ubicaciones = InMemoryRepository.Ubicaciones;
            return View();
        }

        [HttpPost]
        public IActionResult Create(Libro libro)
        {
            libro.Id = InMemoryRepository.Libros.Max(l => l.Id) + 1;
            InMemoryRepository.Libros.Add(libro);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var libro = InMemoryRepository.Libros.FirstOrDefault(l => l.Id == id);
            if (libro == null) return NotFound();

            ViewBag.Autores = InMemoryRepository.Autores;
            ViewBag.Editoriales = InMemoryRepository.Editoriales;
            ViewBag.Generos = InMemoryRepository.Generos;
            ViewBag.Ubicaciones = InMemoryRepository.Ubicaciones;
            return View(libro);
        }

        [HttpPost]
        public IActionResult Edit(Libro libro)
        {
            var existing = InMemoryRepository.Libros.FirstOrDefault(l => l.Id == libro.Id);
            if (existing == null) return NotFound();
            existing.Titulo = libro.Titulo;
            existing.AutorId = libro.AutorId;
            existing.EditorialId = libro.EditorialId;
            existing.GeneroId = libro.GeneroId;
            existing.UbicacionId = libro.UbicacionId;
            existing.CopiasDisponibles = libro.CopiasDisponibles;
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var libro = InMemoryRepository.Libros.FirstOrDefault(l => l.Id == id);
            if (libro == null) return NotFound();
            return View(libro);
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var libro = InMemoryRepository.Libros.FirstOrDefault(l => l.Id == id);
            if (libro == null) return NotFound();
            InMemoryRepository.Libros.Remove(libro);
            return RedirectToAction(nameof(Index));
        }
    }
}
