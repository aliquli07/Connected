using System.Data;
using System.Data.Common;
using System.Data.SqlClient;

class DataAccess
{
    DbConnection? conn = null;

    public DataAccess()
    {
        string connectionstr = "Data Source=DESKTOP-G6L1EO6\\SQLEXPRESS;Initial Catalog=Library;Integrated Security=True;Connect Timeout=30";

        conn = new SqlConnection(connectionstr);
    }


    public void ReadData()
    {
        SqlDataReader reader = null;


        try
        {
            conn?.Open();

            using SqlCommand cmd = new SqlCommand("SELECT Id, Name FROM Categories", (SqlConnection)conn);
            reader = cmd.ExecuteReader();

            int line = 0;

            if (reader == null)
            {
                // Columnlarin adini cixartmaq isteyiremse
                for (int i = 0; i < ((SqlDataReader)null).FieldCount; i++)
                    Console.Write(((SqlDataReader)null).GetName(i) + "  ");

                Console.WriteLine();


                while (((SqlDataReader)null).Read())
                {
                    line++;

                    for (int i = 0; i < ((SqlDataReader)null).FieldCount; i++)
                        Console.Write(((SqlDataReader)null)[i] + "  ");

                    Console.WriteLine();
                }
            }
            else
            {

                foreach (var row in reader)
                {
                    Console.WriteLine($"Id:  {reader[0]},   Name:{reader[1]}");
                }




                Console.WriteLine("\nHandled records: " + line.ToString());
                Console.WriteLine("\nDone. Press enter.");
                Console.ReadLine();

            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
        }
        finally
        {
            conn?.Close();
            ((SqlDataReader)null)?.Close();
        }

    }
    public void ReadDataBooks(int data)
    {
        data = data - 48;
        SqlDataReader reader = null;


        try
        {
            conn?.Open();

            using SqlCommand cmd = new SqlCommand($"SELECT Id, Name,Id_Author FROM Books Where Id_Category = {data}", (SqlConnection)conn);
            reader = cmd.ExecuteReader();

            int line = 0;

            if (reader == null)
            {
                // Columnlarin adini cixartmaq isteyiremse
                for (int i = 0; i < ((SqlDataReader)null).FieldCount; i++)
                    Console.Write(((SqlDataReader)null).GetName(i) + "  ");

                Console.WriteLine();


                while (((SqlDataReader)null).Read())
                {
                    line++;

                    for (int i = 0; i < ((SqlDataReader)null).FieldCount; i++)
                        Console.Write(((SqlDataReader)null)[i] + "  ");

                    Console.WriteLine();
                }
            }
            else
            {

                foreach (var row in reader)
                {
                    Console.WriteLine($"Id:  {reader[0]},   Name:{reader[1]} , AuthorId:{reader[2]}");
                }




                Console.WriteLine("\nHandled records: " + line.ToString());
                Console.WriteLine("\nDone. Press enter.");
                Console.ReadLine();

            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
        }
        finally
        {

            foreach (var row in reader)
            {
                Console.WriteLine($"Id:  {reader[0]},   Name:{reader[1]}");
            }

            conn?.Close();
            ((SqlDataReader)null)?.Close();
        }

    }
    public void ReadDataBook(int data)
    {
        data = data - 48;
        SqlDataReader reader = null;


        try
        {
            conn?.Open();

            using SqlCommand cmd = new SqlCommand($"SELECT FirstName,LastName from Authors Where Id = {data}", (SqlConnection)conn);
            reader = cmd.ExecuteReader();

            int line = 0;

            if (reader == null)
            {
                // Columnlarin adini cixartmaq isteyiremse
                for (int i = 0; i < ((SqlDataReader)null).FieldCount; i++)
                    Console.Write(((SqlDataReader)null).GetName(i) + "  ");

                Console.WriteLine();


                while (((SqlDataReader)null).Read())
                {
                    line++;

                    for (int i = 0; i < ((SqlDataReader)null).FieldCount; i++)
                        Console.Write(((SqlDataReader)null)[i] + "  ");

                    Console.WriteLine();
                }
            }
            else
            {

                foreach (var row in reader)
                {
                    Console.WriteLine($"Id: {data}, FirstNAme; {reader[0]},   Name:{reader[1]}");
                }




                Console.WriteLine("\nHandled records: " + line.ToString());
                Console.WriteLine("\nDone. Press enter.");
                Console.ReadLine();

            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
        }
        finally
        {

            foreach (var row in reader)
            {
                Console.WriteLine($"Id:  {reader[0]},   Name:{reader[1]}");
            }

            conn?.Close();
            ((SqlDataReader)null)?.Close();
        }

    }


}

class Program
{
    static void Main(string[] args)
    {
        var data = new DataAccess();
        data.ReadData();
        Console.WriteLine("Enter Id Of Category you liked");
        int idkategori = Console.Read();
        data.ReadDataBooks(idkategori);
        Console.WriteLine("Enter Author id from book you choose");
        int idKitap = Console.Read();
        data.ReadDataBook(idKitap);

    }

}