using System;
using PixoVR.Event;
using PixoVR.Audio;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Event
{
    public static class StatesServiceNew<T> where T : class,new()
    {
        private readonly static Dictionary<Type, T> _states = new Dictionary<Type, T>();

        public static void SaveState(T data)
        {
            if (_states.ContainsKey(typeof(T)))
            {
                _states[typeof(T)] = data;
            }

            else
            {
                _states.Add(typeof(T), data);
            }
        }

        public static T GetState(bool isCreateInstance = false)
        {
            if (_states.TryGetValue(typeof(T), out T value))
            {
                return value;
            }

            Debug.LogWarning("State does not exist");

            if(isCreateInstance)
            {
                var intance = new T();

                SaveState(intance);

                return intance;
            }

            return null;
        }
    }

    public class ScenarioState
    {
        public Scenario CurrentScenario { get; set; }
    }

    public class ApexSessionState
    {
        public bool IsLoggedIn { get; set; }

        public string UserName { get; set; }

        public string Email { get; set; }

        public DateTime StartTime { get; set; }

        public bool IsPass { get; set; }

        public int Score { get; set; }
    }

    public class GuideModeState
    {
        public bool IsModeActive { get; set; } = true;

    }
}