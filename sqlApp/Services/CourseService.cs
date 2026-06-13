using Microsoft.Data.SqlClient;
using sqlApp.Models;

namespace sqlApp.Services;

public class CourseService
{
    private readonly string _connectionString;

    public CourseService(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("AzureSql")
            ?? throw new InvalidOperationException("Connection string 'AzureSql' is not configured.");
    }

    public async Task<IReadOnlyList<Course>> GetAllAsync()
    {
        const string sql = """
            SELECT CourseID, CourseName, Rating
            FROM Courses
            ORDER BY CourseName;
            """;

        var courses = new List<Course>();

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            courses.Add(MapCourse(reader));
        }

        return courses;
    }

    public async Task<Course?> GetByIdAsync(int courseId)
    {
        const string sql = """
            SELECT CourseID, CourseName, Rating
            FROM Courses
            WHERE CourseID = @CourseID;
            """;

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@CourseID", courseId);

        await using var reader = await command.ExecuteReaderAsync();

        return await reader.ReadAsync() ? MapCourse(reader) : null;
    }

    public async Task<Course> CreateAsync(Course course)
    {
        const string sql = """
            INSERT INTO Courses (CourseName, Rating)
            OUTPUT INSERTED.CourseID, INSERTED.CourseName, INSERTED.Rating
            VALUES (@CourseName, @Rating);
            """;

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@CourseName", course.CourseName);
        command.Parameters.AddWithValue("@Rating", course.Rating);

        await using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
        {
            throw new InvalidOperationException("Failed to create course.");
        }

        return MapCourse(reader);
    }

    public async Task<bool> UpdateAsync(Course course)
    {
        const string sql = """
            UPDATE Courses
            SET CourseName = @CourseName,
                Rating = @Rating
            WHERE CourseID = @CourseID;
            """;

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@CourseID", course.CourseID);
        command.Parameters.AddWithValue("@CourseName", course.CourseName);
        command.Parameters.AddWithValue("@Rating", course.Rating);

        var rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(int courseId)
    {
        const string sql = """
            DELETE FROM Courses
            WHERE CourseID = @CourseID;
            """;

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@CourseID", courseId);

        var rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    private static Course MapCourse(SqlDataReader reader) =>
        new()
        {
            CourseID = reader.GetInt32(reader.GetOrdinal("CourseID")),
            CourseName = reader.GetString(reader.GetOrdinal("CourseName")),
            Rating = reader.GetDecimal(reader.GetOrdinal("Rating"))
        };
}
