using System.Collections.Generic;
using UnityEngine;

namespace BlastGame.Core
{
    /// <summary>
    /// Component tabanlı basit havuz. Instantiate/Destroy yükünü kaldırır;
    /// düşüş ve patlama sırasında GC dalgalanmasını önler.
    /// </summary>
    public sealed class ObjectPool<T> where T : Component
    {
        private readonly T _prefab;
        private readonly Transform _root;
        private readonly Stack<T> _idle;

        public ObjectPool(T prefab, Transform root, int prewarmCount = 0)
        {
            if (prefab == null) throw new System.ArgumentNullException(nameof(prefab));
            _prefab = prefab;
            _root = root;
            _idle = new Stack<T>(Mathf.Max(4, prewarmCount));

            for (int i = 0; i < prewarmCount; i++)
            {
                T created = Object.Instantiate(_prefab, _root);
                created.gameObject.SetActive(false);
                _idle.Push(created);
            }
        }

        public int IdleCount => _idle.Count;

        public T Rent(Transform parent = null)
        {
            T item = _idle.Count > 0 ? _idle.Pop() : Object.Instantiate(_prefab, _root);
            if (item == null) item = Object.Instantiate(_prefab, _root);
            item.transform.SetParent(parent != null ? parent : _root, false);
            item.gameObject.SetActive(true);
            return item;
        }

        public void Return(T item)
        {
            if (item == null) return;
            item.gameObject.SetActive(false);
            item.transform.SetParent(_root, false);
            item.transform.localScale = Vector3.one;
            _idle.Push(item);
        }

        public void Clear()
        {
            while (_idle.Count > 0)
            {
                T item = _idle.Pop();
                if (item != null) Object.Destroy(item.gameObject);
            }
        }
    }
}
