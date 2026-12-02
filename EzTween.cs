using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Events;
using System;

#if UNITY_EDITOR
using UnityEditor;
#endif

[Serializable]
public class Tween
{
    public string name;

    [Space]

    [Header("Leave this empty if you want to tween the object this script is on")]
    public GameObject targetObj;

    [Space]

    public LeanTweenType easeType;

    public enum TweenType
    {
        Move,
        Rotate,
        Scale
    }
    public TweenType tweenType;

    [Space]

    [Header("Leave this empty if you don't need it")]
    public Transform from;
    public Transform to;

    [Space]

    public float time;

    [Space]

    public UnityEvent onStart;
    public UnityEvent onFinish;
}

public class EzTween : MonoBehaviour
{
    public List<Tween> tweens;

    [SerializeField] UnityEvent onStart;

    [Header("Testing")]

    public string testTweenName;

    void Start()
    {
        onStart.Invoke();
    }

    public void DoTween(string name)
    {
        bool found = false;

        foreach (var item in tweens)
        {
            if (item.name == name)
            {
                found = true;

                item.onStart.Invoke();

                if (!item.targetObj)
                    item.targetObj = gameObject;

                switch (item.tweenType)
                {
                    case Tween.TweenType.Move:
                        if (item.from)
                            item.targetObj.transform.position = item.from.position;

                        LeanTween.move(item.targetObj, item.to.position, item.time).setEase(item.easeType).setOnComplete(() => item.onFinish.Invoke());
                        break;

                    case Tween.TweenType.Rotate:
                        if (item.from)
                            item.targetObj.transform.rotation = item.from.rotation;

                        LeanTween.rotate(item.targetObj, item.to.eulerAngles, item.time).setEase(item.easeType).setOnComplete(() => item.onFinish.Invoke());
                        break;

                    case Tween.TweenType.Scale:
                        if (item.from)
                            item.targetObj.transform.localScale = item.from.localScale;

                        LeanTween.scale(item.targetObj, item.to.localScale, item.time).setEase(item.easeType).setOnComplete(() => item.onFinish.Invoke());
                        break;
                }

                break;
            }
        }

        if (!found)
            Debug.LogError($"Couldn't find {name} in Tweens list!");
    }
}

#if UNITY_EDITOR

[CustomEditor(typeof(EzTween))]
public class EzTweenEditor : Editor
{
    public override void OnInspectorGUI()
    {
        Sprite logo = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Inertia's Packages/EzTween/Assets/EzTween Logo.png");
        if (logo != null)
        {
            GUILayout.BeginHorizontal();

            GUILayout.FlexibleSpace();

            GUILayout.Label(logo.texture, GUILayout.Width(150), GUILayout.Height(150));

            GUILayout.FlexibleSpace();

            GUILayout.EndHorizontal();
        }

        GUILayout.BeginHorizontal();

        Sprite github = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Inertia's Packages/EzTween/Assets/githublogo.png");
        if (github != null && GUILayout.Button(github.texture, GUILayout.Width(40), GUILayout.Height(40)))
        {
            Application.OpenURL("https://github.com/ineertiaa/EzTween");
        }

        Sprite discord = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Inertia's Packages/EzTween/Assets/discordlogo.png");
        if (discord != null && GUILayout.Button(discord.texture, GUILayout.Width(40), GUILayout.Height(40)))
        {
            Application.OpenURL("https://discord.gg/qPTxUJsYsd");
        }

        Sprite kofi = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Inertia's Packages/EzTween/Assets/kofilogo.png");
        if (kofi != null && GUILayout.Button(kofi.texture, GUILayout.Width(40), GUILayout.Height(40)))
        {
            Application.OpenURL("https://ko-fi.com/inertengine");
        }

        GUILayout.EndHorizontal();

        EditorGUILayout.Space();

        base.OnInspectorGUI();

        EzTween script = (EzTween)target;

        if (GUILayout.Button("Test Tween") && script.testTweenName != String.Empty)
            script.DoTween(script.testTweenName);
    }
}

#endif