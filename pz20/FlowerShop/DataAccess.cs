using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace FlowerShop
{
    public static class DataAccess
    {
        private static readonly string ConnectionString =
            ConfigurationManager.ConnectionStrings[
                "FlowerShop.Properties.Settings.FLOWER_SHOPConnectionString"].ConnectionString;

        public static DataTable GetDataTable(string sql)
        {
            DataTable table = new DataTable();
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlDataAdapter adapter = new SqlDataAdapter(sql, connection))
            {
                adapter.Fill(table);
            }
            return table;
        }

        public static SqlDataAdapter GetAdapter(string sql, out DataTable table)
        {
            SqlConnection connection = new SqlConnection(ConnectionString);
            SqlDataAdapter adapter = new SqlDataAdapter(sql, connection);
            SqlCommandBuilder builder = new SqlCommandBuilder(adapter);
            adapter.InsertCommand = builder.GetInsertCommand();
            adapter.UpdateCommand = builder.GetUpdateCommand();
            adapter.DeleteCommand = builder.GetDeleteCommand();

            table = new DataTable();
            adapter.Fill(table);
            return adapter;
        }

        public static int ExecuteNonQuery(string sql)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                connection.Open();
                return command.ExecuteNonQuery();
            }
        }
    }
}