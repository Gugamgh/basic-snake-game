using System.Text.Json;
using System.Text.Json.Serialization;

namespace SnakeGame;

public class SaveData
{
    public const int MaxScores = 10;
    private const string FilePath = "HighScores.json";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public int[] Highscores { get; set; } = new int[MaxScores];

    [JsonIgnore]
    public int HighScore => Highscores.FirstOrDefault();

    public static SaveData Load() =>
        File.Exists(FilePath)
            ? JsonSerializer.Deserialize<SaveData>(File.ReadAllText(FilePath), JsonOptions) ?? new()
            : new();

    public void Save() =>
        File.WriteAllText(FilePath, JsonSerializer.Serialize(this, JsonOptions));

    public bool TryAddScore(int score)
    {
        if (Highscores.Length >= MaxScores && score <= Highscores[^1]) return false;

        int carry = score;
        for (int i = 0; i < Highscores.Length; i++)
        {
            if (carry > Highscores[i])
            {
                int old = Highscores[i];
                Highscores[i] = carry;
                carry = old;
            }
        }

        return true;
    }
}