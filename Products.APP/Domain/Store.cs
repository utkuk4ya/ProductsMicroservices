using CORE.Domain;
using System.ComponentModel.DataAnnotations;

namespace Products.APP.Domain
{
    public class Store : Record
    {
        [Required, StringLength(200)]
        public string Name { get; set; }

        public bool IsVirtual { get; set; }

        public List<ProductStore> ProductStores { get; set; }
            = new();
    }
}
