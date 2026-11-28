
using Microsoft.AspNetCore.Mvc;
using IE3_P1.DTO.Subjects;
using IE3_P1.Repositories;
using System.Collections.Generic;

namespace IE3_P1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubjectsController : ControllerBase
    {
        private readonly ISubjectsRepository _repository;

        public SubjectsController(ISubjectsRepository repository)
        {
            _repository = repository;
        }

        // GET ALL
        [HttpGet]
        public async Task<IActionResult> GetSubjects()
        {
            var subjects = await _repository.GetAllAsync();
            return Ok(subjects);
        }

        // GET BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSubjectById(int id)
        {
            var subject = await _repository.GetByIdAsync(id);

            if (subject == null)
                return NotFound();

            return Ok(subject);
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> CreateSubject(
            [FromBody] CreateSubjectRequest request)
        {
            var created = await _repository.CreateAsync(request);

            return CreatedAtAction(
                nameof(GetSubjectById),
                new { id = created.Id },
                created
            );
        }

        // UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSubject(
            int id,
            [FromBody] UpdateSubjectRequest request)
        {
            try
            {
                await _repository.UpdateAsync(id, request);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSubject(int id)
        {
            try
            {
                await _repository.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
