using PackageTracker.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace PackageTracker.Persistence;

public class TSVFileDataAccess : IDataAccess
{
    public async Task<List<Package>> LoadPackages(Stream path)
    {
        List<Package> packages = [];
        using StreamReader reader = new(path, Encoding.UTF8);
        while (!reader.EndOfStream)
        {
            string[] parts = (await reader.ReadLineAsync())!.Split("\t");
            packages.Add(new(int.Parse(parts[0]), parts[1], DateOnly.Parse(parts[2]), parts[3], parts[4], (PackageState)int.Parse(parts[5]), int.Parse(parts[6]), int.Parse(parts[7])));
        }
        return packages;
    }
    public async Task SavePackages(Stream path, List<Package> packages)
    {
        using StreamWriter writer = new(path, Encoding.UTF8);
        foreach (Package package in packages)
        {
            await writer.WriteLineAsync($"{package.Id}\t{package.Name}\t{package.PostDate}\t{package.SourceCity}\t{package.DestinationCity}\t{(int)package.State}\t{package.Price}\t{package.DaysLeft}");
        }
    }
}
