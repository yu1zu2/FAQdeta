using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FAQdeta.Models;

//データベースコンテキストクラス（FAQdetaContext） を定義しています
namespace FAQdeta.Data
{
    public class FAQdetaContext : DbContext
    {
        public FAQdetaContext (DbContextOptions<FAQdetaContext> options)
            : base(options)
        {
        }

        public DbSet<FAQdeta.Models.Faq> Faq { get; set; } = default!;
    }
}
