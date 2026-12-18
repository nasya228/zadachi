using System;
using System.Collections.Generic;
using System.Linq;

class Task4
{
    static int[] ReadInts() =>
        Console.ReadLine().Split((char[])null, StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray();

    
    static List<(int x, int y)> FindPath(int[][] maze, int m, int n, int sx, int sy, int ex, int ey)
    {
        bool Free(int x, int y) => x >= 0 && y >= 0 && x < m && y < n && maze[x][y] == 0;

        if (!Free(sx, sy) || !Free(ex, ey)) return null;

        int[] dx = { 0, 1, 0, -1 };
        int[] dy = { 1, 0, -1, 0 };

        var seen = new bool[m, n];
        var parent = new (int x, int y)[m, n];
        var stack = new Stack<(int x, int y, int px, int py)>();
        stack.Push((sx, sy, -1, -1));

        while (stack.Count > 0)
        {
            var (x, y, px, py) = stack.Pop();
            if (seen[x, y]) continue;

            seen[x, y] = true;
            parent[x, y] = (px, py);

            if (x == ex && y == ey)
            {
                var path = new List<(int x, int y)>();
                while (x != -1)
                {
                    path.Add((x, y));
                    (x, y) = parent[x, y];
                }
                path.Reverse();
                return path;
            }

            for (int d = 3; d >= 0; d--)
            {
                int nx = x + dx[d], ny = y + dy[d];
                if (Free(nx, ny) && !seen[nx, ny])
                    stack.Push((nx, ny, x, y));
            }
        }

        return null;
    }

    static void Main()
    {
        int[] size = ReadInts();
        int m = size[0], n = size[1];

        var maze = new int[m][];
        for (int i = 0; i < m; i++)
            maze[i] = Console.ReadLine().Where(c => c == '0' || c == '1').Select(c => c - '0').ToArray();

        int[] start = ReadInts();
        int[] end = ReadInts();

        var path = FindPath(maze, m, n, start[0], start[1], end[0], end[1]);

        Console.WriteLine(path == null
            ? "None"
            : string.Join("\n", path.Select(p => $"({p.x},{p.y})")));
    }
}