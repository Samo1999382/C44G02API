// using ApiDemo.Models;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.AspNetCore.Http;
//
// namespace ApiDemo.Controllers;
//
// [Route("api/[controller]")]
// [ApiController]
//
// public class ProductController : ControllerBase
// {
//     [HttpGet("{id}")]
//     public ActionResult<Product> Get(int id)
//     {
//         return new Product() { Id = id };
//     }
//
//     [HttpGet]
//     public ActionResult<Product> GetAll()
//     {
//         return new Product() {Id = 1};
//     }
//
//     [HttpPost]
//     public ActionResult<Product> AddProduct(Product product)
//     {
//         return new Product() {  Id = product.Id ,  Name = product.Name };
//     } 
//     
//     [HttpPut]
//     public ActionResult<Product> UpdateProduct(Product product)
//     {
//         return new Product();
//     }
//      
//     [HttpDelete]
//     public ActionResult<Product> DelProduct(Product product)
//     {
//         return new Product();
//     }
// }