using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace PR4.ModelEF
{
    public partial class ModelDB : DbContext
    {
        public ModelDB()
            : base("name=Model1")
        {
        }

        public virtual DbSet<Motorbike> Table_Motorbike { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
        }
    }
}
