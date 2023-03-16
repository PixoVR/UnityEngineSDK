using System;
using System.Threading;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace _Project.Scripts.InteractableObjects.PanelTiming
{
    public class PanelTimer : MonoBehaviour
    {
        [SerializeField] private TMP_Text _text;

        private bool isTicking;
        private CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();

        public async Task StartTimerAsync(float seconds, Action onComplete)
        {
            if (isTicking) return;

            isTicking = true;

            var elapsedTime = 0f;
            bool onCompleteWasInvoked = false;

            try
            {
                while (!_cancellationTokenSource.IsCancellationRequested)
                {
                    var elapsedTimeMilliseconds = (int)(elapsedTime * 1000);
                    var elapsedMillisecondsPart = elapsedTimeMilliseconds % 1000;
                    var elapsedSeconds = elapsedTimeMilliseconds / 1000;
                    var elapsedSecondsPart = elapsedSeconds % 60;
                    var elapsedMinutesPart = elapsedSeconds / 60;

                    _text.text = $"{GetFormattedCounts(elapsedMinutesPart, 2)}" +
                                 $":{GetFormattedCounts(elapsedSecondsPart, 2)}" +
                                 $":{GetFormattedCounts(elapsedMillisecondsPart / 10, 2)}";

                    elapsedTime += Time.deltaTime;
                    await Task.Yield();

                    if (elapsedSeconds > seconds && !onCompleteWasInvoked)
                    {
                        onComplete?.Invoke();
                        onCompleteWasInvoked = true;
                    }
                }
            }
            catch (OperationCanceledException)
            {
            }
            finally
            {
                isTicking = false;
            }
        }

        public void StopTimer()
        {
            isTicking = false;
            if (_cancellationTokenSource != null)
            {
                _cancellationTokenSource.Cancel();
                _cancellationTokenSource.Dispose();
                _cancellationTokenSource = null;
            }
        }

        public void StartTimer(float seconds, Action onComplete)
        {
            _cancellationTokenSource = new CancellationTokenSource();
            
            StartTimerAsync(seconds, onComplete);
        }

        public void Clean()
        {
            _text.text = string.Empty;
        }

        private void OnApplicationQuit()
        {
            _cancellationTokenSource.Dispose();
        }

        private string GetFormattedCounts(int value, int numbersCount)
        {
            var valueString = value.ToString();

            var result = string.Empty;
            var neededCountOfZero = numbersCount - valueString.Length;

            for (int i = 0; i < neededCountOfZero; i++)
            {
                result += "0";
            }

            return result + valueString;
        }
    }
}