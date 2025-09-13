using ClaseCassandraAPI.Models;
using ClaseCassandraAPI.Services;
using Microsoft.AspNetCore.Mvc;
using FluentValidation;
using FluentValidation.Results;
using ClaseCassandraAPI.Validations;


namespace ClaseCassandraAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductAPIController : ControllerBase
    {
        private readonly CassandraService _cassandraService;
        private IValidator<Product> _productValidator;

        public ProductAPIController(
            CassandraService cassandraService,
            IValidator<Product> productValidator
            )
        {
            _cassandraService = cassandraService;
            _productValidator = productValidator;
        }


        // GET: api/products
        [HttpGet]
        public IActionResult Get() => Ok(_cassandraService.GetAllProducts());
        

        // GET api/products/{id}
        [HttpGet("{id}")]
        public IActionResult GetProductById(Guid id)
        {
            var product = _cassandraService.GetProductById(id);

            if (product == null)
                return NotFound();
            return Ok(product);
            
        }

        // POST api/products
        [HttpPost]
        public IActionResult Post([FromBody] Product product) 
        {
            ValidationResult validationResult = _productValidator.Validate(product);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.ErrorMessagesToArray();

                return UnprocessableEntity(errors);
            }
            product.Id = Guid.NewGuid();
            _cassandraService.AddProduct(product);

            return CreatedAtAction(nameof(Get), new { id = product.Id }, product);
        }

        // PUT api/products/{id}
        [HttpPut("{id}")]
        public IActionResult Put(Guid id, [FromBody] Product updatedProduct) 
        {
                var existingProduct = _cassandraService.GetProductById(id);

                if(existingProduct == null)
                    return NotFound();
                updatedProduct.Id = existingProduct.Id;
                _cassandraService.AddProduct(updatedProduct);

                return Ok(updatedProduct);
        }

        // DELETE api/products/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id) 
        {
            var existingProduct = _cassandraService.GetProductById(id);

            if (existingProduct == null)
                return NotFound();
            
            _cassandraService.DeleteProduct(id);

            return NoContent();
        }
    }
}
