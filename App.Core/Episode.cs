namespace App.Core;

public class Episode
{
    private int viewers;
    private double totalScoreSum;
    private double highestScore;

    public Episode()
    {
        viewers = 0;
        totalScoreSum = 0;
        highestScore = 0;
    }


    public Episode(int viewers, double totalScoreSum, double highestScore)
    {
        this.viewers = viewers;
        this.totalScoreSum = totalScoreSum;
        this.highestScore = highestScore > 0 && highestScore < 10 ? highestScore : 0;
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

}
    
    
    
    
    
