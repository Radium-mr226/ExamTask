namespace ExamTask.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Products
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Products()
        {
            OrderItems = new HashSet<OrderItems>();
            StockItems = new HashSet<StockItems>();
        }

        public int Id { get; set; }

        public int CategoryId { get; set; }

        public int PurposeId { get; set; }

        [StringLength(50)]
        public string Image { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        public int ManufacturerId { get; set; }

        [Required]
        [StringLength(100)]
        public string Description { get; set; }

        public int Price { get; set; }

        public virtual Categories Categories { get; set; }

        public virtual Manufacturers Manufacturers { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<OrderItems> OrderItems { get; set; }

        public virtual Purposes Purposes { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<StockItems> StockItems { get; set; }
    }
}
