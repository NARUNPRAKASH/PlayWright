using Microsoft.Playwright;
using System.Threading.Tasks;

public class InventoryPage
{
    private readonly IPage page;

    public InventoryPage(IPage page)
    {
        this.page = page;
    }

    public async Task AddToCart()
    {
        await page.ClickAsync(".inventory_item button");
        await page.ClickAsync(".shopping_cart_link");
    }
}