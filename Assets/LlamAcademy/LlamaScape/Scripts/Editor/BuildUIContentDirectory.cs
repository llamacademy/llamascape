using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace LlamAcademy.LlamaScape.Editor
{
    public static class BuildUIContentDirectory
    {
        [MenuItem("Build/Content Directories/UI Content")]
        public static void Build()
        {
            BuildContentDirectoryParameters parameters = new()
            {
                outputPath = "Builds/UIContent",
                rootAssetPaths = new[]
                {
                    "Assets/LlamAcademy/LlamaScape/Content Directories/UIContentRootAsset.asset"
                },
                options = BuildContentOptions.None,
            };

            BuildReport report = BuildPipeline.BuildContentDirectory(parameters);
            if (report.summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"UI Content directory built to: {parameters.outputPath}");
            }
            else
            {
                Debug.LogError($"Failed to build UI Content directory: {report.summary.result}");
                foreach (BuildStep step in report.steps)
                {
                    foreach (BuildStepMessage message in step.messages)
                    {
                        switch (message.type)
                        {
                            case LogType.Error:
                            case LogType.Exception:
                                Debug.LogError(message.content);
                                break;
                            case LogType.Assert:
                                Debug.LogAssertion(message.content);
                                break;
                            case LogType.Warning:
                                Debug.LogWarning(message.content);
                                break;
                            case LogType.Log:
                                Debug.Log(message.content);
                                break;
                        }
                    }
                }
            }
        }
    }
}
