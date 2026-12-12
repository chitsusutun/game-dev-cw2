using System.Collections.Generic;
using UnityEngine;

public class GameTaskTracker : MonoBehaviour
{
    public static GameTaskTracker Instance { get; private set; }

    [System.Serializable]
    public class TaskRecord
    {
        public string taskId;
        public string description;
        public bool isCompleted;
    }

    [System.Serializable]
    private class TaskSaveWrapper
    {
        public List<TaskRecord> tasks = new List<TaskRecord>();
    }

    readonly Dictionary<string, TaskRecord> taskRecords = new Dictionary<string, TaskRecord>();

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public static void StartTask(string taskId, string description, bool showPopup = true)
    {
        if (Instance == null)
        {
            var go = new GameObject("GameTaskTracker");
            go.AddComponent<GameTaskTracker>();
        }

        if (!Instance.taskRecords.ContainsKey(taskId))
        {
            Instance.taskRecords[taskId] = new TaskRecord
            {
                taskId = taskId,
                description = description,
                isCompleted = false
            };

            if (TaskListManager.Instance != null)
                TaskListManager.Instance.SyncFromTracker(showPopup);
        }
    }

    public static void CompleteTask(string taskId, bool showPopup = false)
    {
        if (Instance == null) return;

        if (Instance.taskRecords.TryGetValue(taskId, out TaskRecord record))
        {
            if (!record.isCompleted)
            {
                record.isCompleted = true;

                if (TaskListManager.Instance != null)
                    TaskListManager.Instance.SyncFromTracker(showPopup);
            }
        }
    }

    public static bool IsTaskCompleted(string taskId)
    {
        if (Instance == null || string.IsNullOrEmpty(taskId))
            return false;

        return Instance.taskRecords.TryGetValue(taskId, out TaskRecord record) && record.isCompleted;
    }

    public static IEnumerable<TaskRecord> GetAllTasks()
    {
        if (Instance == null)
            return System.Array.Empty<TaskRecord>();

        return Instance.taskRecords.Values;
    }

    // --- SAVE / LOAD HELPERS ---

    public static string ExportTasksJson()
    {
        TaskSaveWrapper wrapper = new TaskSaveWrapper();
        if (Instance != null)
        {
            foreach (TaskRecord record in Instance.taskRecords.Values)
            {
                wrapper.tasks.Add(record);
            }
        }
        return JsonUtility.ToJson(wrapper);
    }

    public static void ImportTasksJson(string json, bool syncUI = true)
    {
        if (Instance == null)
        {
            var go = new GameObject("GameTaskTracker");
            go.AddComponent<GameTaskTracker>();
        }

        Instance.taskRecords.Clear();

        if (!string.IsNullOrEmpty(json))
        {
            TaskSaveWrapper wrapper = JsonUtility.FromJson<TaskSaveWrapper>(json);
            if (wrapper != null && wrapper.tasks != null)
            {
                foreach (TaskRecord record in wrapper.tasks)
                {
                    Instance.taskRecords[record.taskId] = record;
                }
            }
        }

        if (syncUI && TaskListManager.Instance != null)
            TaskListManager.Instance.SyncFromTracker(false);
    }
}