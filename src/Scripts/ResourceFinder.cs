using Godot;
using System.Collections.Generic;

public static class ResourceFinder
{
    public static List<T> GetAllResourcesInProject<T>() where T : Resource
    {
        var list = new List<T>();
        ScanDir("res://", list);
        return list;
    }

    private static void ScanDir<T>(string dirPath, List<T> outList) where T : Resource
    {
        var dir = DirAccess.Open(dirPath);
        if (dir == null)
            return;

        dir.ListDirBegin();
        while (true)
        {
            var name = dir.GetNext();
            if (string.IsNullOrEmpty(name))
                break;

            var path = dirPath.PathJoin(name);
            if (dir.CurrentIsDir())
            {
                ScanDir(path, outList);
            }
            else
            {
                if (!name.EndsWith(".tres") && !name.EndsWith(".res"))
                    continue;

                if (GD.Load(path) is T resource)
                {
                    outList.Add(resource);
                }
            }
        }
        dir.ListDirEnd();
    }
}