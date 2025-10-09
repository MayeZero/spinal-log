using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class DropDownDevices : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown dropdown;
    [SerializeField] ShowingGraphPreset graph;
    // private List<string> graphNames = new List<string>() { "expertTrial_short.csv", "expertTrial.csv", "expertTrial-600.csv", "empty_csv.csv" };
    private List<string> graphNames = new List<string>() { "SpinaLog-1", "SpinaLog-vARtebrae", "SpinaLog-2", "SpinaLog-3", "stiff" };

    // Start is called before the first frame update

    void Start()
    {
        dropdown.options.Clear();
        dropdown.AddOptions(graphNames);
        DropdownSample();

    }


    public void DropdownSample()
    {
        if (dropdown == null)
        {
            Debug.LogError("Dropdown is not assigned.");
            return;
        }
        if (dropdown.options.Count == 0)
        {
            Debug.LogWarning("Dropdown options are empty.");
            return;
        }

        int index = dropdown.value;
        string selectedFile = dropdown.options[index].text;
        if (graph != null)
        {
            graph.resetToFile(selectedFile);
        }
        else
        {
            Debug.LogError("Graph reference is not assigned.");
        }
    }

}
