using System;
using MySql.Data.MySqlClient;

class Program
{
    static void Main()
    {
        var connStr = "Server=host.docker.internal;Port=3306;Database=wpi509;Uid=root;Pwd=rootpass;";

        using var conn = new MySqlConnection(connStr);
        conn.Open();

        RunQuery(conn, "select * from deltas limit 1;");
        RunQuery(conn, "select * from southwests limit 1;");
    }

    static void RunQuery(MySqlConnection conn, string sql)
    {
        Console.WriteLine("\n==============================");
        Console.WriteLine(sql);
        Console.WriteLine("==============================");

        using var cmd = new MySqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();

        for (int i = 0; i < reader.FieldCount; i++)
            Console.Write(reader.GetName(i) + "\t");

        Console.WriteLine();

        while (reader.Read())
        {
            for (int i = 0; i < reader.FieldCount; i++)
                Console.Write(reader.GetValue(i) + "\t");

            Console.WriteLine();
        }
    }
}
