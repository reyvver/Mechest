using System;
using FSM.Runtime.Data;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace FSM.Editor.Nodes
{
    [Serializable]
    public class FSMStateNode : FSMNodeBase
    {
        public FSMStateData Data { get; private set; }
        public Port InputPort { get; private set; }

        public bool ConnectedToEntryNode
        {
            get
            {
                foreach (var edge in InputPort.connections)
                {
                    if (edge.output.node is FSMEntryPointNode)
                        return true;
                }

                return false;
            }
        }
        
        private IntegerField _idField;
        private ObjectField _dataField;

        public FSMStateNode(FSMStateData data) : base(Port.Capacity.Multi)
        {
            Data = data;
        }

        internal override void Draw()
        {
            title = Data == null ? "Empty" : Data.name;

            InputPort = CreatePort("Input", Direction.Input, Port.Capacity.Multi);
            inputContainer.Add(InputPort);

            AddDataRefReadonlyField();
            AddNameField();
            AddDataSerialisedField();
            RefreshExpandedState();
        }

        void AddDataRefReadonlyField()
        {
            _dataField= new ObjectField
            {
                label = "Data",
                objectType = typeof(FSMStateData),
                allowSceneObjects = false,
                value = Data,
            };
            
            _idField = new IntegerField
            {
                label = "ID",
                value = Id,
            };
            
            _dataField.SetEnabled(false);
            _idField.SetEnabled(false);
            
            extensionContainer.Add(_dataField);
            extensionContainer.Add(_idField);
        }

        void AddNameField()
        {
            var textField = new TextField("Name")
            {
                value = Data.name
            };
            
            textField.RegisterValueChangedCallback(evt =>
            {
                var newValue = evt.newValue;
                if (string.IsNullOrEmpty(newValue)) return;
                Data.name = newValue;
                title = newValue;
                AssetDatabase.Refresh();
            });
            
            extensionContainer.Add(textField);
        }

        void AddDataSerialisedField()
        {
            var serializedObject = new SerializedObject(Data);

            SerializedProperty property = serializedObject.GetIterator();

            property.NextVisible(true);
            do
            {
                if (property.name == "m_Script") continue;
                var uieDefaultProperty = new PropertyField(property);
    
                extensionContainer.Add(uieDefaultProperty);
            }
            while (property.NextVisible(false));

            extensionContainer.Bind(serializedObject);
        }

        internal override void SetId(int id)
        {
            base.SetId(id);
            _idField.value = id;
        }
    }
}