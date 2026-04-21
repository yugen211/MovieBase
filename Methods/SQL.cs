using System.Data;
using System.Data.SQLite;

namespace MovieBase.Methods {
  public static class SQL {
    public static DataTable ExecuteQuery(string connectionString, string query, params SQLiteParameter[] parameters) {
      DataTable dt = new DataTable();

      using (var connection = new SQLiteConnection(connectionString))
      using (var command = new SQLiteCommand(query, connection)) {
        if (parameters != null) {
          command.Parameters.AddRange(parameters);
        }
        connection.Open();
        using (var adapter = new SQLiteDataAdapter(command)) {
          adapter.Fill(dt);
        }
      }

      return dt;
    }
    public static int ExecuteNonQuery(string connectionString, string query, params SQLiteParameter[] parameters) {
      using (var connection = new SQLiteConnection(connectionString))
      using (var command = new SQLiteCommand(query, connection)) {
        if (parameters != null) {
          command.Parameters.AddRange(parameters);
        }
        connection.Open();
        return command.ExecuteNonQuery();
      }
    }
  }
}
