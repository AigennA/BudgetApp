using System;

// Representerar en budgetpost i historiken
public class BudgetItem
{
    public int Id { get; set; }

    // Beskrivning av inkomsten/utgiften
    public string Title { get; set; } = "";

    // Belopp i SEK
    public decimal Amount { get; set; }

    // True = inkomst, False = utgift
    public bool IsIncome { get; set; }

    // Vilken person posten tillhör
    public string Person { get; set; } = "";

    // När posten skapades (datum och tid)
    public DateTime CreatedAt { get; set; }
}
