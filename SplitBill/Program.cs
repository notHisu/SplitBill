using System;
using System.Collections.Generic;
using System.Linq;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("=== Bill Splitting Application ===\n");

// Define the people
string[] people = { "Phương", "Thắng", "Hiếu", "Bảo" };
Dictionary<string, int> daysStayed = new Dictionary<string, int>();

// Input days stayed for each person
Console.WriteLine("Enter the number of days each person stayed this month:");
foreach (string person in people)
{
    int days;
    do
    {
        Console.Write($"{person}: ");
        if (!int.TryParse(Console.ReadLine(), out days) || days < 0)
        {
            Console.WriteLine("Please enter a valid non-negative number.");
        }
        else
        {
            break;
        }
    } while (true);
    
    daysStayed[person] = days;
}

// Input electricity bill
decimal electricityBill;
do
{
    Console.Write("\nEnter total electricity bill: ");
    if (!decimal.TryParse(Console.ReadLine(), out electricityBill) || electricityBill < 0)
    {
        Console.WriteLine("Please enter a valid non-negative number.");
    }
    else
    {
        break;
    }
} while (true);

// Input water bill
decimal waterBill;
do
{
    Console.Write("Enter total water bill: ");
    if (!decimal.TryParse(Console.ReadLine(), out waterBill) || waterBill < 0)
    {
        Console.WriteLine("Please enter a valid non-negative number.");
    }
    else
    {
        break;
    }
} while (true);

// Calculate total days
int totalDays = 0;
foreach (var days in daysStayed.Values)
{
    totalDays += days;
}

// Display results
Console.WriteLine("\n=== Bill Split Results ===");
Console.WriteLine($"Total days: {totalDays}");

if (totalDays == 0)
{
    Console.WriteLine("\nNo one stayed, no bills to split.");
}
else
{
    decimal electricityPerDay = electricityBill / totalDays;
    decimal waterPerDay = waterBill / totalDays;
    
    Console.WriteLine($"Electricity per day: {electricityPerDay:F2}");
    Console.WriteLine($"Water per day: {waterPerDay:F2}");
    
    // Calculate exact amounts and round them
    Dictionary<string, decimal> exactElectricity = new Dictionary<string, decimal>();
    Dictionary<string, decimal> exactWater = new Dictionary<string, decimal>();
    Dictionary<string, int> roundedElectricity = new Dictionary<string, int>();
    Dictionary<string, int> roundedWater = new Dictionary<string, int>();
    
    foreach (string person in people)
    {
        int days = daysStayed[person];
        exactElectricity[person] = electricityPerDay * days;
        exactWater[person] = waterPerDay * days;
        roundedElectricity[person] = (int)Math.Floor(exactElectricity[person]);
        roundedWater[person] = (int)Math.Floor(exactWater[person]);
    }
    
    // Distribute remaining amount based on fractional parts
    int totalRoundedElectricity = roundedElectricity.Values.Sum();
    int targetElectricityTotal = (int)Math.Round(electricityBill);
    int remainingElectricity = targetElectricityTotal - totalRoundedElectricity;
    
    int totalRoundedWater = roundedWater.Values.Sum();
    int targetWaterTotal = (int)Math.Round(waterBill);
    int remainingWater = targetWaterTotal - totalRoundedWater;
    
    // Sort by fractional part (descending) and add 1 to those with highest fractions
    var electricityFractions = people
        .Select(p => new { Person = p, Fraction = exactElectricity[p] - roundedElectricity[p] })
        .OrderByDescending(x => x.Fraction)
        .ToList();
    
    for (int i = 0; i < remainingElectricity && i < electricityFractions.Count; i++)
    {
        roundedElectricity[electricityFractions[i].Person]++;
    }
    
    var waterFractions = people
        .Select(p => new { Person = p, Fraction = exactWater[p] - roundedWater[p] })
        .OrderByDescending(x => x.Fraction)
        .ToList();
    
    for (int i = 0; i < remainingWater && i < waterFractions.Count; i++)
    {
        roundedWater[waterFractions[i].Person]++;
    }
    
    Console.WriteLine("\n--- Individual Bills ---");
    foreach (string person in people)
    {
        int days = daysStayed[person];
        int electricityCost = roundedElectricity[person];
        int waterCost = roundedWater[person];
        int totalCost = electricityCost + waterCost;
        
        Console.WriteLine($"\n{person} ({days} days):");
        Console.WriteLine($"  Electricity: {electricityCost:N0}");
        Console.WriteLine($"  Water: {waterCost:N0}");
        Console.WriteLine($"  Total: {totalCost:N0}");
    }
    
    // Display verification totals
    Console.WriteLine("\n--- Verification ---");
    Console.WriteLine($"Total Electricity: {roundedElectricity.Values.Sum():N0} (Original: {electricityBill:F2})");
    Console.WriteLine($"Total Water: {roundedWater.Values.Sum():N0} (Original: {waterBill:F2})");
    Console.WriteLine($"Grand Total: {(roundedElectricity.Values.Sum() + roundedWater.Values.Sum()):N0} (Original: {(electricityBill + waterBill):F2})");
}

Console.WriteLine("\nPress any key to exit...");
Console.ReadKey();
