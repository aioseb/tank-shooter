using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QueryMapGeneration : MonoBehaviour
{
    [SerializeField] private MapGenerator mapGenerator;
    [SerializeField] private Button generateButton;

    // Map generation property sliders
    [SerializeField] private Slider baseWeightSlider;
    [SerializeField] private Slider tresholdSlider;
    [SerializeField] private Slider clusteringSlider;
    [SerializeField] private Slider straightnessSlider;
    [SerializeField] private Slider errorIntervalSlider;

    // Text denoting values of their respective slider
    [SerializeField] private TMP_Text baseWeightText;
    [SerializeField] private TMP_Text tresholdText;
    [SerializeField] private TMP_Text clusteringText;
    [SerializeField] private TMP_Text straightnessText;
    [SerializeField] private TMP_Text errorIntervalText;

    private void Start()
    {
        // Subscribe functions to events
        generateButton.onClick.AddListener(GenerateNewMap);

        baseWeightSlider.onValueChanged.AddListener(delegate { UpdateBaseWeightValue(); });
        tresholdSlider.onValueChanged.AddListener(delegate { UpdateTresholdValue(); });
        clusteringSlider.onValueChanged.AddListener(delegate { UpdateClusteringValue(); });
        straightnessSlider.onValueChanged.AddListener(delegate { UpdateStraigthnessValue(); });
        errorIntervalSlider.onValueChanged.AddListener(delegate { UpdateErrorIntervalValue(); });

        // Disable slider change on key press
        DisableChangeOnKeyPress(baseWeightSlider);
        DisableChangeOnKeyPress(tresholdSlider);
        DisableChangeOnKeyPress(clusteringSlider);
        DisableChangeOnKeyPress(straightnessSlider);
        DisableChangeOnKeyPress(errorIntervalSlider);
    }

    private void GenerateNewMap()
    {
        mapGenerator.LoadMap();
    }

    private void UpdateBaseWeightValue()
    {
        float value = (int)(baseWeightSlider.value * 100) / 100.0f;
        mapGenerator.BaseWeight = value;
        baseWeightText.text = value.ToString();
    }

    private void UpdateTresholdValue()
    {
        float value = (int)(tresholdSlider.value * 100) / 100.0f;
        mapGenerator.Treshold = value;
        tresholdText.text = value.ToString();
    }

    private void UpdateClusteringValue()
    {
        float value = (int)(clusteringSlider.value * 100) / 100.0f;
        mapGenerator.Clustering = value;
        clusteringText.text = value.ToString();
    }

    private void UpdateStraigthnessValue() {
        float value = (int)(straightnessSlider.value * 100) / 100.0f;
        Debug.Log(value);
        mapGenerator.Straightness = value;
        straightnessText.text = value.ToString();
    }

    private void UpdateErrorIntervalValue()
    {
        float value = (int)(errorIntervalSlider.value * 100) / 100.0f;
        mapGenerator.ErrorInterval = value;
        errorIntervalText.text = value.ToString();
    }

    private void DisableChangeOnKeyPress(Slider slider)
    {
        Navigation nav = slider.navigation;
        nav.mode = Navigation.Mode.None;
        slider.navigation = nav;
    }
}

