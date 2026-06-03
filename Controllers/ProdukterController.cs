using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProduktApiInMemory.Models;
using ProduktApiInMemory.Services;


namespace ProduktApiInMemory.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProdukterController : ControllerBase
    {
        private readonly ProduktService _service;

        // ASP.NET Core skickar in instansen här
        // Vi behöver inte skapa den själv
        // ProduktService konstruktor
        public ProdukterController(ProduktService service)
        {
            _service = service; // ASP.NET Core skickar automatiskt in samma instans här. Injicerar (matar in) service här 
        }

        // GET: api/produkter
        [HttpGet]
        public ActionResult<List<Produkt>> GetAll()
        {
            return Ok(_service.GetAll());
        }

        // GET: api/produkter/5
        [HttpGet("{id}")]
        public ActionResult<Produkt> GetById(int id)
        {
            var produkt = _service.GetById(id);

            if (produkt == null)
                return NotFound();

            return Ok(produkt);
        }

        // POST: api/produkter
        [HttpPost]
        public ActionResult<Produkt> Create([FromBody] Produkt produkt)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var skapad = _service.Create(produkt);
            return CreatedAtAction(nameof(GetById), new { id = skapad.Id }, skapad);
        }

        // PUT: api/produkter/5
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Produkt produkt)
        {
            if (id != produkt.Id)
                return BadRequest("ID ska matcha i URL:n och body:n.");

            bool lyckades = _service.Update(id, produkt);

            if (!lyckades)
                return NotFound();

            return NoContent();
        }

        // DELETE: api/produkter/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            bool lyckades = _service.Delete(id);

            if (!lyckades)
                return NotFound();

            return NoContent();
        }
    }
}
