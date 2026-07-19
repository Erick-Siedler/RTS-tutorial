using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public static class PlantAnimationGenerator
{
    private const string ModelPath = "model";

    [InitializeOnLoadMethod]
    private static void RegenerateIfMissingCurves()
    {
        EditorApplication.delayCall += () =>
        {
            if (!ClipHasCurves("Assets/Animation/Sunflower_idle.anim") ||
                !ClipHasCurves("Assets/Animation/Sunflower_follow.anim") ||
                !ClipHasCurves("Assets/Animation/Sunflower_attack.anim") ||
                !ClipHasCurves("Assets/Animation/Cactus_idle.anim") ||
                !ClipHasCurves("Assets/Animation/Cactus_follow.anim") ||
                !ClipHasCurves("Assets/Animation/Cactus_attack.anim"))
            {
                Regenerate();
            }
        };
    }

    [MenuItem("Tools/RTS/Regenerate Sunflower And Cactus Animations")]
    public static void Regenerate()
    {
        CreateSunflowerClips();
        CreateCactusClips();
        WireController(
            "Assets/Animation/UnitSunflowerController.controller",
            "Assets/Animation/Sunflower_idle.anim",
            "Assets/Animation/Sunflower_follow.anim",
            "Assets/Animation/Sunflower_attack.anim"
        );
        WireController(
            "Assets/Animation/UnitCactusController.controller",
            "Assets/Animation/Cactus_idle.anim",
            "Assets/Animation/Cactus_follow.anim",
            "Assets/Animation/Cactus_attack.anim"
        );

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Regenerated Sunflower and Cactus animation clips.");
    }

    private static bool ClipHasCurves(string path)
    {
        AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        return clip != null && AnimationUtility.GetCurveBindings(clip).Length > 0;
    }

    private static void CreateSunflowerClips()
    {
        SaveClip(
            "Assets/Animation/Sunflower_idle.anim",
            1f,
            loop: true,
            y: Keys(0f, 0f, 0.25f, 0.08f, 0.5f, 0f, 0.75f, 0.06f, 1f, 0f),
            zRot: Keys(0f, -2f, 0.25f, 3f, 0.5f, -2f, 0.75f, 2f, 1f, -2f),
            scaleX: Keys(0f, 1f, 0.25f, 0.96f, 0.5f, 1.02f, 0.75f, 0.98f, 1f, 1f),
            scaleY: Keys(0f, 1f, 0.25f, 1.05f, 0.5f, 0.98f, 0.75f, 1.03f, 1f, 1f),
            scaleZ: Keys(0f, 1f, 0.25f, 0.96f, 0.5f, 1.02f, 0.75f, 0.98f, 1f, 1f)
        );

        SaveClip(
            "Assets/Animation/Sunflower_follow.anim",
            0.7f,
            loop: true,
            y: Keys(0f, 0f, 0.17f, 0.12f, 0.35f, 0f, 0.52f, 0.1f, 0.7f, 0f),
            xRot: Keys(0f, 0f, 0.17f, 4f, 0.35f, -3f, 0.52f, 4f, 0.7f, 0f),
            zRot: Keys(0f, -5f, 0.17f, 5f, 0.35f, -5f, 0.52f, 5f, 0.7f, -5f),
            scaleX: Keys(0f, 1f, 0.17f, 0.95f, 0.35f, 1.04f, 0.52f, 0.96f, 0.7f, 1f),
            scaleY: Keys(0f, 1f, 0.17f, 1.06f, 0.35f, 0.98f, 0.52f, 1.05f, 0.7f, 1f),
            scaleZ: Keys(0f, 1f, 0.17f, 0.95f, 0.35f, 1.04f, 0.52f, 0.96f, 0.7f, 1f)
        );

        SaveClip(
            "Assets/Animation/Sunflower_attack.anim",
            0.8f,
            loop: true,
            y: Keys(0f, 0f, 0.18f, 0.05f, 0.32f, 0.14f, 0.46f, 0f, 0.8f, 0f),
            xRot: Keys(0f, 0f, 0.18f, -8f, 0.32f, 12f, 0.46f, -4f, 0.8f, 0f),
            zRot: Keys(0f, 0f, 0.18f, -6f, 0.32f, 8f, 0.46f, -2f, 0.8f, 0f),
            scaleX: Keys(0f, 1f, 0.18f, 1.08f, 0.32f, 0.92f, 0.46f, 1.04f, 0.8f, 1f),
            scaleY: Keys(0f, 1f, 0.18f, 0.92f, 0.32f, 1.14f, 0.46f, 0.98f, 0.8f, 1f),
            scaleZ: Keys(0f, 1f, 0.18f, 1.08f, 0.32f, 0.92f, 0.46f, 1.04f, 0.8f, 1f)
        );
    }

    private static void CreateCactusClips()
    {
        SaveClip(
            "Assets/Animation/Cactus_idle.anim",
            1.2f,
            loop: true,
            y: Keys(0f, 0f, 0.3f, 0.03f, 0.6f, 0f, 0.9f, 0.02f, 1.2f, 0f),
            zRot: Keys(0f, -1f, 0.3f, 1.5f, 0.6f, -1f, 0.9f, 1f, 1.2f, -1f),
            scaleX: Keys(0f, 1f, 0.3f, 0.985f, 0.6f, 1.01f, 0.9f, 0.99f, 1.2f, 1f),
            scaleY: Keys(0f, 1f, 0.3f, 1.025f, 0.6f, 0.99f, 0.9f, 1.015f, 1.2f, 1f),
            scaleZ: Keys(0f, 1f, 0.3f, 0.985f, 0.6f, 1.01f, 0.9f, 0.99f, 1.2f, 1f)
        );

        SaveClip(
            "Assets/Animation/Cactus_follow.anim",
            0.75f,
            loop: true,
            y: Keys(0f, 0f, 0.18f, 0.08f, 0.37f, 0f, 0.56f, 0.07f, 0.75f, 0f),
            xRot: Keys(0f, 0f, 0.18f, 3f, 0.37f, -3f, 0.56f, 3f, 0.75f, 0f),
            zRot: Keys(0f, -3f, 0.18f, 3f, 0.37f, -3f, 0.56f, 3f, 0.75f, -3f),
            scaleX: Keys(0f, 1f, 0.18f, 0.97f, 0.37f, 1.02f, 0.56f, 0.98f, 0.75f, 1f),
            scaleY: Keys(0f, 1f, 0.18f, 1.04f, 0.37f, 0.99f, 0.56f, 1.03f, 0.75f, 1f),
            scaleZ: Keys(0f, 1f, 0.18f, 0.97f, 0.37f, 1.02f, 0.56f, 0.98f, 0.75f, 1f)
        );

        SaveClip(
            "Assets/Animation/Cactus_attack.anim",
            0.65f,
            loop: true,
            y: Keys(0f, 0f, 0.12f, -0.02f, 0.24f, 0.08f, 0.36f, 0f, 0.65f, 0f),
            xRot: Keys(0f, 0f, 0.12f, -10f, 0.24f, 14f, 0.36f, -3f, 0.65f, 0f),
            zRot: Keys(0f, 0f, 0.12f, 2f, 0.24f, -4f, 0.36f, 1f, 0.65f, 0f),
            scaleX: Keys(0f, 1f, 0.12f, 1.04f, 0.24f, 0.96f, 0.36f, 1.02f, 0.65f, 1f),
            scaleY: Keys(0f, 1f, 0.12f, 0.94f, 0.24f, 1.09f, 0.36f, 0.99f, 0.65f, 1f),
            scaleZ: Keys(0f, 1f, 0.12f, 1.04f, 0.24f, 0.96f, 0.36f, 1.02f, 0.65f, 1f)
        );
    }

    private static void SaveClip(
        string path,
        float stopTime,
        bool loop,
        AnimationCurve y = null,
        AnimationCurve xRot = null,
        AnimationCurve zRot = null,
        AnimationCurve scaleX = null,
        AnimationCurve scaleY = null,
        AnimationCurve scaleZ = null
    )
    {
        AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);

        if (clip == null)
        {
            clip = new AnimationClip();
            AssetDatabase.CreateAsset(clip, path);
        }

        clip.ClearCurves();
        clip.frameRate = 60f;

        SetCurve(clip, "m_LocalPosition.y", y);
        SetCurve(clip, "localEulerAnglesRaw.x", xRot);
        SetCurve(clip, "localEulerAnglesRaw.z", zRot);
        SetCurve(clip, "m_LocalScale.x", scaleX);
        SetCurve(clip, "m_LocalScale.y", scaleY);
        SetCurve(clip, "m_LocalScale.z", scaleZ);

        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = loop;
        settings.stopTime = stopTime;
        AnimationUtility.SetAnimationClipSettings(clip, settings);

        EditorUtility.SetDirty(clip);
    }

    private static void SetCurve(AnimationClip clip, string property, AnimationCurve curve)
    {
        if (curve == null)
        {
            return;
        }

        AnimationUtility.SetEditorCurve(
            clip,
            EditorCurveBinding.FloatCurve(ModelPath, typeof(Transform), property),
            curve
        );
    }

    private static AnimationCurve Keys(params float[] values)
    {
        Keyframe[] keys = new Keyframe[values.Length / 2];

        for (int i = 0; i < values.Length; i += 2)
        {
            keys[i / 2] = new Keyframe(values[i], values[i + 1]);
        }

        AnimationCurve curve = new AnimationCurve(keys);

        for (int i = 0; i < curve.length; i++)
        {
            AnimationUtility.SetKeyLeftTangentMode(curve, i, AnimationUtility.TangentMode.Auto);
            AnimationUtility.SetKeyRightTangentMode(curve, i, AnimationUtility.TangentMode.Auto);
        }

        return curve;
    }

    private static void WireController(string controllerPath, string idlePath, string followPath, string attackPath)
    {
        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);
        AnimationClip idle = AssetDatabase.LoadAssetAtPath<AnimationClip>(idlePath);
        AnimationClip follow = AssetDatabase.LoadAssetAtPath<AnimationClip>(followPath);
        AnimationClip attack = AssetDatabase.LoadAssetAtPath<AnimationClip>(attackPath);

        if (controller == null || idle == null || follow == null || attack == null)
        {
            Debug.LogWarning($"Could not wire controller at {controllerPath}.");
            return;
        }

        foreach (ChildAnimatorState childState in controller.layers[0].stateMachine.states)
        {
            AnimatorState state = childState.state;

            switch (state.name)
            {
                case "Idle State":
                    state.motion = idle;
                    break;
                case "Following State":
                case "Walking State":
                    state.motion = follow;
                    break;
                case "Attack State":
                    state.motion = attack;
                    break;
            }
        }

        EditorUtility.SetDirty(controller);
    }
}
