using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using P1504_MVCBiblio3_PROG21.Data;
using P1504_MVCBiblio3_PROG21.Models;
using P1504_MVCBiblio3_PROG21.ViewModels;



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

        //********************************************
        //* Função "RequisicoesPorData()"
        //* Verbo POST
        //* - Processamento das Entradas
        //* - Apresentação da Listagem
        //********************************************
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RequisicoesPorData(
            RequisicoesPorDataViewModel vm)
        {
            // 00. Se o modelo não for válido:
            //     Volta a apresentar a View
            if (!ModelState.IsValid)
                return View(vm);

            // 01. Criação da consulta de base.
            var query = _context.Requisicoes.AsQueryable();

            // 02. Aplica filtros de data
            if (vm.Filtro.DataInicio.HasValue)
                query = query.Where(r => r.DataLevantamento
                >= vm.Filtro.DataInicio.Value);

            if (vm.Filtro.DataFim.HasValue)
                query = query.Where(r => r.DataLevantamento
                <= vm.Filtro.DataFim.Value);

            // 03. De acordo com o tipo de consulta, 
            //     SEleciona os campos apropriados.
            switch (vm.Filtro.TipoConsulta?.ToLower())
            {
                case "livros":
                    vm.LivrosL = await query
                        .GroupBy(r => new {
                            r.Livro.IDLivro,
                            r.Livro.Titulo,
                            r.Livro.Autor
                        })
                        .Select(g => new LivroListagemVM
                        {
                            Id = g.Key.IDLivro,
                            Titulo = g.Key.Titulo,
                            Autor = g.Key.Autor,
                            NumLevantamentos = g.Count()
                        })
                        .ToListAsync();
                    break;

                case "leitores":
                    vm.LeitoresL = await query
                        .GroupBy(r => new {
                            r.Leitor.IDLeitor,
                            r.Leitor.Nome,
                            r.Leitor.Email
                        })
                        .Select(g => new LeitorListagemVM
                        {
                            Id = g.Key.IDLeitor,
                            Nome = g.Key.Nome,
                            Email = g.Key.Email,
                            NumLevantamentos = g.Count()
                        })
                        .ToListAsync();
                    break;

                case "Requisicoes":
                    vm.RequisicoesL = await query
                        .Select(r => new RequisicaoListagemVM
                        {
                            IDRequisicao = r.IDRequisicao,
                            DataLevantamento = r.DataLevantamento,
                            DataEntrega = r.DataEntrega,
                            Livro = new LivroListagemVM
                            {
                                Id = r.Livro.IDLivro,
                                Titulo = r.Livro.Titulo
                            },
                            Leitor = new LeitorListagemVM
                            {
                                Id = r.Leitor.IDLeitor,
                                Nome = r.Leitor.Nome
                            }
                        })
                        .ToListAsync();
                    break;

                case "requisicoesdata":
                    if (vm.Filtro.DataInicio.HasValue && vm.Filtro.DataFim.HasValue)
                    {
                        var dataInicio = vm.Filtro.DataInicio.Value.Date;
                        var dataFim = vm.Filtro.DataFim.Value.Date;

                        vm.RequisicoesL = await query
                            .Where(r => r.DataLevantamento >= dataInicio && r.DataLevantamento <= dataFim)
                            .Select(r => new RequisicaoListagemVM
                            {
                                IDRequisicao = r.IDRequisicao,
                                DataLevantamento = r.DataLevantamento,
                                DataEntrega = r.DataEntrega,
                                Livro = new LivroListagemVM
                                {
                                    Id = r.Livro.IDLivro,
                                    Titulo = r.Livro.Titulo
                                },
                                Leitor = new LeitorListagemVM
                                {
                                    Id = r.Leitor.IDLeitor,
                                    Nome = r.Leitor.Nome
                                }
                            })
                            .ToListAsync();
                    }
                    else
                    {
                        ModelState.AddModelError("", "Por favor, selecione um intervalo de datas válido.");
                    }
                    break;


            } // Fim do switch.

            return View(vm);
        }  // Fim da função.
           // Fim da função.
           // GET: Requisicao/Livros
        public IActionResult Livros()
        {
            return View(); // Cria a View correspondente: Views/Requisicao/Livros.cshtml
        }

        // GET: Requisicao/Leitores
        public IActionResult Leitores()
        {
            return View(); // Cria a View correspondente: Views/Requisicao/Leitores.cshtml
        }

        // GET: Requisicao/Requisicoes
        public IActionResult Requisicoes()
        {
            return View(); // Cria a View correspondente: Views/Requisicao/Requisicoes.cshtml
        }

        // GET: Requisicao/RequisicoesPorData
        [HttpGet]
        public IActionResult RequisicoesPorData()
        {
            var vm = new RequisicoesPorDataViewModel();
            return View(vm); // Usa a mesma View do POST
        }




        // 6. Função auxiliar para verificar se uma Requisição existe
        private bool RequisicaoExists(int id)
        {
            return _context.Requisicoes.Any(r => r.IDRequisicao == id);
            
        }
        //fim da classe 
    }
}