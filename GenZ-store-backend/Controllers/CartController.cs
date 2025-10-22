//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;

//[ApiController]
//[Route("api/cart")]
//public class CartController : ControllerBase
//{
//    private readonly AppDbContext _context;

//    public CartController(AppDbContext context)
//    {
//        _context = context;
//    }

//    [HttpGet("{cartId}")]
//    public async Task<ActionResult<Cart>> GetCart(string cartId)
//    {
//        var cart = await _context.Carts
//            .Include(c => c.Items)
//            .ThenInclude(i => i.Product)
//            .FirstOrDefaultAsync(c => c.CartId == cartId);

//        if (cart == null) return NotFound("Cart not found.");
//        return Ok(cart);
//    }
//    public class AddItemRequest
//    {
//        public string CartId { get; set; }
//        public int ProductId { get; set; }
//        public int Quantity { get; set; }
//    }

//    [HttpPost("add")]
//    public async Task<IActionResult> AddItem([FromBody] AddItemRequest request)
//    {
//        if (string.IsNullOrWhiteSpace(request.CartId))
//            return BadRequest("Cart ID is required.");

//        if (request.Quantity <= 0)
//            return BadRequest("Quantity must be greater than zero.");

//        var product = await _context.Products.FindAsync(request.ProductId);
//        if (product == null)
//            return NotFound($"Product with ID {request.ProductId} not found.");

//        var cart = await _context.Carts
//            .Include(c => c.Items)
//            .FirstOrDefaultAsync(c => c.CartId == request.CartId);

//        if (cart == null)
//        {
//            cart = new Cart { CartId = request.CartId, Items = new List<CartItem>() };
//            _context.Carts.Add(cart);
//        }

//        var item = cart.Items.FirstOrDefault(i => i.ProductId == request.ProductId);
//        if (item == null)
//        {
//            cart.Items.Add(new CartItem
//            {
//                ProductId = request.ProductId,
//                Quantity = request.Quantity,
//                Product = product
//            });
//        }
//        else
//        {
//            item.Quantity += request.Quantity;
//        }

//        await _context.SaveChangesAsync();
//        return Ok(cart);
//    }


//    [HttpPost("remove")]
//    public async Task<IActionResult> RemoveItem(string cartId, int productId, int quantity)
//    {
//        var cart = await _context.Carts
//            .Include(c => c.Items)
//            .FirstOrDefaultAsync(c => c.CartId == cartId);

//        if (cart == null) return NotFound("Cart not found.");

//        var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);
//        if (item == null) return NotFound("Item not in cart.");

//        item.Quantity -= quantity;
//        if (item.Quantity <= 0) cart.Items.Remove(item);

//        await _context.SaveChangesAsync();
//        return Ok(cart);
//    }
//}
