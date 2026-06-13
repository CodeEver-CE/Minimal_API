using Microsoft.AspNetCore.Builder;
using Microsoft.Data.SqlClient;

namespace MinimalAPP
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            
            builder.Services.AddAuthorization();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
                });
            });

            
            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseCors("AllowAll"); 
            app.UseAuthorization();

            
            string connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=BankDB;Trusted_Connection=True;TrustServerCertificate=True;";

            
            app.MapGet("/api/accounts", () =>
            {
                var accountsList = new List<object>();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT ID, AccountHolder, Balance FROM Accounts";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var account = new
                                {
                                    ID = Convert.ToInt32(reader["ID"]),
                                    AccountHolder = reader["AccountHolder"].ToString(),
                                    Balance = Convert.ToDecimal(reader["Balance"])
                                };
                                accountsList.Add(account);
                            }
                        }
                    }
                }
                return Results.Ok(accountsList);
            });

            
            app.MapGet("/api/accounts/{id}", (int id) =>
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT ID, AccountHolder, Balance FROM Accounts WHERE ID=@ID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ID", id);
                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                var account = new
                                {
                                    ID = Convert.ToInt32(reader["ID"]),
                                    AccountHolder = reader["AccountHolder"].ToString(),
                                    Balance = Convert.ToDecimal(reader["Balance"])
                                };
                                return Results.Ok(account);
                            }
                        }
                    }
                }
                return Results.NotFound(new { message = "Account not found!" });
            });

            
            app.MapPost("/api/accounts", (dynamic newData) =>
            {
                string holderName = newData.GetProperty("accountHolder").GetString();
                decimal initialBalance = newData.GetProperty("balance").GetDecimal();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "INSERT INTO Accounts(AccountHolder, Balance) VALUES(@Name, @Balance)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Name", holderName);
                        command.Parameters.AddWithValue("@Balance", initialBalance);

                        connection.Open();
                        command.ExecuteNonQuery();
                    }
                }
                return Results.Created("/api/accounts", new { message = "Account created successfully!" });
            });

            
            app.MapPut("/api/accounts/{id}", (int id, dynamic updateData) =>
            {
                string newName = updateData.GetProperty("accountHolder").GetString();
                decimal newBalance = updateData.GetProperty("balance").GetDecimal();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "UPDATE Accounts SET AccountHolder=@Name, Balance=@Balance WHERE ID=@ID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ID", id);
                        command.Parameters.AddWithValue("@Name", newName);
                        command.Parameters.AddWithValue("@Balance", newBalance);

                        connection.Open();

                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected == 0)
                        {
                            return Results.NotFound(new { message = "Account not found!" });
                        }
                    }
                }
                return Results.Ok(new { message = "Account updated successfully" });
            });

            
            app.MapDelete("/api/accounts/{id}", (int id) =>
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM Accounts WHERE ID=@ID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ID", id);

                        connection.Open();

                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected == 0)
                        {
                            return Results.NotFound(new { message = "Account not found!" });
                        }
                    }
                }
                return Results.Ok(new { message = "Account deleted successfully!" });
            });

            
            app.Run();
        }
    }
}