using LlamAcademy.LlamaScape.Ticker;

namespace LlamAcademy.LlamaScape.Editor
{
    public struct ActionsDisplay
    {
        public int ObjectId;
        public ActionType ActionType;
        public string ActionName;
        public string ObjectName;

        public ActionsDisplay(int objectId, ActionType actionType, string actionName, string objectName)
        {
            ObjectId = objectId;
            ActionType = actionType;
            ActionName = actionName;
            ObjectName = objectName;
        }
    }
}
