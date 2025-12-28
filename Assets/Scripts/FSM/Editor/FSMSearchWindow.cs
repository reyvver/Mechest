using System.Collections.Generic;
using FSM.Editor.Utils;
using FSM.Runtime.Data;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

namespace FSM.Editor
{
    public class FSMSearchWindow : ScriptableObject, ISearchWindowProvider
    {
        public CreateNewState OnCreateNewState;
        public delegate void CreateNewState(object o);
        
        public List<SearchTreeEntry> CreateSearchTree(SearchWindowContext context)
        {
            var searchTreeEntries = new List<SearchTreeEntry>()
            {
                new SearchTreeGroupEntry(new GUIContent("Create"))
            };
            searchTreeEntries.AddRange(GetAvailableStateTypes());
            return searchTreeEntries;
        }
        
        IEnumerable<SearchTreeEntry> GetAvailableStateTypes()
        {
            var types = TypeCache.GetTypesDerivedFrom<FSMStateData>();
            
            foreach (var type in types)
            {
                if (type.IsAbstract) continue;
                
                yield return new SearchTreeGroupEntry(new GUIContent(type.Name), 1); 
                yield return new SearchTreeEntry(new GUIContent("New"))
                {
                    level = 2,
                    userData = type
                };
                
                foreach (var asset in FSMDataObjectExtension.FindAssetsOfType(type))
                    yield return new SearchTreeEntry(new GUIContent(asset.name))
                    {
                        level = 2,
                        userData = asset
                    };
            }
        }
        
        public bool OnSelectEntry(SearchTreeEntry searchTreeEntry, SearchWindowContext context)
        {
            OnCreateNewState?.Invoke(searchTreeEntry.userData);
            return true;
        }
    }
}