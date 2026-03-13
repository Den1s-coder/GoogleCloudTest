using Google.Cloud.BigQuery.V2;

internal class Program
{
    private static void Main(string[] args)
    {
        string projectId = "your-project-id";

        BigQueryClient client = BigQueryClient.Create(projectId);

        string sql = "SELECT * FROM `nuretest.nuredata.names_2014` LIMIT 1000";

        BigQueryResults results = client.ExecuteQuery(sql, parameters: null);

        Console.WriteLine("Дані з таблиці:");
        foreach (var row in results)
        {
            Console.WriteLine($"{row["name"]}: {row["count"]}");
        }
    }
}