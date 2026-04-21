using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieBase.Methods {
  public static class Queries {
    public const string SelectAllMovies = "SELECT * FROM Movies ORDER BY id";
    public const string InsertMovie = "INSERT INTO Movies (name, author, year) VALUES (@name, @author, @year)";
    public const string UpdateMovie = "UPDATE Movies SET name = @name, author = @author, year = @year WHERE id = @id";
    public const string DeleteMovie = "DELETE FROM Movies WHERE id = @id";
    public const string SearchMovies = "SELECT * FROM Movies WHERE name LIKE @n AND author LIKE @a AND year LIKE @y";
  }
}
