using System;
using System.Collections;
using Entities.Base.Interfaces;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Entities.Sphere
{
    [RequireComponent(typeof(Exploder))]
    [RequireComponent( typeof(MeshRenderer),  typeof(SphereCollider), typeof(Rigidbody))]
    public class Sphere : MonoBehaviour, ISpawnable<Sphere>
    {
        private const float MinDelay = 2f;
        private const float MaxDelay = 5f;
        
        [SerializeField] private float _speedTransparency;
        
        private Material _material;
        
        private Exploder _exploder;
        
        public event Action<Sphere> Released;

        private void Awake()
        {
            _exploder = GetComponent<Exploder>();
            _material = GetComponent<MeshRenderer>().material;
        }
        
        public void Reset(Vector3 position)
        {
            transform.position = position;
            
            Color color = _material.color;
            
            color.a = 1f;
            _material.color = color;
            
            StartCoroutine(CountToTransparentRoutine());
        }
        
        private void Release()
        {
            Released?.Invoke(this);
        }

        private IEnumerator CountToTransparentRoutine()
        {
            float elapsed = 0f;
            
            float randomDelay = Random.Range(MinDelay, MaxDelay);
            
            Color color = _material.color;

            while (elapsed <= randomDelay)
            {
                elapsed += Time.deltaTime;
                
                color.a = Mathf.MoveTowards(_material.color.a, 0, _speedTransparency * Time.deltaTime);
                
                _material.color = color;
                
                yield return null;
            }
            
            _exploder.Explode(_exploder.GetRigidbodiesAroundBox(transform.position), transform.position);
        
            Release();
        }
    }
}