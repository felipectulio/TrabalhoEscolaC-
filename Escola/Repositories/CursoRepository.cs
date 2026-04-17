using Escola.Models;
using Escola.Data;
using System.Collections.Generic;
using System.Linq;

namespace Escola.Repositories
{
    public class CursoRepository
    {
        private readonly AppDbContext _context = new AppDbContext();
        public void Inserir(Curso c) { _context.Cursos.Add(c); _context.SaveChanges(); }
        public List<Curso> ListarFiltrado(int cargaMinima)
        {
            return _context.Cursos
                .Where(c => c.CargaHoraria >= cargaMinima)
                .OrderBy(c => c.Nome)
                .ToList();
        }
    }
}