namespace App.Core;

public static class TvUtilities
{

    public static void Sort(Episode[] episodes)
    {
        for (int i = 0; i < episodes.Length; i++)
        {
            for (int j = i + 1; j < episodes.Length; j++)
            {
                if(episodes[i] <= episodes[j])   SwapEpisodes(episodes, i, j);
            }
        }

    }

    private static void SwapEpisodes(Episode[] episodes, int i, int j)
    {
        Episode temp = episodes[i];
        episodes[i] = episodes[j];
        episodes[j] = temp;
    }

    public static Episode[] LoadEpisodesFromFile(string fileName)
    {
        string[] episodesInputs = File.ReadAllLines(fileName);
        Episode[] episodes = new Episode[episodesInputs.Length];
        for (int i = 0; i < episodes.Length; i++)
        {
            episodes[i] = Parse(episodesInputs[i]);
        }
 
        return episodes;
    }

    public static Episode Parse(string episodeInput)
    {
        //10,70.18,9.85,11,00:45:00,Pilot
        int lastPos = 0, viewers = 0, epNum = 0, field = 1;
        decimal totalScore = 0, highestScore = 0;
        TimeSpan epLength = TimeSpan.Zero;
        string name = "";
        for (int i = 0; i < episodeInput.Length; i++)
        {
            if (episodeInput[i] == ',' || i == episodeInput.Length-1)
            {
                switch (field)
                {
                    case 1:
                        viewers = Int32.Parse(episodeInput[lastPos..i]);
                        break;
                    case 2:
                        totalScore = Decimal.Parse(episodeInput[lastPos..i]);
                        break;
                    case 3:
                        highestScore = Decimal.Parse(episodeInput[lastPos..i]);
                        break;
                    case 4:
                        epNum = Int32.Parse(episodeInput[lastPos..i]);
                        break;
                    case 5: 
                        epLength = TimeSpan.Parse(episodeInput[lastPos..i]);
                        break;
                    case 6:
                        name = episodeInput[lastPos..(i+1)].Trim();
                        break;
                }

                lastPos = i+1;
                field += 1;
            }

        }

        return new Episode(viewers, totalScore, highestScore, new Description(epNum, epLength, name));

    }

    public static decimal GenerateRandomScore(Random generator)
    {
        return generator.Next(0, 101) / 10.0m;
    }
}