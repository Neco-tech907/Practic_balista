using TMPro;
using UnityEngine;

namespace UI
{
    public class StatisticUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI missText;
        
        private int _score;
        private int _missing;

        public void UpScore()
        {
            scoreText.text = $"Score: {++_score}";
        }

        public void UpMiss()
        {
            missText.text = $"Miss: {++_missing}";
        }
    }
}