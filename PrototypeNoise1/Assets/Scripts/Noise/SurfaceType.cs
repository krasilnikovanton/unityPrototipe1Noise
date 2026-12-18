using UnityEngine;

/// <summary>
/// Тип поверхности — влияет на множитель шума шагов.
/// </summary>
public enum SurfaceType
{
    /// <summary>Паркет / дерево</summary>
    Parquet,
    
    /// <summary>Плитка / камень</summary>
    Tile,
    
    /// <summary>Ковер / ковровая дорожка</summary>
    Carpet,
    
    /// <summary>Бетон / серый грейбокс</summary>
    Concrete,
    
    /// <summary>Линолеум / ламинат</summary>
    Linoleum
}
