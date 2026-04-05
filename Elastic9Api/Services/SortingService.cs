namespace Elastic9Api.Services;

public class SortingService (ILogger<SortingService> _logger) : ISortingService
{
    //this method sorts a incoming string 
    public string SortingAlert(string word)
    {
        var ArrayWord = word.ToCharArray(); 
        _logger.LogInformation("Sorting the word: {word}", word);
        Array.Sort(ArrayWord);
        var sortedWord = new string(ArrayWord);
        _logger.LogWarning("Sorted word: {sortedWord}", sortedWord); 
        return sortedWord;
    }
    //Returns a reversed Array
    public Array[] ReverseArray(Array[] arrays )
    {
        return arrays;
    }
}

