using UnityEngine;


[CreateAssetMenu(fileName = "ExcelToolPath", menuName = "Config/ExcelToolPath", order = 0)]
public class ExcelToolPathConfig : ScriptableObject
{
    public string ExcelFilePath;
    public string OutFilePath;
}