using System;
using UnityEngine;

namespace Entities.Base.Interfaces
{
    public interface ISpawnable<T> where T : Component
    {
        event Action<T> Released;
        
        void Reset(Vector3 position);
    }
}