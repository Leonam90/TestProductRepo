using Eurotherm.SecMan.BL;
using Eurotherm.SecMan.Model.Common.Constants;
using Eurotherm.SecMan.Model.DTOs.Common;
using Eurotherm.SecMan.Model.DTOs.ProductDtos;
using Eurotherm.UserAccessManagement.Handler;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Eurotherm.UserAccessManagement.Controllers
{
    [Route("products")]
    [ApiController]
    [ProducesResponseType(typeof(BadRequest), 400)]
    public class ProductController : ControllerBase
    {
        private readonly IProductBl _productBl;
        private readonly IMediator _mediator;

        public ProductController(IProductBl productBl, IMediator mediator)
        {
            _productBl = productBl;
            _mediator = mediator;
        }


        [HttpPost]
        [ProducesResponseType(typeof(ProductDto), 201)]
        [ProducesResponseType(typeof(Conflict), 409)]
        public async Task<IActionResult> AddProduct(AddProductDto model)
        {
            await _mediator.Send(new InfoLogCommand
            {
                Message = "AddProduct method called with request: {@Request}",
                Properties = new object[] { model }
            });

            ServiceResponse<ProductDto> res = await _productBl.AddProduct(model);

            if (res.StatusCode == HttpStatusCode.Conflict)
                return Conflict(new Conflict(ResponseConstants.Conflict, HttpStatusCode.Conflict, res.Message));

            await _mediator.Send(new InfoLogCommand
            {
                Message = "AddProduct method response: {@Response}",
                Properties = new object[] { res.Data! }
            });

            return Created(nameof(AddProduct), new object());
        }



        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ProductDto), 200)]
        [ProducesResponseType(typeof(Conflict), 409)]
        public async Task<IActionResult> UpdateProduct(UpdateProductDto model, ulong id)
        {
            await _mediator.Send(new InfoLogCommand
            {
                Message = "UpdateProduct method request: {@Request}",
                Properties = new object[] { model, id }
            });

            var res = await _productBl.UpdateProduct(model, id);


            await _mediator.Send(new InfoLogCommand
            {
                Message = "UpdateProduct method response: {@Response}",
                Properties = new object[] { res.Data! }
            });

            if (res.StatusCode == HttpStatusCode.Conflict)
                return Conflict(new Conflict(ResponseConstants.Conflict, HttpStatusCode.Conflict, res.Message));

            return Ok(res.Data);
        }



        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        public async Task<IActionResult> DeleteProduct(ulong id)
        {
            await _mediator.Send(new InfoLogCommand
            {
                Message = "DeleteProduct method request: {@Request}",
                Properties = new object[] { id }
            });
            var res = await _productBl.DeleteProduct(id);
            await _mediator.Send(new InfoLogCommand
            {
                Message = "DeleteProduct method response: {@Response}",
                Properties = new object[] { res }
            });
            if (res.StatusCode == HttpStatusCode.NotFound)
                return NotFound(new NotFound(ResponseConstants.NotFound, res.Message));
            return NoContent();
        }


        [HttpGet]
        [ProducesResponseType(typeof(ProductDto), 200)]
        public async Task<IActionResult> GetProducts([FromQuery] ProductsFilterDto model)
        {
            var products = await _productBl.GetAllProducts(model);
            Response.Headers.Append(ResponseHeaders.TotalCount, (products?.TotalCount ?? 0).ToString());
            return Ok(products?.Data);
        }


        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ProductDto), 200)]
        [ProducesResponseType(typeof(NotFound), 404)]
        public async Task<IActionResult> GetProductById(ulong id)
        {
            ServiceResponse<ProductDto> res = await _productBl.GetProductById(id);
            if (res.StatusCode == HttpStatusCode.NotFound)
                return NotFound(new NotFound(ResponseConstants.NotFound, res.Message));
            return Ok(res.Data);
        }
    }
}

