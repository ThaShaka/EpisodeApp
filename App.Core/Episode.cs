namespace App.Core;

public class Episode
{
    private int viewers;
    private double totalScoreSum;
    private double highestScore;
    private Description description;

    public Episode()
    {
        viewers = 0;
        totalScoreSum = 0;
        highestScore = 0;
        description = new Description(1, TimeSpan.FromMinutes(45), "Pilot");
    }


    public Episode(int viewers, double totalScoreSum, double highestScore, Description description)
    {
        this.viewers = viewers;
        this.totalScoreSum = totalScoreSum;
        this.highestScore = highestScore > 0 && highestScore < 10 ? highestScore : 0;
        this.description = description;
    }

    public void AddView(double score)
    {
        viewers++;
        totalScoreSum += score;
        highestScore = Math.Max(highestScore, score);
    }

    public double GetAverageScore()
    {
        if (viewers == 0) return 0.0;
        return totalScoreSum / viewers;
    }

    public double GetViewerCount()
    {
        return viewers;

    }

    public double GetMaxScore()
    {
        return highestScore;
    }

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
    
    
    
    
    
