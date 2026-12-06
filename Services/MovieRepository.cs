using System.Text.Json;
using BazaFilmow.Models;

namespace BazaFilmow.Services;

public class MovieRepository
{
    private readonly string _filePath;
    private readonly object _lock = new();
    private readonly List<Movie> _movies;
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public MovieRepository(IWebHostEnvironment env)
    {
        var dir = Path.Combine(env.ContentRootPath, "App_Data");
        Directory.CreateDirectory(dir);
        _filePath = Path.Combine(dir, "movies.json");

        if (File.Exists(_filePath))
        {
            _movies = JsonSerializer.Deserialize<List<Movie>>(File.ReadAllText(_filePath)) ?? new();
        }
        else
        {
            _movies = new()
            {
                new Movie { Id = 1, Title = "Incepcja", DurationMinutes = 148, Director = "Christopher Nolan" },
                new Movie { Id = 2, Title = "Pianista", DurationMinutes = 150, Director = "Roman Polański" },
                new Movie { Id = 3, Title = "Dzień świra", DurationMinutes = 93, Director = "Marek Koterski" },
            };
            Save();
        }
    }

    public IReadOnlyList<Movie> GetAll()
    {
        lock (_lock) return _movies.OrderBy(m => m.Title).ToList();
    }

    public Movie? Get(int id)
    {
        lock (_lock) return _movies.FirstOrDefault(m => m.Id == id);
    }

    public void Add(Movie movie)
    {
        lock (_lock)
        {
            movie.Id = _movies.Count == 0 ? 1 : _movies.Max(m => m.Id) + 1;
            _movies.Add(movie);
            Save();
        }
    }

    public bool Update(Movie movie)
    {
        lock (_lock)
        {
            var existing = _movies.FirstOrDefault(m => m.Id == movie.Id);
            if (existing is null) return false;
            existing.Title = movie.Title;
            existing.DurationMinutes = movie.DurationMinutes;
            existing.Director = movie.Director;
            Save();
            return true;
        }
    }

    public bool Delete(int id)
    {
        lock (_lock)
        {
            var removed = _movies.RemoveAll(m => m.Id == id) > 0;
            if (removed) Save();
            return removed;
        }
    }

    private void Save() => File.WriteAllText(_filePath, JsonSerializer.Serialize(_movies, JsonOptions));
}
