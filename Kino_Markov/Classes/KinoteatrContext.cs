using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kino_Markov.Model;
using MySql.Data.MySqlClient;
using Kino_Markov.Classes.Common;
using System.Data.SqlClient;

namespace Kino_Markov.Classes
{
    internal class KinoteatrContext
    {
        private Connection connection = new Connection();

        public List<Kinoteatr> GetKinoteatrs()
        {
            List<Kinoteatr> list = new List<Kinoteatr>();
            MySqlConnection conn = connection.OpenConnection();
            MySqlDataReader reader = connection.Query("SELECT * FROM kinoteatr", conn);

            while (reader.Read())
            {
                list.Add(new Kinoteatr(
                    reader.GetInt32("id"),
                    reader.GetString("name"),
                    reader.GetInt32("countzall"),
                    reader.GetInt32("count")
                ));
            }
            reader.Close();
            connection.CloseConnection(conn);
            return list;
        }

        // ДОБАВИТЬ КИНОТЕАТР
        public void AddKinoteatr(string name, int countzal, int count)
        {
            MySqlConnection conn = connection.OpenConnection();
            string sql = $"INSERT INTO kinoteatr (name, countzall, count) VALUES ('{name}', {countzal}, {count})";
            new MySqlCommand(sql, conn).ExecuteNonQuery();
            connection.CloseConnection(conn);
        }

        // РЕДАКТИРОВАТЬ КИНОТЕАТР
        public void UpdateKinoteatr(int id, string name, int countzal, int count)
        {
            MySqlConnection conn = connection.OpenConnection();
            string sql = $"UPDATE kinoteatr SET name='{name}', countzall={countzal}, count={count} WHERE id={id}";
            new MySqlCommand(sql, conn).ExecuteNonQuery();
            connection.CloseConnection(conn);
        }

        // УДАЛИТЬ КИНОТЕАТР
        public void DeleteKinoteatr(int id)
        {
            MySqlConnection conn = connection.OpenConnection();
            new MySqlCommand($"DELETE FROM kinoteatr WHERE id={id}", conn).ExecuteNonQuery();
            connection.CloseConnection(conn);
        }

        // ПОЛУЧИТЬ ВСЮ АФИШУ
        public List<Afisha> GetAfishas()
        {
            List<Afisha> list = new List<Afisha>();
            MySqlConnection conn = connection.OpenConnection();
            string sql = @"SELECT a.*, k.name as kino_name 
                          FROM afisha a 
                          LEFT JOIN kinoteatr k ON a.id_kinoteatr = k.id";
            MySqlDataReader reader = connection.Query(sql, conn);

            while (reader.Read())
            {
                Afisha a = new Afisha(
                    reader.GetInt32("id_4"),
                    reader.GetInt32("id_kinoteatr"),
                    reader.GetString("name"),
                    DateTime.FromBinary(reader.GetInt64("time")),
                    reader.GetInt32("price")
                );
                a.KinoteatrName = reader.GetString("kino_name");
                list.Add(a);
            }
            reader.Close();
            connection.CloseConnection(conn);
            return list;
        }

        // ДОБАВИТЬ В АФИШУ
        public void AddAfisha(int idkinoteatr, string name, DateTime time, int price)
        {
            MySqlConnection conn = connection.OpenConnection();
            string sql = $"INSERT INTO afisha (id_kinoteatr, name, time, price) VALUES ({idkinoteatr}, '{name}', {time.Ticks}, {price})";
            new MySqlCommand(sql, conn).ExecuteNonQuery();
            connection.CloseConnection(conn);
        }

        // РЕДАКТИРОВАТЬ АФИШУ
        public void UpdateAfisha(int id, int idkinoteatr, string name, DateTime time, int price)
        {
            MySqlConnection conn = connection.OpenConnection();
            string sql = $"UPDATE afisha SET id_kinoteatr={idkinoteatr}, name='{name}', time={time.Ticks}, price={price} WHERE id_4={id}";
            new MySqlCommand(sql, conn).ExecuteNonQuery();
            connection.CloseConnection(conn);
        }

        // УДАЛИТЬ ИЗ АФИШИ
        public void DeleteAfisha(int id)
        {
            MySqlConnection conn = connection.OpenConnection();
            new MySqlCommand($"DELETE FROM afisha WHERE id_4={id}", conn).ExecuteNonQuery();
            connection.CloseConnection(conn);
        }

        // ФИЛЬТР АФИШИ
        public List<Afisha> FilterAfisha(int? idKinoteatr, string filmName, DateTime? dateFrom, DateTime? dateTo, int? priceFrom, int? priceTo)
        {
            List<Afisha> list = new List<Afisha>();
            MySqlConnection conn = connection.OpenConnection();

            string sql = @"SELECT a.*, k.name as kino_name 
                          FROM afisha a 
                          LEFT JOIN kinoteatr k ON a.id_kinoteatr = k.id WHERE 1=1";

            if (idKinoteatr.HasValue)
                sql += $" AND a.id_kinoteatr = {idKinoteatr}";

            if (!string.IsNullOrEmpty(filmName))
                sql += $" AND a.name LIKE '%{filmName}%'";

            if (dateFrom.HasValue)
                sql += $" AND a.time >= {dateFrom.Value.Ticks}";

            if (dateTo.HasValue)
                sql += $" AND a.time <= {dateTo.Value.Ticks}";

            if (priceFrom.HasValue)
                sql += $" AND a.price >= {priceFrom}";

            if (priceTo.HasValue)
                sql += $" AND a.price <= {priceTo}";

            MySqlDataReader reader = connection.Query(sql, conn);

            while (reader.Read())
            {
                Afisha a = new Afisha(
                    reader.GetInt32("id_4"),
                    reader.GetInt32("id_kinoteatr"),
                    reader.GetString("name"),
                    DateTime.FromBinary(reader.GetInt64("time")),
                    reader.GetInt32("price")
                );
                a.KinoteatrName = reader.GetString("kino_name");
                list.Add(a);
            }
            reader.Close();
            connection.CloseConnection(conn);
            return list;
        }
    }
}
