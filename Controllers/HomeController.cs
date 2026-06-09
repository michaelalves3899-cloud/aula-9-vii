using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace CatalogoUninove.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            // Lista com os 5 nomes de produtos (Passo 2 do slide)
            List<string> nomesProdutos = new List<string>
            {
                "Notebook Gamer",
                "Mouse Sem Fio",
                "Teclado Mecânico",
                "Monitor UltraWide",
                "Suporte Articulado"
            };

            // Lista com os preços correspondentes (Passo 3 do slide)
            List<double> precosProdutos = new List<double>
            {
                4500.00,
                89.90,  // Menor que R$ 100 -> vai ficar verde
                250.00,
                1200.00,
                75.50   // Menor que R$ 100 -> vai ficar verde
            };

            // Passando as listas para a View (Passo 4 do slide)
            ViewBag.Nomes = nomesProdutos;
            ViewBag.Precos = precosProdutos;

            return View();
        }
    }
}