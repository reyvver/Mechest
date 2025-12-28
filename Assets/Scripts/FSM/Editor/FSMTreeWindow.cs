using System.Threading.Tasks;
using FSM.Editor.Utils;
using FSM.Runtime.Data;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

namespace FSM.Editor
{
    public class FSMTreeWindow : EditorWindow
    {
        private static FSMTreeWindow _instance;
        private static FSMLoadSaveUtility _loadSaveUtility;
        private FSMSearchWindow _searchWindow;
        private FSMGraphView _graph;
        private Vector2 _mousePosition;
        
        public static void Open(FSMDataObject dataObject)
        {
            if (_instance != null) _instance.CloseWindow();
            _instance = GetWindow<FSMTreeWindow>();
            _instance.LoadData(dataObject);
        }
        
        void LoadData(FSMDataObject dataObject)
        {
            AddGraph();
            AddSearchWindow();
            
            titleContent.text = dataObject.name;
            _loadSaveUtility = new FSMLoadSaveUtility(_graph, dataObject);
        }
        
        private void CloseWindow()
        {
            if (_searchWindow) 
                DestroyImmediate(_searchWindow);
            Close();
        }
        
        void AddGraph()
        {
            var graphView = new FSMGraphView();
            graphView.StretchToParentSize();
            _graph = graphView;
            _graph.graphViewChanged += AutoSave;
            rootVisualElement.Add(_graph);
        }

        void AddSearchWindow()
        {
            _searchWindow = CreateInstance<FSMSearchWindow>();
            _searchWindow.OnCreateNewState = InvokeCreateNewState;
            _graph.nodeCreationRequest = context =>
            {
                _mousePosition = rootVisualElement.ChangeCoordinatesTo(rootVisualElement.parent, context.screenMousePosition - position.position);
                SearchWindow.Open(new SearchWindowContext(context.screenMousePosition), _searchWindow);
            };
        }
        
        private GraphViewChange AutoSave(GraphViewChange state)
        {
            _loadSaveUtility?.RemoveNodes(state.elementsToRemove);
            AutoSaveAsync();
            return state;
        }
        
        private static async void AutoSaveAsync()
        {
            await Task.Delay(1000);
            _loadSaveUtility?.Save();
        }

        private void OnDisable()
        {
            if (_graph == null) return;
            _graph.graphViewChanged -= AutoSave;
            rootVisualElement.Remove(_graph);
        }
        
        void InvokeCreateNewState(object o)
        { 
            var graphMousePosition = _graph.contentViewContainer.WorldToLocal(_mousePosition);
            _loadSaveUtility.TryCreateAt(o, graphMousePosition);
            AutoSaveAsync();
        }
    }
}