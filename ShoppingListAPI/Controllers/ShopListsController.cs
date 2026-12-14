using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShoppingListAPI.Models;
using ShoppingListAPI.Data;
[Route("api/[controller]")]
[ApiController]
public class ShopListsController : ControllerBase
{
    private readonly ShoppingListContext _context;
    public ShopListsController(ShoppingListContext context)
    {
        _context = context;
    }

    // GET: api/ShopList
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ShopList>>> GetShopLists()
    {
        return await _context.ShopList.ToListAsync();
    }

    // GET: api/ShopList/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ShopList>> GetShopList(int id)
    {
        var shoplist = await _context.ShopList.FindAsync(id);

        if (shoplist == null)
        {
            return NotFound();
        }

        return shoplist;
    }

    // PUT: api/ShopList/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutShopList(int id, ShopList shopList)
    {
        if (id != shopList.ID)
        {
            return BadRequest();
        }

        bool exists = await _context.ShopList
            .AnyAsync(s => s.ID != id &&
                           s.Description == shopList.Description);

        if (exists)
        {
            return Conflict("Există deja o listă cu această descriere.");
        }

        _context.Entry(shopList).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ShopListExists(id))
            {
                return NotFound();
            }

            throw;
        }

        return NoContent();
    }
    // POST: api/ShopList
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<ShopList>> PostShopList(ShopList shopList)
    {
        bool exists = await _context.ShopList
            .AnyAsync(s => s.Description == shopList.Description);

        if (exists)
        {
            return Conflict("Există deja o listă cu această descriere.");
        }

        _context.ShopList.Add(shopList);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetShopList),
            new { id = shopList.ID },
            shopList);
    }  // DELETE: api/ShopList/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteShopList(int? id)
    {
        var shoplist = await _context.ShopList.FindAsync(id);
        if (shoplist == null)
        {
            return NotFound();
        }

        _context.ShopList.Remove(shoplist);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool ShopListExists(int? id)
    {
        return _context.ShopList.Any(e => e.ID == id);
    }
    // GET: api/ShopLists/search?text=lapte
    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<ShopList>>> SearchShopLists(string text)
    {
        return await _context.ShopList
            .Where(s => s.Description.Contains(text))
            .ToListAsync();
    }
}
