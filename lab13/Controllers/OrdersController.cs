using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using lab13.Models;
using lab13.DTOs;
using lab13.Repositories;

namespace lab13.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly OrderRepository _repository;
        private readonly IMapper _mapper;

        public OrdersController(OrderRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var orders = _repository.GetAll();
            var dtos = _mapper.Map<List<OrderDto>>(orders);

            return Ok(dtos);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var order = _repository.GetById(id);

            if (order == null)
                return NotFound();

            return Ok(_mapper.Map<OrderDto>(order));
        }

        [HttpPost]
        public IActionResult Create(OrderDto dto)
        {
            var order = _mapper.Map<Order>(dto);

            _repository.Add(order);

            return CreatedAtAction(
                nameof(GetById),
                new { id = order.Id },
                _mapper.Map<OrderDto>(order));
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, OrderDto dto)
        {
            var order = _mapper.Map<Order>(dto);

            if (!_repository.Update(id, order))
                return NotFound();

            return Ok(_mapper.Map<OrderDto>(order));
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (!_repository.Delete(id))
                return NotFound();

            return NoContent();
        }
    }
}