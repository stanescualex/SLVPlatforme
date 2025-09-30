using System;
using System.Linq;
using MyApp.Data;    // adaptează namespace-ul la proiectul tău
using MyApp.Models;
using Microsoft.EntityFrameworkCore;

namespace MyApp.Data
{
    public static class DbInitializer
    {
        public static void Initialize(AplicatieContext context)
        {
            // Aplică migrațiile (crează baza dacă nu există)
            context.Database.Migrate();


            // Dacă nu există produse, adaugă datele implicite
            if (!context.Products.Any())
            {
                context.Products.AddRange(
                    new Product { InternLowPrice = "3", InternHighPrice = "3.5",ExternLowPrice = "0,5",ExternHighPrice = "0,6",
                     TextFirst = "Suntem la dispoziția dvs cu program non stop 7 zile din 7, intervenim oriunde si oricand indiferent de situatie sau problema in cel mai scurt timp.",
                     TextSecond = "Deținem flotă de platforme noi si echipamente de ultimă generație, iar personalul nostru este format din cei mai buni profesioniști în domeniu pentru a oferii un serviciu de calitate.",
                     TextThird = "Oferim cel mai scurt timp pentru deplasare pe raza județelor București și Ilfov. Indiferent de oră autoutilitarele noastre sunt pregătite pentru intervenție iar apelul tău la dispecerat este redirecționat imediat către echipa din teren.",
                     Description = "Oferim servicii de tractare auto pe platformă in București, Ilfov și in toata țara. Operăm cu vehicule de tractare performante și înțelegem cât de important este timpul pentru tine.",
                     TelephoneNumber = "+40723 292 648",
                     MailAddress = "tractariautoslv@gmail.com"
                     ,IsActive = true }
                );
                context.SaveChanges();
            }
        }
    }
}