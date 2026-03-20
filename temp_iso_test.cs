using System;
using System.Globalization;

// Test some edge cases for ISO week
var testCases = new[] {
    new DateOnly(2024, 12, 30), // Monday, Dec 30, 2024
    new DateOnly(2025, 1, 1),   // Wednesday, Jan 1, 2025
    new DateOnly(2025, 1, 6),   // Monday, Jan 6, 2025
    new DateOnly(2025, 5, 26),  // Monday, May 26, 2025
};

foreach (var date in testCases) {
    var year = date.Year;
    var week = ISOWeek.GetWeekOfYear(date.ToDateTime(TimeOnly.MinValue));
    var isoYear = ISOWeek.GetYear(date.ToDateTime(TimeOnly.MinValue));
    Console.WriteLine($"{date:yyyy-MM-dd} (calendar year={year}) -> ISO year={isoYear}, week={week:D2}");
    Console.WriteLine($"  Current code would generate: {year}-W{week:D2}.md");
    Console.WriteLine($"  Correct filename should be: {isoYear}-W{week:D2}.md");
    if (year != isoYear) {
        Console.WriteLine($"  *** MISMATCH! Year should be {isoYear}, not {year} ***");
    }
    Console.WriteLine();
}
