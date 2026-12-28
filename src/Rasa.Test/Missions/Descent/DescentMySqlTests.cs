using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MySqlConnector;
using Rasa.Configuration;
using Rasa.Configuration.ConnectionStrings;
using Rasa.Configuration.ContextSetup;
using Rasa.Context.World;
using Rasa.Services.DbContext;

namespace Rasa.Test.Missions.Descent
{
    [TestClass]
    public class DescentMySqlTests
    {
        [TestMethod]
        public void FreshWorldRollsBackToAbyssAndUpgradesAgain()
        {
            var socket = Environment.GetEnvironmentVariable("RASA_DESCENT_TEST_MYSQL_SOCKET");
            if (string.IsNullOrWhiteSpace(socket))
                Assert.Inconclusive("Set RASA_DESCENT_TEST_MYSQL_SOCKET to a disposable MySQL server's Unix socket.");

            Assert.IsTrue(Path.IsPathFullyQualified(socket) && File.Exists(socket));
            var name = "descent_test_" + Guid.NewGuid().ToString("N");
            using var admin = new MySqlConnection(new MySqlConnectionStringBuilder
            {
                Server = socket,
                ConnectionProtocol = MySqlConnectionProtocol.UnixSocket,
                UserID = "root",
                Pooling = false
            }.ConnectionString);
            admin.Open();
            using var command = admin.CreateCommand();
            command.CommandText = $"CREATE DATABASE `{name}`";
            command.ExecuteNonQuery();
            try
            {
                using var world = new MySqlWorldContext(Options.Create(new DatabaseConfiguration
                {
                    Provider = "MySql",
                    World = new DatabaseConnectionConfiguration
                    {
                        Host = socket, User = "root", Database = name, TimeoutInMilliseconds = 300000
                    }
                }), new MySqlDbContextConfigurationService(new MySqlConnectionStringFactory()),
                    new MySqlDbContextPropertyModifier());
                world.Database.Migrate();
                DescentMissionTests.VerifyRoundTrip(world);
            }
            finally
            {
                command.CommandText = $"DROP DATABASE `{name}`";
                command.ExecuteNonQuery();
            }
        }
    }
}
