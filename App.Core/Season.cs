using System.Text;

namespace App.Core;

public class Season
{
    private const int MaxEpisodes = 50;
    private Episode[] episodes;
    public int SeasonNumber { get; private set; }

    public Season(int  seasonNumber,  Episode[] episodes)
    {
        SeasonNumber = seasonNumber;
        this.episodes = episodes;
    }
    
    public Season()
    {
        SeasonNumber = 0;
        episodes = new Episode[MaxEpisodes];
    }

    public int GetTotalViewers()
    {
        int totalViewers = 0;
        foreach (Episode episode in episodes)
        {
            totalViewers += episode.GetViewerCount();
        }

        return totalViewers;
    }

    private TimeSpan TotalDuration()
    {
        
        TimeSpan totalTime = TimeSpan.Zero;
        foreach (Episode episode in episodes)
        {
            totalTime += episode.GetEpisodeLength();
        }
        return totalTime;
    }

    public DateTime GetBingeEnd(){

        return DateTime.Now + TotalDuration();
    }
    
    public int Length => episodes.Length;

    public Episode this[int i]
    {
        get => episodes[i];
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();

        sb.AppendLine($"Season : {SeasonNumber}");
        sb.AppendLine("=======================================");
        foreach (Episode episode in episodes)
        {
           sb.AppendLine(episode.ToString()); 
        }

        sb.AppendLine("Report:");
        sb.AppendLine("=======================================");
        sb.AppendLine($"Total Viewers: {GetTotalViewers()}");
        sb.AppendLine($"Total Duration: {TotalDuration()}");
        sb.AppendLine("=======================================");
        sb.AppendLine(Environment.NewLine);
        return sb.ToString();
    }
}