using System.Collections.Generic;
using UnityEngine;

public static class Bresenham
{
    /// <summary>
    /// Вычисляет все точки на отрезке между двумя заданными точками с помощью алгоритма Брезенхэма.
    /// </summary>
    public static List<Vector2Int> GetLine(Vector2Int start, Vector2Int end)
    {
        List<Vector2Int> points = new List<Vector2Int>();

        int dx = Mathf.Abs(end.x - start.x);
        int dy = Mathf.Abs(end.y - start.y);

        int sx = start.x < end.x ? 1 : -1;
        int sy = start.y < end.y ? 1 : -1;

        int err = dx - dy;

        while (true)
        {
            points.Add(new Vector2Int(start.x, start.y));

            if (start.x == end.x && start.y == end.y)
                break;

            int e2 = 2 * err;
            // Корректировка по оси x
            if (e2 > -dy)
            {
                err -= dy;
                start.x += sx;
            }
            // Корректировка по оси y
            if (e2 < dx)
            {
                err += dx;
                start.y += sy;
            }
        }

        return points;
    }
}
