using UnityEngine;

public class NoteSpawner : MonoBehaviour
{
    public BeatmapLoader beatmap;
    public AudioSource musicSource;

    public GameObject tapPrefab;
    public GameObject holdPrefab;

    private int nextNoteIndex = 0;
    private float noteTravelTime = 2000f;

    void Update()
    {
        if (nextNoteIndex >= beatmap.LoadedNotes.Length) return;

        float currentTime = musicSource.time * 1000f;

        while (nextNoteIndex < beatmap.LoadedNotes.Length)
        {
            var note = beatmap.LoadedNotes[nextNoteIndex];
            float spawnTime = note.time - noteTravelTime;

            if (currentTime >= spawnTime)
            {
                SpawnNote(note);
                nextNoteIndex++;
            }
            else
            {
                break;
            }
        }
    }

    void SpawnNote(BeatmapLoader.Note note)
    {
        GameObject prefabToSpawn;
        Vector3 dir;

        switch (note.type)
        {
            case "tap":
                prefabToSpawn = tapPrefab;
                break;
            case "hold":
                prefabToSpawn = holdPrefab;
                break;
            default:
                Debug.LogWarning($"Неизвестный тип ноты: {note.type}");
                return;
        }

        switch (note.direction)
        {
            case "up":
                dir = Vector3.up;
                break;
            case "down":
                dir = Vector3.down;
                break;
            case "left":
                dir = Vector3.left;
                break;
            case "right":
                dir = Vector3.right;
                break;
            default:
                Debug.LogWarning($"Неизвестное направление: {note.direction}");
                return;
        }

        Vector3 spawnPos = dir * 10f;
        GameObject noteObj = Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);

        var mover = noteObj.GetComponent<ProjectileMovement>();
        if (mover != null)
        {
            var beatJudge = GameObject.FindWithTag("BeatJudge");
            if (beatJudge != null)
            {
                float perfectPoint = beatJudge.GetComponent<BeatJudge>().perfectPoint;
                mover.CalculateSpeed(spawnPos, dir * perfectPoint, noteTravelTime);
            }
        }

        Debug.Log($"Спавн {note.type} {note.direction} в {note.time} мс");
    }
}
