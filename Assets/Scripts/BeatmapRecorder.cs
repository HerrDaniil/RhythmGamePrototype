using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class BeatmapRecorder : MonoBehaviour
{
    [System.Serializable]
    public class Note
    {
        public int time;
        public string type = "tap";
        public string direction;
        public int duration;
    }

    public AudioSource audioSource;
    public KeyCode upKey = KeyCode.UpArrow;
    public KeyCode downKey = KeyCode.DownArrow;
    public KeyCode leftKey = KeyCode.LeftArrow;
    public KeyCode rightKey = KeyCode.RightArrow;

    private List<Note> notes = new List<Note>();
    private bool isRecording = false;

    private Dictionary<KeyCode, float> keyHoldStart = new Dictionary<KeyCode, float>();
    private float keyHoldThreshold = 200f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            isRecording = !isRecording;
            Debug.Log(isRecording ? "Запись началась" : "Запись остановлена");
        }

        if (!isRecording) return;

        float timeMs = audioSource.time * 1000f;

        HandleKey(upKey, "up", timeMs);
        HandleKey(downKey, "down", timeMs);
        HandleKey(leftKey, "left", timeMs);
        HandleKey(rightKey, "right", timeMs);

        if (Input.GetKeyDown(KeyCode.S))
        {
            SaveToJson();
        }
    }

    private void HandleKey(KeyCode key, string direction, float timeMs)
    {
        if (Input.GetKeyDown(key))
        {
            keyHoldStart[key] = timeMs;
        }

        if (Input.GetKeyUp(key))
        {
            if (!keyHoldStart.ContainsKey(key)) return;

            float start = keyHoldStart[key];
            float duration = timeMs - start;

            if (duration < keyHoldThreshold)
            {
                notes.Add(new Note
                {
                    direction = direction,
                    time = Mathf.RoundToInt(start),
                    type = "tap"
                });
            }
            else
            {
                notes.Add(new Note
                {
                    direction = direction,
                    time = Mathf.RoundToInt(start),
                    duration = Mathf.RoundToInt(duration),
                    type = "hold"
                });
            }

            keyHoldStart.Remove(key);
        }
    }

    void SaveToJson()
    {
        string json = JsonUtility.ToJson(new Wrapper { notes = notes.ToArray() }, true);
        string path = Path.Combine(Application.dataPath, "Maps", "recorded_map.json");
        File.WriteAllText(path, json);
        Debug.Log($"Сохранено в {path}");
    }

    [System.Serializable]
    public class Wrapper
    {
        public Note[] notes;
    }
}
