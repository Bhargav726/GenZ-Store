public class Product
{
	public int Id { get; set; }
	public required string Name { get; set; }
	public required string Description { get; set; }
	public long Price { get; set; }

	public required string Category { get; set; }
	public required string Gender { get; set; }
	public required string ImageUrl { get; set; }
}
