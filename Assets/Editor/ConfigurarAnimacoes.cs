
using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;

public class ConfigurarAnimacoes
{
    [MenuItem("Tools/Configurar Animacoes do Player")]
    public static void Configurar()
    {
        AnimationClip idle = BuscarAnimacao("Player_Idle");
        AnimationClip walk = BuscarAnimacao("Player_Walk");

        if (idle == null || walk == null)
        {
            Debug.LogError("Nao encontrei as animacoes Player_Idle e Player_Walk.");
            return;
        }

        GameObject player = GameObject.Find("Player");

        if (player == null)
        {
            Debug.LogError("Nao encontrei o objeto Player na cena.");
            return;
        }

        string caminho = AssetDatabase.GenerateUniqueAssetPath(
            "Assets/Animations/Player_Auto.controller"
        );

        AnimatorController controller =
            AnimatorController.CreateAnimatorControllerAtPath(caminho);

        controller.AddParameter("isWalking", AnimatorControllerParameterType.Bool);

        AnimatorStateMachine maquina = controller.layers[0].stateMachine;

        AnimatorState estadoIdle = maquina.AddState("Player_Idle");
        estadoIdle.motion = idle;

        AnimatorState estadoWalk = maquina.AddState("Player_Walk");
        estadoWalk.motion = walk;

        maquina.defaultState = estadoIdle;

        AnimatorStateTransition irAndar = estadoIdle.AddTransition(estadoWalk);
        irAndar.hasExitTime = false;
        irAndar.duration = 0;
        irAndar.AddCondition(AnimatorConditionMode.If, 0, "isWalking");

        AnimatorStateTransition parar = estadoWalk.AddTransition(estadoIdle);
        parar.hasExitTime = false;
        parar.duration = 0;
        parar.AddCondition(AnimatorConditionMode.IfNot, 0, "isWalking");

        Animator animator = player.GetComponent<Animator>();

        if (animator == null)
            animator = player.AddComponent<Animator>();

        animator.runtimeAnimatorController = controller;

        EditorUtility.SetDirty(animator);
        AssetDatabase.SaveAssets();

        Debug.Log("Animacoes configuradas com sucesso!");
    }

    private static AnimationClip BuscarAnimacao(string nome)
    {
        string[] resultados = AssetDatabase.FindAssets(nome + " t:AnimationClip");

        foreach (string resultado in resultados)
        {
            string caminho = AssetDatabase.GUIDToAssetPath(resultado);
            AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(caminho);

            if (clip != null && clip.name == nome)
                return clip;
        }

        return null;
    }
}
