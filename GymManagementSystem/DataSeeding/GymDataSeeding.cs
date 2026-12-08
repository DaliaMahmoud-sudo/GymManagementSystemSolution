using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GymManagementSystem.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedAsync(GymDBContext context,string seedFilesPath, ILogger logger, CancellationToken ct = default)
        {
            try
            {
                if (! await context.Plans.AnyAsync(ct))
                {
                    var plans = LoadDataFromJSONFile<Plan>("Plans.json", seedFilesPath);
                    if (plans.Count > 0)
                    {
                        context.Plans.AddRange(plans);
                        logger.LogInformation($"Seed {plans.Count} plans");
                        
                    }
                }
                
               if(context.ChangeTracker.HasChanges())
                {
                    await context.SaveChangesAsync(ct);
                } 
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while seeding the database.");

            }


        }
        private static List<T> LoadDataFromJSONFile<T>(string fileName, string seedFilesPath)
        {
            string filePath = Path.Combine(seedFilesPath, fileName);
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"File not found: {filePath}");
            }
            var jsonData = File.ReadAllText(filePath);
            var options = new System.Text.Json.JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            options.Converters.Add(new JsonStringEnumConverter());
            return JsonSerializer.Deserialize<List<T>>(jsonData , options) ?? new List<T>();
        }

    }
}
