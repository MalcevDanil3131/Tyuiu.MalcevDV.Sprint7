using System.Globalization;
using System.Text;

namespace Tyuiu.MalcevDV.Sprint7.V9.Lib
{

    public class VideoClip_II
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Artist { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public int Year { get; set; }
        public int DurationSeconds { get; set; }
        public double Rating { get; set; }
    }

    public class DataService_II
    {

        public List<VideoClip_II> LoadFromCsv(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException("CSV файл не найден", path);

            string[] lines;
            try
            {
                lines = File.ReadAllLines(path, Encoding.GetEncoding(1251));
            }
            catch
            {
                lines = File.ReadAllLines(path, Encoding.UTF8);
            }

            var result = new List<VideoClip_II>();
            if (lines.Length <= 1) return result;

            char separator = lines[0].Contains(';') ? ';' : ',';

            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;

                var parts = lines[i].Split(separator);
                if (parts.Length < 7) continue;

                result.Add(new VideoClip_II
                {
                    Id = int.Parse(parts[0]),
                    Title = parts[1],
                    Artist = parts[2],
                    Genre = parts[3],
                    Year = int.Parse(parts[4]),
                    DurationSeconds = int.Parse(parts[5]),
                    Rating = double.Parse(parts[6], CultureInfo.InvariantCulture)
                });
            }

            return result;
        }

        public void SaveToCsv(string path, List<VideoClip_II> clips)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Id;Title;Artist;Genre;Year;DurationSeconds;Rating");

            foreach (var c in clips)
            {
                sb.AppendLine(
                    $"{c.Id};{c.Title};{c.Artist};{c.Genre};{c.Year};{c.DurationSeconds};{c.Rating.ToString(CultureInfo.InvariantCulture)}"
                );
            }

            File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
        }

        public List<VideoClip_II> SearchByArtist(List<VideoClip_II> clips, string artist)
        {
            return clips
                .Where(c => c.Artist.Contains(artist, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<VideoClip_II> FilterByGenre(List<VideoClip_II> clips, string genre)
        {
            return clips
                .Where(c => c.Genre.Equals(genre, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<VideoClip_II> SortByYearAsc(List<VideoClip_II> clips)
        {
            return clips.OrderBy(c => c.Year).ToList();
        }

        public List<VideoClip_II> SortByRatingDesc(List<VideoClip_II> clips)
        {
            return clips.OrderByDescending(c => c.Rating).ToList();
        }

        public int GetCount(List<VideoClip_II> clips)
        {
            return clips.Count;
        }

        public double GetAverageRating(List<VideoClip_II> clips)
        {
            return clips.Count == 0 ? 0 : clips.Average(c => c.Rating);
        }

        public int GetMinDuration(List<VideoClip_II> clips)
        {
            return clips.Count == 0 ? 0 : clips.Min(c => c.DurationSeconds);
        }

        public int GetMaxDuration(List<VideoClip_II> clips)
        {
            return clips.Count == 0 ? 0 : clips.Max(c => c.DurationSeconds);
        }

        public int GetTotalDuration(List<VideoClip_II> clips)
        {
            return clips.Sum(c => c.DurationSeconds);
        }
    }
}

