using System.Text.Json;
using GymManagementDL.Data.Contexts;
using GymManagementDL.Entities;

namespace GymManagementDL.Data.DataSeed;

public static class GymDbContextSeeding
{
    public static bool SeedData(GymDbContext dbContext)
    {
        try
        {
            var HasPlans = dbContext.Plans.Any();
            var HasCategories = dbContext.Categories.Any();

            if (HasCategories && HasPlans) return false;

            if (!HasPlans)
            {
                var Plans = LoadDataFromJsonFile<Plan>("plans.json");
                if (Plans.Any())
                {
                    dbContext.Plans.AddRange(Plans);
                }
            }

            if (!HasCategories)
            {
                var Categories = LoadDataFromJsonFile<Category>("categories.json");
                if (Categories.Any())
                {
                    dbContext.Categories.AddRange(Categories);
                }
            }

            return dbContext.SaveChanges() > 0;
        }
        catch (Exception e)
        {
            Console.WriteLine($"Seeding Filed {e}");
            return false;
        }
    }


    private static List<T> LoadDataFromJsonFile<T>(string FileName)
    {
    
        var FilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Files", FileName);

        if (!File.Exists(FilePath)) throw new FileNotFoundException();

        string Data = File.ReadAllText(FilePath);
        var Option = new JsonSerializerOptions()
        {
            PropertyNameCaseInsensitive = true
        };
        return JsonSerializer.Deserialize<List<T>>(Data, Option) ?? new List<T>();
    }
}