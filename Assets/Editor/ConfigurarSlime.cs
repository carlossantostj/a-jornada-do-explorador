
using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using System.Linq;

public class ConfigurarSlime
{
    [MenuItem("Tools/Configurar Slime Verde")]
    public static void Configurar()
    {
        string[] nomes = { "idle", "walk", "jump_fall", "hit", "death" };
        string pastaAnim = "Assets/Animations/Slime";

        if (!AssetDatabase.IsValidFolder(pastaAnim))
            AssetDatabase.CreateFolder("Assets/Animations", "Slime");

        AnimationClip[] clips = new AnimationClip[nomes.Length];

        for (int i = 0; i < nomes.Length; i++)
        {
            string pasta = "Assets/Sprites/Green_Slime/" + nomes[i];

            string caminho = AssetDatabase.FindAssets(
                "t:Texture2D", new[] { pasta })
                .Select(AssetDatabase.GUIDToAssetPath)
                .FirstOrDefault();

            if (string.IsNullOrEmpty(caminho))
            {
                Debug.LogError("Spritesheet não encontrada: " + nomes[i]);
                return;
            }

            Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath(caminho)
                .OfType<Sprite>()
                .OrderBy(s => s.name)
                .ToArray();

            if (sprites.Length == 0)
            {
                Debug.LogError("Spritesheet sem recortes: " + nomes[i]);
                return;
            }

            AnimationClip clip = new AnimationClip();
            clip.name = "Slime_" + nomes[i];
            clip.frameRate = 10;

            ObjectReferenceKeyframe[] frames =
                new ObjectReferenceKeyframe[sprites.Length];

            for (int f = 0; f < sprites.Length; f++)
            {
                frames[f] = new ObjectReferenceKeyframe
                {
                    time = f / 10f,
                    value = sprites[f]
                };
            }

            var binding = EditorCurveBinding.PPtrCurve(
                "", typeof(SpriteRenderer), "m_Sprite");

            AnimationUtility.SetObjectReferenceCurve(
                clip, binding, frames);

            AnimationClipSettings settings =
                AnimationUtility.GetAnimationClipSettings(clip);

            settings.loopTime = nomes[i] == "idle" ||
                                nomes[i] == "walk";

            AnimationUtility.SetAnimationClipSettings(clip, settings);

            string destino = pastaAnim + "/" + clip.name + ".anim";

            AssetDatabase.DeleteAsset(destino);
            AssetDatabase.CreateAsset(clip, destino);

            clips[i] = clip;
        }

        string caminhoController = pastaAnim + "/Slime.controller";
        AssetDatabase.DeleteAsset(caminhoController);

        AnimatorController controller =
            AnimatorController.CreateAnimatorControllerAtPath(
                caminhoController);

        controller.AddParameter(
            "andando", AnimatorControllerParameterType.Bool);

        var maquina = controller.layers[0].stateMachine;

        var idle = maquina.AddState("Idle");
        idle.motion = clips[0];
        maquina.defaultState = idle;

        var walk = maquina.AddState("Walk");
        walk.motion = clips[1];

        var jump = maquina.AddState("Jump_Fall");
        jump.motion = clips[2];

        var hit = maquina.AddState("Hit");
        hit.motion = clips[3];

        var death = maquina.AddState("Death");
        death.motion = clips[4];

        var ir = idle.AddTransition(walk);
        ir.hasExitTime = false;
        ir.duration = 0.1f;
        ir.AddCondition(AnimatorConditionMode.If, 0, "andando");

        var voltar = walk.AddTransition(idle);
        voltar.hasExitTime = false;
        voltar.duration = 0.1f;
        voltar.AddCondition(AnimatorConditionMode.IfNot, 0, "andando");

        GameObject inimigo = GameObject.Find("Inimigo");

        if (inimigo == null)
        {
            Debug.LogError("Objeto Inimigo não encontrado na cena.");
            return;
        }

        foreach (Transform filho in inimigo.transform.Cast<Transform>().ToArray())
            Object.DestroyImmediate(filho.gameObject);

        SpriteRenderer sr = inimigo.GetComponent<SpriteRenderer>();

        if (sr == null)
            sr = inimigo.AddComponent<SpriteRenderer>();

        sr.sprite = null;
        sr.color = Color.white;
        sr.sortingOrder = 1;

        Animator animator = inimigo.GetComponent<Animator>();

        if (animator == null)
            animator = inimigo.AddComponent<Animator>();

        animator.runtimeAnimatorController = controller;

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("Slime criado! Cinco animações foram configuradas.");
    }
}
