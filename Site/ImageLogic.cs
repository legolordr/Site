namespace Site;
using Microsoft.EntityFrameworkCore;
using Site.Data;
using Site.Data.Entities;
public class ImageLogic
{

    public async Task<Image> GetRandomImageAsync(DataContext dataContext)
    {
        var countImage = await dataContext.Images.CountAsync();
        var randomId = Random.Shared.Next(0, countImage);
        return await dataContext.Images.Where(i => i.Id == randomId).FirstAsync();
    }
}