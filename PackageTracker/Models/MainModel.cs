using PackageTracker.Persistence;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PackageTracker.Models
{
    public class MainModel
    {
        IDataAccess dataAccess;
        public List<Package> Packages = [];
        public event EventHandler<Package> LoadedPackage;
        public MainModel(IDataAccess dataAccess)
        {
            this.dataAccess = dataAccess;
        }
        public async Task LoadPackages(Stream path)
        {
            List<Package> packages = await dataAccess.LoadPackages(path);
            foreach (Package package in packages)
            {
                Packages.Add(package);
                LoadedPackage?.Invoke(this, package);
            }
        }
        public async Task SavePackages(Stream path, PackageState? state)
        {
            await dataAccess.SavePackages(path, state == null ? Packages : [.. Packages.Where(p => p.State == state)]);
        }
    }
}
