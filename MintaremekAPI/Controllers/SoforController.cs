using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MintaremekAPI.Models;

namespace MintaremekAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SoforController : ControllerBase
    {
        private FlottaContext _context;

        public SoforController(FlottaContext context)
        {
            _context = context;
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult GetAllSofor() 
        {
            try
            {
                List<Sofor> soforok = _context.Sofors.ToList();
                if (soforok != null)
                {
                    return Ok(soforok);
                }
                else
                {
                    return NotFound(soforok);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Hiba a szerveren: " + ex);
            }
        }

        [HttpGet]

        public IActionResult GetSoforById(int id)
        {
            try
            {
                Sofor sofor = _context.Sofors.FirstOrDefault(s => s.Id == id);
                if (sofor != null)
                {
                    return Ok(sofor);
                }
                else
                {
                    return NotFound($"Hiányzó azonosító {id}");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Hiba a szerveren: " + ex);
            }
        }

        [HttpPost]

        public IActionResult PostSofor(Sofor sofor)
        {
            try
            {
                if (sofor == null) 
                {
                    return StatusCode(400, "Hiányzó adatok");
                }
                _context.Sofors.Add(sofor);
                _context.SaveChanges();
                return Ok("Sikeres rögzítés");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Hiba a szerveren: " + ex);
            }
        }

        [HttpPut("{id}")]

        public IActionResult PutSofor(Sofor sofor, int id) 
        {
            try
            {
                Sofor sofor1 = _context.Sofors.FirstOrDefault(s => s.Id == id);
                if (sofor1 == null)
                {
                    return NotFound($"Hiányzó azonosító {id}");
                }
                if (sofor1.Id != id)
                {
                    return BadRequest("Eltérő azonosító");
                }
                _context.ChangeTracker.Clear();
                _context.Sofors.Update(sofor);
                _context.SaveChanges();
                return Ok("Sikeres módosítás");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Hiba az adatbázisban: " + ex);
            }
        }

        [HttpDelete("{id}")]

        public async Task<IActionResult> Delete(int id, Sofor sofor)
        {
            try
            {
                if (sofor == null)
                {
                    return BadRequest("Hiányzó adatok");
                }
                Sofor sofor1 = _context.Sofors.FirstOrDefault(s => s.Id == id);
                if (sofor1 == null)
                {
                    return NotFound($"Hiányzó azonosító {id}");
                }
                _context.Sofors.Remove(sofor);
                await _context.SaveChangesAsync();
                return Ok("Sikeres törlés");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Hiba a szerveren: {ex.Message}");
            }
        }

        [HttpGet("Kikuldetesek/{id}")]
        public async Task<IActionResult> GetKikuldottSoforById(int id)
        {
            try
            {
                var result = _context.Kikuldottjarmus
                    .Include(k => k.SoforNavigation)
                    .Include(k => k.Kikuldetes)
                    .Where(k => k.Sofor == id)
                    .Select(k => new KikuldetesDTO 
                    {
                        Id = k.Id,
                        Name = k.SoforNavigation.Name,
                        Celja = k.Kikuldetes.Celja,
                        Kezdes = k.Kikuldetes.Kezdes
                    });
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Hiba a szerveren: " + ex);
            }
        }
    }
}
