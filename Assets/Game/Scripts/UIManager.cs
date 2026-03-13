using System;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : Singleton<UIManager>
{
    [SerializeField] private Transform popupRoot;

    [SerializeField] private BasePopup[] popupPrefabs;
    [SerializeField] private MainMenuPopup mainMenuPopup;
    private Dictionary<Type, BasePopup> popupPrefabLookup;
    private Dictionary<Type, BasePopup> popupInstanceLookup;

    protected override void Awake()
    {
        base.Awake();

        popupPrefabLookup = new Dictionary<Type, BasePopup>();
        popupInstanceLookup = new Dictionary<Type, BasePopup>();

        for (int index = 0; index < popupPrefabs.Length; index++)
        {
            BasePopup popupPrefab = popupPrefabs[index];
            Type popupType = popupPrefab.GetType();
            popupPrefabLookup.Add(popupType, popupPrefab);
        }
    }

    public T GetPopup<T>() where T : BasePopup
    {
        Type popupType = typeof(T);

        if (popupInstanceLookup.ContainsKey(popupType)) return popupInstanceLookup[popupType] as T;

        if (!popupPrefabLookup.ContainsKey(popupType))
        {
            Debug.LogError("Popup prefab not registered: " + popupType.Name);
            return null;
        }

        BasePopup popupInstance = Instantiate(popupPrefabLookup[popupType], popupRoot);
        popupInstance.gameObject.SetActive(false);
        popupInstanceLookup.Add(popupType, popupInstance);

        return popupInstance as T;
    }

    public MainMenuPopup GetMainMenu()
    {
        return mainMenuPopup;
    }
}