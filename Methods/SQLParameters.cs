using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieBase.Methods {
  public static class SQLParameters {
    public static SQLiteParameter[] ForInsert(string name, string author, string year) {
      return new[] {
        new SQLiteParameter("@name", DbType.String) { Value = name },
        new SQLiteParameter("@author", DbType.String) { Value = author },
        new SQLiteParameter("@year", DbType.String) { Value = year }
      };
    }

    public static SQLiteParameter[] ForUpdate(int id, string name, string author, string year) {
      return new[] {
        new SQLiteParameter("@name", DbType.String) { Value = name },
        new SQLiteParameter("@author", DbType.String) { Value = author },
        new SQLiteParameter("@year", DbType.String) { Value = year },
        new SQLiteParameter("@id", DbType.Int32) { Value = id }
      };
    }

    public static SQLiteParameter[] ForDelete(int id) {
      return new[] {
        new SQLiteParameter("@id", DbType.Int32) { Value = id }
      };
    }

    public static SQLiteParameter[] ForSearch(string name, string author, string year) {
      return new[] {
        new SQLiteParameter("@n", "%" + name + "%"),
        new SQLiteParameter("@a", "%" + author + "%"),
        new SQLiteParameter("@y", "%" + year + "%")
      };
    }
  }
}
