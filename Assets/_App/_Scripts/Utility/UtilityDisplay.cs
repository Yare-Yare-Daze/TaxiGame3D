using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public enum EDirectionAppear
{
    ToDown = 0,
    ToRight,
    ToUp,
    ToLeft
}

public static class UtilityDisplay
{
    public static void AppearRectTransform(EDirectionAppear direction, RectTransform rectTransform, float deltaPosition, float duration)
    {
        switch (direction)
        {
            case EDirectionAppear.ToDown:
                rectTransform.DOAnchorPosY(-deltaPosition, duration);
                break;
            case EDirectionAppear.ToRight:
                rectTransform.DOAnchorPosX(deltaPosition, duration);
                break;
            case EDirectionAppear.ToUp:
                rectTransform.DOAnchorPosY(deltaPosition, duration);
                break;
            case EDirectionAppear.ToLeft:
                rectTransform.DOAnchorPosX(-deltaPosition, duration);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(direction), direction, null);
        }
    }
    
    public static void DisappearRectTransform(EDirectionAppear direction, RectTransform rectTransform, float deltaPosition, float duration)
    {
        switch (direction)
        {
            case EDirectionAppear.ToDown:
                rectTransform.DOAnchorPosY(-deltaPosition, duration);
                break;
            case EDirectionAppear.ToRight:
                rectTransform.DOAnchorPosX(deltaPosition, duration);
                break;
            case EDirectionAppear.ToUp:
                rectTransform.DOAnchorPosY(deltaPosition, duration);
                break;
            case EDirectionAppear.ToLeft:
                rectTransform.DOAnchorPosX(-deltaPosition, duration);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(direction), direction, null);
        }
    }
}
