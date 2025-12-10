using UnityEngine;

public static class VectorArrUtil
{
    public static int FindMaxX(Vector2Int[] arr)
    {
        int maxX = arr[0].x;

        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i].x > maxX)
            {
                maxX = arr[i].x;
            }
        }

        return maxX;
    }

    public static float FindMaxX(Vector2[] arr)
    {
        float maxX = arr[0].x;

        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i].x > maxX)
            {
                maxX = arr[i].x;
            }
        }

        return maxX;
    }

    public static int FindMinX(Vector2Int[] arr)
    {
        int minX = arr[0].x;

        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i].x < minX)
            {
                minX = arr[i].x;
            }
        }

        return minX;
    }

    public static float FindMinX(Vector2[] arr)
    {
        float minX = arr[0].x;

        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i].x < minX)
            {
                minX = arr[i].x;
            }
        }

        return minX;
    }

    public static int FindMaxY(Vector2Int[] arr)
    {
        int maxY = arr[0].y;

        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i].y > maxY)
            {
                maxY = arr[i].y;
            }
        }

        return maxY;
    }

    public static float FindMaxY(Vector2[] arr)
    {
        float maxY = arr[0].y;

        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i].y < maxY)
            {
                maxY = arr[i].y;
            }
        }

        return maxY;
    }

    public static int FindMinY(Vector2Int[] arr)
    {
        int minY = arr[0].y;

        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i].y < minY)
            {
                minY = arr[i].y;
            }
        }

        return minY;
    }

    public static float FindMinY(Vector2[] arr)
    {
        float minY = arr[0].y;

        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i].y < minY)
            {
                minY = arr[i].y;
            }
        }

        return minY;
    }
}