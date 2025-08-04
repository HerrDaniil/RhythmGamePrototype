using System;
using UnityEngine;

public class BeatmapLoader : MonoBehaviour
{
    [Serializable]
    public class Note
    {
        public int time;
        public string type;
        public string direction;
        public int endTime; // только для hold
    }

    [Serializable]
    public class NoteList
    {
        public Note[] notes;
    }

    public TextAsset jsonFile;
    public Note[] LoadedNotes;

    void Awake()
    {
        string wrappedJson = "{\"notes\":" + jsonFile.text + "}";
        NoteList noteList = JsonUtility.FromJson<NoteList>(wrappedJson);
        LoadedNotes = noteList.notes;
        Debug.Log($"Загружено нот: {LoadedNotes.Length}");
    }
}
