using AutoSzerviz.Data;
using Microsoft.AspNetCore.Mvc;
using AutoSzerviz.Models;
namespace AutoSzerviz.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SzervizController : ControllerBase
{
    private readonly AutoSzervizContext _context;

    public SzervizController(AutoSzervizContext context)
    {
        _context = context;
    }

    [HttpGet("munkalapok")]
    public IActionResult GetMunkalapok()
    {
        var lista = _context.Munkalapok
            .Select(m => new
            {
                m.Id,
                m.AutoId,
                m.Leiras,
                m.Datum,
                m.Ar,
                m.Elkeszult
            })
            .ToList();

        return Ok(lista);
    }


    [HttpGet("ugyfelek/{id:int}")]
    public IActionResult GetUgyfel(int id)
    {
        var ugyfel = _context.Ugyfelek.Find(id);

        if (ugyfel == null)
        {
            return NotFound();
        }

        return Ok(ugyfel);
    }

    [HttpGet("autok/{id:int}")]
    public IActionResult GetAuto(int id)
    {
        var auto = _context.Autok.Find(id);

        if (auto == null)
        {
            return NotFound();
        }

        return Ok(auto);
    }

    [HttpPost("munkalapok")]
    public IActionResult AddMunkalap(
    int autoId, string leiras, DateOnly datum, decimal ar)
    {
        if (string.IsNullOrWhiteSpace(leiras) || ar < 0)
        {
            return BadRequest("Adj meg leírást és nem negatív árat!");
        }

        if (!_context.Autok.Any(a => a.Id == autoId))
        {
            return NotFound("Nincs ilyen autó.");
        }

        var munkalap = new Munkalapok
        {
            AutoId = autoId,
            Leiras = leiras,
            Datum = datum,
            Ar = ar,
            Elkeszult = false
        };

        _context.Munkalapok.Add(munkalap);
        _context.SaveChanges();

        return Ok(new { munkalap.Id });
    }

    [HttpDelete("munkalapok/{id:int}")]
    public IActionResult DeleteMunkalap(int id)
    {
        var munkalap = _context.Munkalapok.Find(id);

        if (munkalap == null)
        {
            return NotFound();
        }

        _context.Munkalapok.Remove(munkalap);
        _context.SaveChanges();

        return NoContent();
    }
    [HttpPost("munkalapok/{id:int}/allapot")]
    public IActionResult UpdateAllapot(int id, bool elkeszult)
    {
        var munkalap = _context.Munkalapok.Find(id);

        if (munkalap == null)
        {
            return NotFound();
        }

        munkalap.Elkeszult = elkeszult;
        _context.SaveChanges();

        return Ok(new { munkalap.Id, munkalap.Elkeszult });
    }
    [HttpPost("munkalapok/{id:int}/ar")]
    public IActionResult UpdateAr(int id, decimal ar)
    {
        if (ar < 0)
        {
            return BadRequest("Az ár nem lehet negatív.");
        }

        var munkalap = _context.Munkalapok.Find(id);

        if (munkalap == null)
        {
            return NotFound();
        }

        munkalap.Ar = ar;
        _context.SaveChanges();

        return Ok(new { munkalap.Id, munkalap.Ar });
    }

    [HttpGet("autok")]
    public IActionResult GetAutok()
    {
        var lista = _context.Autok
            .Select(a => new
            {
                a.Id,
                a.UgyfelId,
                a.Rendszam,
                a.Marka,
                a.Modell,
                a.KepUrl
            })
            .ToList();

        return Ok(lista);
    }




}