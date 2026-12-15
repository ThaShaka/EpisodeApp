namespace App.Core;

public class Description
{
    public int EpisodeNumber { get; private set; }
    public TimeSpan EpisodeLength { get; private set; }
    public string EpisodeTitle { get; private set; }

    public Description(int episodeNumber, TimeSpan episodeLength, string episodeTitle)
    {
        this.EpisodeNumber = episodeNumber;
        this.EpisodeLength = episodeLength;
        this.EpisodeTitle = episodeTitle;
    }
    
    
    
}