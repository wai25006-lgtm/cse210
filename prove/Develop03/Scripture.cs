using System;
using System.Collections.Generic;

public class Scripture
{
    private Reference _reference;
    private List<Word> _words = new List<Word>();
    private Random _random = new Random();

    public Scripture(Reference reference, string text)
    {
        _reference = reference;

        string[] wordTexts = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        foreach (string wordText in wordTexts)
        {
            _words.Add(new Word(wordText));
        }
    }

    public void HideRandomWords(int amount)
    {
        List<int> availableIndexes = new List<int>();

        for (int i = 0; i < _words.Count; i++)
        {
            if (!_words[i].IsHidden())
            {
                availableIndexes.Add(i);
            }
        }

        int wordsToHide = Math.Min(amount, availableIndexes.Count);

        for (int i = 0; i < wordsToHide; i++)
        {
            int randomPosition = _random.Next(availableIndexes.Count);
            int wordIndex = availableIndexes[randomPosition];

            _words[wordIndex].Hide();
            availableIndexes.RemoveAt(randomPosition);
        }
    }

    public int GetRemainingWordCount()
    {
        int remainingWords = 0;

        foreach (Word word in _words)
        {
            if (!word.IsHidden())
            {
                remainingWords++;
            }
        }

        return remainingWords;
    }

    public bool IsCompletelyHidden()
    {
        return GetRemainingWordCount() == 0;
    }

    public string GetDisplayText()
    {
        List<string> displayedWords = new List<string>();

        foreach (Word word in _words)
        {
            displayedWords.Add(word.GetDisplayText());
        }

        return $"{_reference.GetDisplayText()} {string.Join(" ", displayedWords)}";
    }
}
