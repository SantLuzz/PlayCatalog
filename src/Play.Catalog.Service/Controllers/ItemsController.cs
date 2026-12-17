using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("items")]
public class ItemsController : ControllerBase
{
    private readonly ItemRepository repository = new();

    [HttpGet]
    public async Task<IEnumerable<ItemDto>> GetAsync()
    {
        var items = await repository.GetAll();
        return items.Select(item => item.AsDto());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ItemDto>> GetByIdAsync(Guid id)
    {
        var item = await repository.GetById(id);
        if (item is null)
            return NotFound();

        return item.AsDto();
    }

    [HttpPost]
    public async Task<ActionResult<ItemDto>> CreateAsync(CreateItemDto itemDto)
    {
        var item = new Item(Guid.NewGuid(), itemDto.Name, itemDto.Description, itemDto.Price, DateTimeOffset.UtcNow);
        await repository.CreateAsync(item);
        return CreatedAtAction(nameof(GetByIdAsync), new { id = item.Id }, item.AsDto());
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAsync(Guid id, UpdateItemDto itemDto)
    {
        var existingItem = await repository.GetById(id);
        if (existingItem is null)
        {
            return NotFound();
        }

        existingItem.Name = itemDto.Name;
        existingItem.Description = itemDto.Description;
        existingItem.Price = itemDto.Price;

        await repository.UpdateAsync(existingItem);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsync(Guid id)
    {
        var existingItem = await repository.GetById(id);
        if (existingItem is null)
        {
            return NotFound();
        }

        await repository.DeleteAsync(existingItem.Id);
        return NoContent();
    }
}