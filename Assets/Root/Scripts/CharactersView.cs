namespace MiddleUnityDeveloperTest
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.UI;
    
    [Serializable]
    public class Character
    {
        public float Value { get; set; }
        public bool IsAlive { get; set; }
    }

    public class CharactersView : MonoBehaviour
    {
        [SerializeField] private List<Character> _characters;
        [SerializeField] private Text _text;
        [SerializeField] private float _updateInterval = 0.5f;

        private float _timer;

        private void Update()
        {
            _timer += Time.deltaTime;

            if (_timer >= _updateInterval)
            {
                _timer = 0f;
                UpdateView();
            }
        }

        private void UpdateView()
        {
            if (_characters == null || _characters.Count == 0)
            {
                _text.text = "Characters: 0";
                return;
            }

            var totalValue = 0f;
            var activeCount = 0;

            foreach (var character in _characters)
            {
                if (character == null || !character.IsAlive)
                    continue;

                totalValue += character.Value;
                activeCount++;
            }

            var average = activeCount > 0 ? totalValue / activeCount : 0f;

            _text.text = $"Characters: {activeCount} Avg value: {average:F1}";
        }
    }
    
    /*
     * GetComponents<Character>() вызывался каждый апдейт
     * Debug.Log(text) в update - нагружает GC
     * Неверная формула среднего значения
     * Обновление происходит слишком часто
     * Отсутствует защита от пустых / null-элементов
     */
}