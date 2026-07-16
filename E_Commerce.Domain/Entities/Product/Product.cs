using E_Commerce.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Entities.Product
{
    public class Product:BaseEntity<int>
    {
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string PictureUrl{ get; set; } = default!;
        public decimal Price { get; set; }

        public int BrandId { get; set; }
        public ProductBrand Brand{ get; set; } = default!;

        public int TypeID { get; set; }
        public ProductType Type { get; set; } = default!;
    }
}
