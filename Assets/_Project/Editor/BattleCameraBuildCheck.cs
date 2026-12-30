using System.Linq;
using CatsVsDemons.CameraSystem;
using CatsVsDemons.Player;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CatsVsDemons.Editor
{
    // Inspect Unity's imported objects, not just filenames: a stale script GUID is a missing component.
    public sealed class BattleCameraBuildCheck : IProcessSceneWithReport
    {
        public int callbackOrder => 25;

        public void OnProcessScene(Scene scene, BuildReport report)
        {
            if (report == null || !(scene.name == "Game" || scene.name == "Game_BambooGrove" ||
                scene.name == "Game_EclipseSanctuary")) return;
            var roots = scene.GetRootGameObjects();
            var players = roots.SelectMany(root => root.GetComponentsInChildren<KinPrototypeController>(true))
                .Where(player => player.isActiveAndEnabled).ToArray();
            var cameras = roots.SelectMany(root => root.GetComponentsInChildren<Camera>(true))
                .Where(camera => camera.CompareTag("MainCamera") && camera.isActiveAndEnabled).ToArray();
            if (players.Length != 1 || players[0].GetComponent<KinHealth>() == null)
                throw new BuildFailedException(scene.name + ": falta o Kin jogável com movimento e vida no mesmo objeto.");
            if (cameras.Length != 1 || !cameras[0].TryGetComponent<CameraModeController>(out var mode) || !mode.enabled)
                throw new BuildFailedException(scene.name + ": a câmera principal precisa do controlador de primeira pessoa ativo.");
        }
    }
}
