namespace App.Core;

public class Episode
{
    private int viewers;
    private decimal totalScoreSum;
    private decimal highestScore;
    private Description description;

    public Episode()
    {
        viewers = 0;
        totalScoreSum = 0;
        highestScore = 0;
        description = new Description(1, TimeSpan.FromMinutes(45), "Pilot");
    }


    public Episode(int viewers, decimal totalScoreSum, decimal highestScore, Description description)
    {
        this.viewers = viewers;
        this.totalScoreSum = totalScoreSum;
        this.highestScore = highestScore > 0 && highestScore < 10 ? highestScore : 0;
        this.description = description;
    }

    public void AddView(decimal score)
    {
        viewers++;
        totalScoreSum += score;
        highestScore = Math.Max(highestScore, score);
    }

    public decimal GetAverageScore()
    {
        if (viewers == 0) return 0.0m;
        return totalScoreSum / viewers;
    }

    public int GetViewerCount()
    {
        return viewers;

    }

    public decimal GetMaxScore()
    {
        return highestScore;
    }

    public TimeSpan GetEpisodeLength() => description.EpisodeLength;

    public static bool operator >(Episode e1, Episode e2)
    {
        if (e1.GetAverageScore() > e2.GetAverageScore()) return true;
        return false;
    }

    public static bool operator <(Episode e1, Episode e2)
    {
        if (e1.GetAverageScore() < e2.GetAverageScore()) return true;
        return false;
    }
    
    
    public static bool operator >=(Episode e1, Episode e2)
    {
        if (e1.GetAverageScore() >= e2.GetAverageScore()) return true;
        return false;
    }

    public static bool operator <=(Episode e1, Episode e2)
    {
        if (e1.GetAverageScore() <= e2.GetAverageScore()) return true;
        return false;
    }

    public override string ToString()
    {
        return
            $"{viewers},{totalScoreSum},{highestScore},{description.EpisodeNumber},{description.EpisodeLength},{description.EpisodeTitle}";
    }
}
    
    
    
    
    
