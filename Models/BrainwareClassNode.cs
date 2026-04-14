using System;
using System.Collections.Generic;
using System.Linq;

namespace BrainwareToIdpConverter.Models
{
    public class BrainwareClassNode
    {
        public string Name { get; set; }
        public string OriginalPath { get; set; }
        public int Level { get; set; }
        public List<string> FieldNames { get; set; } = new List<string>();
        public List<BrainwareClassNode> Children { get; set; } = new List<BrainwareClassNode>();
        public BrainwareClassNode Parent { get; set; }

        /// <summary>
        /// Get the flattened name for IDP output
        /// Level 0-1: return Name
        /// Level 2+: return full path concatenated with underscores
        /// </summary>
        public string GetFlattenedName()
        {
            // For level 0-1: return Name as-is
            // For level 2+: return underscore-concatenated path from level 1 ancestor
            // (exclude root since parentClassId already captures the root relationship)
            if (Level <= 1)
            {
                return Name ?? string.Empty;
            }

            // Build path from level 1 ancestor to current node (exclude root)
            var pathParts = new List<string>();
            var current = this;
            while (current != null && current.Level >= 1)
            {
                if (!string.IsNullOrEmpty(current.Name))
                {
                    pathParts.Insert(0, current.Name);
                }
                current = current.Parent;
            }

            return string.Join("_", pathParts);
        }

        /// <summary>
        /// Get all fields including inherited from ancestors
        /// </summary>
        public List<string> GetInheritedFields()
        {
            var allFields = new Dictionary<string, int>(); // fieldName → order of first appearance

            // Walk from root to this node
            var pathNodes = new List<BrainwareClassNode>();
            var current = this;
            while (current != null)
            {
                pathNodes.Insert(0, current);
                current = current.Parent;
            }

            // Collect fields in order (child overrides parent)
            int order = 0;
            foreach (var node in pathNodes)
            {
                foreach (var fieldName in node.FieldNames ?? new List<string>())
                {
                    if (!allFields.ContainsKey(fieldName))
                    {
                        allFields[fieldName] = order++;
                    }
                }
            }

            // Return in order of first appearance
            return allFields.OrderBy(kvp => kvp.Value).Select(kvp => kvp.Key).ToList();
        }

        /// <summary>
        /// Get all descendant nodes (children, grandchildren, etc.)
        /// </summary>
        public List<BrainwareClassNode> GetAllDescendants()
        {
            var descendants = new List<BrainwareClassNode>();
            var visited = new HashSet<BrainwareClassNode>();
            CollectDescendants(this, descendants, visited);
            return descendants;
        }

        private void CollectDescendants(BrainwareClassNode node, List<BrainwareClassNode> descendants, HashSet<BrainwareClassNode> visited)
        {
            foreach (var child in node.Children)
            {
                if (visited.Add(child)) // Returns false if already visited
                {
                    descendants.Add(child);
                    CollectDescendants(child, descendants, visited);
                }
            }
        }

        /// <summary>
        /// Check if this node needs to be flattened (level 2+)
        /// </summary>
        public bool NeedsFlattening()
        {
            return Level >= 2;
        }
    }
}
