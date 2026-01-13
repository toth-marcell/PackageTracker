using PackageTracker.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PackageTracker.Persistence;

public interface IDataAccess
{
    public Task<List<Package>> LoadPackages(Stream path);
    public Task SavePackages(Stream path, List<Package> packages);
}
