using System.Collections.Generic;
using UnityEngine;

public enum RoomType
{
    /// <summary>
    /// Empty must not have anything pointing towards itself ie.
    /// Diagonal/Fork
    /// </summary>
    Empty,
    /// <summary>
    /// Staight (I Room) can have any thing with its direction as neighbor ie.
    /// Diagonal/Fork/OmniDirection/Staight
    /// Must have a compatible slot for it when it is 
    /// </summary>
    Straight,
    /// <summary>
    /// Diagonal (L Room) can have any thing with it passing direction as neighbor ie.
    /// Diagonal/Fork/OmniDirection/Straight/Empty
    /// </summary>
    Diagonal,
    /// <summary>
    /// 
    /// </summary>
    Fork,
    /// <summary>
    /// OmniDirection (X Room) can connect with any other room ie.
    /// Diagonal/Fork/
    /// </summary>
    OmniDirection,
}

public class Room : MonoBehaviour
{
    public RoomType Type = default;

}
