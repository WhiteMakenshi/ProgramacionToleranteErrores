namespace ProductRepository_Exception
{
    public class ProductRepository
    {
        private List<Product> _products = new List<Product>()
        {
            new Product(1, "Laptop"),
            new Product(2, "Smartphone"),
            new Product(3, "Tablet")
        };

        public Product GetProductById(int id)
        {
            if (id <= 0)
            {
                throw new KeyNotFoundException("El ID del producto debe ser un entero positivo.");
            }

            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                throw new KeyNotFoundException("Producto no existente.");
            }
            return product;
        }
    }

    public record Product(int Id, string name);
}
