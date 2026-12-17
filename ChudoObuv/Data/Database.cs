using System;
using System.Configuration;
using System.Data.Common;
using System.Data.SqlClient;

namespace ChudoObuv.Data
{
    public static class Database
    {
        private const string ConnectionName = "ChudoObuv";

        public static DbConnection OpenConnection()
        {
            ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings[ConnectionName];

            if (settings == null)
            {
                throw new DataAccessException(
                    "В файле ChudoObuv.exe.config нет строки подключения «" + ConnectionName + "».",
                    null);
            }

            SqlConnection connection = null;

            try
            {
                connection = new SqlConnection(settings.ConnectionString);
                connection.Open();
                return connection;
            }
            catch (Exception exception) when (exception is SqlException
                || exception is InvalidOperationException
                || exception is ArgumentException)
            {
                if (connection != null)
                {
                    connection.Dispose();
                }

                throw new DataAccessException(
                    "Не удалось подключиться к базе данных.\n\n" +
                    "Что проверить:\n" +
                    "1. Служба SQL Server запущена.\n" +
                    "2. Скрипт Database\\ChudoObuv.sql выполнен в SSMS.\n" +
                    "3. В файле ChudoObuv.exe.config в параметре Data Source указано имя вашего сервера.\n\n" +
                    "Подробности: " + exception.Message,
                    exception);
            }
        }

        public static DbCommand CreateCommand(DbConnection connection, DbTransaction transaction, string commandText)
        {
            DbCommand command = connection.CreateCommand();
            command.CommandText = commandText;
            command.Transaction = transaction;
            return command;
        }

        public static void AddParameter(DbCommand command, string name, object value)
        {
            DbParameter parameter = command.CreateParameter();
            parameter.ParameterName = name;
            parameter.Value = value ?? DBNull.Value;
            command.Parameters.Add(parameter);
        }

        // Выполняет запрос и заменяет ошибку сервера сообщением, понятным пользователю.
        public static T Execute<T>(Func<DbConnection, T> action)
        {
            using (DbConnection connection = OpenConnection())
            {
                try
                {
                    return action(connection);
                }
                catch (DbException exception)
                {
                    throw new DataAccessException(
                        "Не удалось выполнить запрос к базе данных. Изменения не сохранены.\n\n" +
                        "Повторите действие. Если ошибка возникнет снова, обратитесь к администратору.\n\n" +
                        "Подробности: " + exception.Message,
                        exception);
                }
            }
        }

        public static T ExecuteInTransaction<T>(Func<DbConnection, DbTransaction, T> action)
        {
            return Execute(connection =>
            {
                // Dispose незафиксированной транзакции отменяет все её изменения.
                using (DbTransaction transaction = connection.BeginTransaction())
                {
                    T result = action(connection, transaction);
                    transaction.Commit();
                    return result;
                }
            });
        }
    }
}
