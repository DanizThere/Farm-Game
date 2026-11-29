using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Assets.Scripts.Extenisions
{
    public static class VectorExtension
    {
        public static bool GetNormalizedPointInRect(
        RectTransform targetRect,
        Vector2 screenPoint,
        Camera cam,
        out Vector2 normalizedPoint)
        {
            normalizedPoint = Vector2.zero;

            // 1. Преобразование экранных координат в локальные координаты RectTransform
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    targetRect, screenPoint, cam, out Vector2 localPoint))
            {
                return false;
            }

            // 2. Преобразование локальных координат в нормализованные координаты [0,1]
            normalizedPoint = Rect.PointToNormalized(targetRect.rect, localPoint);
            return true;
        }

        public static Vector2 NormalizedPointToScreen(
            RectTransform targetRect,
            Vector2 normalized01,
            Camera cam)
        {
            // 1. Нормализованные координаты [0,1] -> локальные координаты внутри Rect
            Vector2 localPoint = Rect.NormalizedToPoint(targetRect.rect, normalized01);

            // 2. Локальные координаты -> мировые координаты -> экранные координаты
            Vector3 worldPoint = targetRect.TransformPoint(localPoint);
            Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(cam, worldPoint);

            return screenPoint;
        }

        public static Vector2Serialize ToSerializable(this Vector2 vector)
        {
            var ser = new Vector2Serialize
            {
                X = vector.x,
                Y = vector.y
            };

            return ser;
        }

        public static Vector3Int ToInt(this Vector3 vector)
        {
            var toInt = new Vector3Int
            {
                x = Mathf.RoundToInt(vector.x),
                y = Mathf.RoundToInt(vector.y),
                z = Mathf.RoundToInt(vector.z),
            };
            return toInt;
        }

        public static Vector3Serialize ToSerializable(this Vector3 vector)
        {
            var ser = new Vector3Serialize
            {
                X = vector.x,
                Y = vector.y,
                Z = vector.z
            };

            return ser;
        }

        public static Vector2 ToVector(this Vector2Serialize ser)
        {
            var vector = new Vector2
            {
                x = ser.X,
                y = ser.Y
            };

            return vector;
        }

        public static Vector3 ToVector(this Vector3Serialize ser)
        {
            var vector = new Vector3
            {
                x = ser.X,
                y = ser.Y,
                z = ser.Z
            };

            return vector;
        }
    }
}
