using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.JSInterop;

// Hanterar all logik för budgetdata
public class BudgetService
{
    private readonly IJSRuntime js;

    // Alla budgetposter i minnet
    public List<BudgetItem> Items { get; set; } = new();

    public BudgetService(IJSRuntime jsRuntime)
    {
        js = jsRuntime;
    }

    // Laddar budgetdata från localStorage
    public async Task LoadAsync()
    {
        Items = await js.InvokeAsync<List<BudgetItem>>("budgetStorage.load");
    }

    // Sparar budgetdata till localStorage
    private async Task SaveAsync()
    {
        await js.InvokeVoidAsync("budgetStorage.save", Items);
    }

    // Lägger till en ny budgetpost
    public async Task Add(BudgetItem item)
    {
        item.Id = Items.Any() ? Items.Max(x => x.Id) + 1 : 1;
        item.CreatedAt = DateTime.Now;

        Items.Add(item);
        await SaveAsync();
    }

    // Tar bort en budgetpost
    public async Task Remove(int id)
    {
        Items.RemoveAll(x => x.Id == id);
        await SaveAsync();
    }

    // Beräknar totalsaldo för en person
    public decimal TotalForPerson(string person)
    {
        var inkomster = Items
            .Where(x => x.Person == person && x.IsIncome)
            .Sum(x => x.Amount);

        var utgifter = Items
            .Where(x => x.Person == person && !x.IsIncome)
            .Sum(x => x.Amount);

        return inkomster - utgifter;
    }
}
