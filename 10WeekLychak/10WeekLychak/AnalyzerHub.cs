namespace _10WeekLychak;

using System;
using System.Linq;

public class AnalyzerHub
{
    private readonly CharacterCollection _characters;
    private readonly EventLog _log;

    public AnalyzerHub(CharacterCollection characters, EventLog log)
    {
        _characters = characters;
        _log = log;
    }

    public void RunAnalysis()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        ShowYieldResults();
        ShowLinqResults();
    }

    private void ShowYieldResults()
    {
        PrintSection("Alive");
        foreach (var c in _characters.GetAliveCharacters()) Console.WriteLine("  " + c);

        PrintSection("Last 3 events");
        foreach (var e in _log.GetLastNEvents(3)) Console.WriteLine("  " + e);
    }

    private void ShowLinqResults()
    {
        PrintSection("LINQ LVL > 3");
        var filteredAndSorted = _characters
            .Where(c => c.LVL > 3)
            .OrderBy(c => c.HP);
        foreach (var c in filteredAndSorted) Console.WriteLine("  " + c);

        // Select
        PrintSection("LINQ SelectAlive");
        var aliveNames = _characters.Where(c => c.Status == PersStatus.Alive).Select(c => c.Name);
        Console.WriteLine("  " + string.Join(", ", aliveNames));

        // Агрегування (Max, Average, Count)
        PrintSection("LINQ OrderByDescending");
        var richest = _characters.OrderByDescending(c => c.Aurum).FirstOrDefault();
        
        Console.WriteLine($"  Total: {_characters.Count()}");
        Console.WriteLine($"  Dead: {_characters.Count(c => c.Status == PersStatus.Dead)}");
        Console.WriteLine($"  AVG HP: {_characters.Average(c => c.HP):F1}");
        
        if (richest != null)
            Console.WriteLine($"  Max. Aurum: {_characters.Max(c => c.Aurum)} ({richest.Name})");

        // GroupBy (Группируем по строковому полю Role)
        PrintSection("LINQ GroupBy Role");
        var byRole = _characters
            .GroupBy(c => c.Role)
            .Select(g => new { Role = g.Key, Count = g.Count(), AvgLevel = g.Average(c => c.LVL) });

        foreach (var g in byRole)
            Console.WriteLine($"  {g.Role} : {g.Count} per., avg. lvl {g.AvgLevel}");
    }

    private void PrintSection(string title)
    {
        Console.WriteLine($"\n--- {title} ---");
    }
}