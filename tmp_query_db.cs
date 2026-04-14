using Microsoft.EntityFrameworkCore;
using FacturacionDGII.Infrastructure.Data;
using System;
using System.Linq;

namespace Temp
{
    class Program
    {
        static void Main(string[] args)
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=FacturacionDGII;Trusted_Connection=True;MultipleActiveResultSets=true")
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                var groups = context.EcfDocuments
                    .GroupBy(d => new { d.Status, d.TipoEcf })
                    .Select(g => new { g.Key.Status, g.Key.TipoEcf, Count = g.Count() })
                    .ToList();

                foreach (var g in groups)
                {
                    Console.WriteLine($"{g.Status} | {g.TipoEcf} | {g.Count}");
                }
            }
        }
    }
}
