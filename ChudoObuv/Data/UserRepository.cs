using System;
using System.Collections.Generic;
using System.Data.Common;
using ChudoObuv.Models;

namespace ChudoObuv.Data
{
    public class UserRepository
    {
        private const string SelectUsersSql =
            "SELECT UserId, Login, LastName, FirstName, MiddleName, RoleId FROM dbo.Users ";

        public User FindByLogin(string login)
        {
            return Database.Execute(connection =>
            {
                using (DbCommand command = Database.CreateCommand(connection, null, SelectUsersSql + "WHERE Login = @Login"))
                {
                    Database.AddParameter(command, "@Login", login);

                    using (DbDataReader reader = command.ExecuteReader())
                    {
                        return reader.Read() ? ReadUser(reader) : null;
                    }
                }
            });
        }

        public List<User> GetCustomers()
        {
            return Database.Execute(connection =>
            {
                const string condition = "WHERE RoleId = @RoleId ORDER BY LastName, FirstName, MiddleName";

                using (DbCommand command = Database.CreateCommand(connection, null, SelectUsersSql + condition))
                {
                    Database.AddParameter(command, "@RoleId", (int)UserRole.Customer);
                    List<User> customers = new List<User>();

                    using (DbDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            customers.Add(ReadUser(reader));
                        }
                    }

                    return customers;
                }
            });
        }

        private static User ReadUser(DbDataReader reader)
        {
            return new User
            {
                Id = Convert.ToInt32(reader["UserId"]),
                Login = Convert.ToString(reader["Login"]),
                LastName = Convert.ToString(reader["LastName"]),
                FirstName = Convert.ToString(reader["FirstName"]),
                MiddleName = Convert.ToString(reader["MiddleName"]),
                Role = (UserRole)Convert.ToInt32(reader["RoleId"])
            };
        }
    }
}
