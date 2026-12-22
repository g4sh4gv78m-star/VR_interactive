using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class BranchSelectionRecord
{
    public string timestamp;
    public string gender;
    public string age;
    public string currentState;
    public string selectedChoice;
    public string nextState;
    public float reactionTime;
}

public class BranchSelectionLogger : MonoBehaviour
{
    private List<BranchSelectionRecord> records = new List<BranchSelectionRecord>();

    private string selectedGender = "";
    private string selectedAge = "";

    public void SetParticipantInfo(string gender, string age)
    {
        selectedGender = gender;
        selectedAge = age;

        Debug.Log($"éQâ¡é“èÓïÒÇê›íË: gender={selectedGender}, age={selectedAge}");
    }

    public void LogSelection(string currentState, string selectedChoice, string nextState, float reactionTime)
    {
        BranchSelectionRecord record = new BranchSelectionRecord
        {
            timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
            gender = selectedGender,
            age = selectedAge,
            currentState = currentState,
            selectedChoice = selectedChoice,
            nextState = nextState,
            reactionTime = reactionTime
        };

        records.Add(record);

        Debug.Log(
            $"[LOG] time={record.timestamp}, gender={record.gender}, age={record.age}, current={record.currentState}, choice={record.selectedChoice}, next={record.nextState}, rt={record.reactionTime:F3}"
        );
    }

    public void SaveToCsv()
    {
        string fileName = $"branch_selection_log_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
        string path = Path.Combine(Application.persistentDataPath, fileName);

        using (StreamWriter writer = new StreamWriter(path, false))
        {
            writer.WriteLine("timestamp,gender,age,currentState,selectedChoice,nextState,reactionTime");

            foreach (var r in records)
            {
                writer.WriteLine($"{r.timestamp},{r.gender},{r.age},{r.currentState},{r.selectedChoice},{r.nextState},{r.reactionTime:F3}");
            }
        }

        Debug.Log("ÉçÉOÇï€ë∂ÇµÇ‹ÇµÇΩ: " + path);
    }

    public void ClearLog()
    {
        records.Clear();
    }
}

//using System;
//using System.Collections.Generic;
//using System.IO;
//using UnityEngine;

//[Serializable]
//public class BranchSelectionRecord
//{
//    public string timestamp;
//    public string currentState;
//    public string selectedChoice;
//    public string nextState;
//    public float reactionTime;
//}

//public class BranchSelectionLogger : MonoBehaviour
//{
//    private List<BranchSelectionRecord> records = new List<BranchSelectionRecord>();

//    public void LogSelection(string currentState, string selectedChoice, string nextState, float reactionTime)
//    {
//        BranchSelectionRecord record = new BranchSelectionRecord
//        {
//            timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
//            currentState = currentState,
//            selectedChoice = selectedChoice,
//            nextState = nextState,
//            reactionTime = reactionTime
//        };

//        records.Add(record);

//        Debug.Log(
//            $"[LOG] time={record.timestamp}, current={record.currentState}, choice={record.selectedChoice}, next={record.nextState}, rt={record.reactionTime:F3}"
//        );
//    }

//    public void SaveToCsv()
//    {
//        string path = Path.Combine(Application.persistentDataPath, "branch_selection_log.csv");

//        using (StreamWriter writer = new StreamWriter(path, false))
//        {
//            writer.WriteLine("timestamp,currentState,selectedChoice,nextState,reactionTime");

//            foreach (var r in records)
//            {
//                writer.WriteLine($"{r.timestamp},{r.currentState},{r.selectedChoice},{r.nextState},{r.reactionTime:F3}");
//            }
//        }

//        Debug.Log("ÉçÉOÇï€ë∂ÇµÇ‹ÇµÇΩ: " + path);
//    }

//    public void ClearLog()
//    {
//        records.Clear();
//    }
//}
