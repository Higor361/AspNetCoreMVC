using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using P1504_MVCBiblio3_PROG21.Data;
using P1504_MVCBiblio3_PROG21.Models;

namespace P1504_MVCBiblio3_PROG21.Controllers
{
    public class RequisicaoController : Controller
    {
        private readonly P1504_MVCBiblio3_PROG21Context _context;

        public RequisicaoController(P1504_MVCBiblio3_PROG21Context context)
        {
            _context = context;
        }

        // 1.1 Função "Index"
        public async Task<IActionResult> Index()
        {
            var lista = _context.Requisicoes
                .Include(r => r.Leitor)
                .Include(r => r.Livro)
                .OrderBy(r => r.IDRequisicao);

            return View(await lista.ToListAsync());
        }

        // 1.2 Função "Details"
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var requisicao = await _context.Requisicoes
                .Include(r => r.Leitor)
                .Include(r => r.Livro)
                .FirstOrDefaultAsync(m => m.IDRequisicao == id);

            if (requisicao == null) return NotFound();

            return View(requisicao);
        }

        // 2.1 Função "Create"
        public IActionResult Create()
        {
            PopularDropdowns();
            return View();
        }

        // 2.2 Função "Create" (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IDRequisicao,IDLivro,IDLeitor,DataLevantamento,DataEntrega")] Requisicao requisicao)
        {
            if (ModelState.IsValid)
            {
                _context.Add(requisicao);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            PopularDropdowns(requisicao.IDLivro, requisicao.IDLeitor);
            return View(requisicao);
        }

        // 2.3 Função "Edit"
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var requisicao = await _context.Requisicoes.FindAsync(id);
            if (requisicao == null) return NotFound();

            PopularDropdowns(requisicao.IDLivro, requisicao.IDLeitor);
            return View(requisicao);
        }

        // 2.4 Função "Edit" (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IDRequisicao,IDLivro,IDLeitor,DataLevantamento,DataEntrega")] Requisicao requisicao)
        {
            if (id != requisicao.IDRequisicao) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(requisicao);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RequisicaoExists(requisicao.IDRequisicao))

                        return NotFound();
                    else
                        throw;
                }

                return RedirectToAction(nameof(Index));
            }

            PopularDropdowns(requisicao.IDLivro, requisicao.IDLeitor);
            return View(requisicao);
        }

        // 2.5 Função "Delete"
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var requisicao = await _context.Requisicoes
                .Include(r => r.Leitor)
                .Include(r => r.Livro)
                .FirstOrDefaultAsync(m => m.IDRequisicao == id);

            if (requisicao == null) return NotFound();

            return View(requisicao);
        }

        // 2.6 Função "Delete" (POST)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var requisicao = await _context.Requisicoes.FindAsync(id);
            if (requisicao != null)
            {
                _context.Requisicoes.Remove(requisicao);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // 3. Função auxiliar para popular dropdowns
        private void PopularDropdowns(int? selectedLivroId = null, int? selectedLeitorId = null)
        {
            var livros = _context.Livros
                .Select(x => new
                {
                    IDLivro = x.IDLivro,
                    Dados = $"{x.IDLivro} -- {x.Titulo}"
                }).ToList();

            var leitores = _context.Leitores
                .Select(x => new
                {
                    IDLeitor = x.IDLeitor,
                    Dados = $"{x.IDLeitor} -- {x.Nome}, {x.Tel}"
                }).ToList();

            ViewBag.LivroInfo = new SelectList(livros, "IDLivro", "Dados", selectedLivroId);
            ViewBag.LeitorInfo = new SelectList(leitores, "IDLeitor", "Dados", selectedLeitorId);
        }

        // 4. Função auxiliar para verificar existência


        public IActionResult RequisicoesPorData()
        {
            // Cria um objeto do modelo
            var vm = new RequisicaoFiltroViewModel();
            return View(vm);
        } // Fim da função.
          //********************************************
          //* Função "RequisicoesPorData()"
          //* Verbo POST
          //* - Processamento das Entradas
          //* - Apresentação da Listagem
          //********************************************
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RequisicoesPorData(
                                  RequisicaoFiltroViewModel vm)
        {
            // 01. Se o modelo não for válido:
            //     Volta a apresentar a View
            if (!ModelState.IsValid)
                return View(vm);

            // 02. Se o modelo for válido:
            //     Cria uma consulta, a partir 
            //     da tabela dinâmica "Requisicao"
            //     Incluindo as ligações às 
            //     dinâmicas "Livro" e "Leitor". 
            var query = _context.Requisicoes
                .Include(r => r.Livro)
                .Include(r => r.Leitor)
                .AsQueryable();

            // 03. Se o modelo for válido:
            //     Impõe as condições à consulta:
            if (vm.DataInicio.HasValue)
                query = query.Where(r => r.DataLevantamento
                                         >= vm.DataInicio.Value);
            if (vm.DataFim.HasValue)
                query = query.Where(r => r.DataLevantamento
                                         <= vm.DataFim.Value);

            // 04. Se o modelo for válido:
            //     Apresenta a consulta, ordenada por data de Levantamento
            // como lista
            vm.Resultados = await query.OrderBy(r => r.DataLevantamento).ToListAsync();
            return View(vm);
        } // Fim da função.
    
    // 6. Função auxiliar para verificar se uma Requisição existe
private bool RequisicaoExists(int id)
        {
            return _context.Requisicoes.Any(r => r.IDRequisicao == id);
        }
        //fim da classe 
    }
}