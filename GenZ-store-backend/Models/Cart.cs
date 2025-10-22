using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class Cart
{
    public int Id { get; set; }

    [Required]
    public string CartId { get; set; }

    public List<CartItem> Items { get; set; } = new();
}
