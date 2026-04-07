namespace _10WeekLychak;

using System;
using System.Collections;
using System.Collections.Generic;

public class CharacterCollection : IEnumerable<Character>
{
    private readonly List<Character> _characters = new List<Character>();

    public void Add(Character character) => _characters.Add(character);

    public IEnumerator<Character> GetEnumerator()
    {
        foreach (var character in _characters)
            yield return character;
    }
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    
    public IEnumerable<Character> GetAliveCharacters()
    {
        foreach (var character in _characters)
            if (character.Status == PersStatus.Alive)
                yield return character;
    }
    
    public IEnumerable<Character> GetLowHPCharacters(double threshold)
    {
        foreach (var character in _characters)
            if (character.HP < threshold)
                yield return character;
    }
}

public class EventLog : IEnumerable<GameEvent>
{
    private readonly List<GameEvent> _events = new List<GameEvent>();

    public void AddEvent(GameEvent gameEvent) => _events.Add(gameEvent);

    public IEnumerator<GameEvent> GetEnumerator()
    {
        for (int i = 0; i < _events.Count; i++)
            yield return _events[i];
    }
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    
    public IEnumerable<GameEvent> GetEventsByType(string type)
    {
        foreach (var e in _events)
            if (e.Type.Equals(type, StringComparison.OrdinalIgnoreCase))
                yield return e;
    }
    
    public IEnumerable<GameEvent> GetLastNEvents(int n)
    {
        int start = Math.Max(0, _events.Count - n);
        for (int i = start; i < _events.Count; i++)
            yield return _events[i];
    }
}