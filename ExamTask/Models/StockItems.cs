namespace ExamTask.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class StockItems
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public int SizeId { get; set; }

        public int AvailableQuantity { get; set; }

        public virtual Products Products { get; set; }

        public virtual Sizes Sizes { get; set; }
    }
}
