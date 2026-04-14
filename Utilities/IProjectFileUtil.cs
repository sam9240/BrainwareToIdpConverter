using System.Collections.Generic;
using SCBCdrPROJLib;

namespace InvoiceBA.ProjectFileUpgrade
{
    /// <summary>
    /// Interface for Brainware SDP project file operations
    /// Minimal interface for conversion - only methods actually used
    /// </summary>
    public interface IProjectFileUtil
    {
        /// <summary>
        /// Load a Brainware Cedar project file
        /// </summary>
        SCBCdrProject Get_LoadCedarProject(string filePath, CdrLoadMode loadMode);

        /// <summary>
        /// Get all root class names from the project
        /// </summary>
        List<string> GetAllClassNames(SCBCdrProject project);

        /// <summary>
        /// Get all field names for a specific class
        /// </summary>
        List<string> GetAllFieldNames(SCBCdrProject project, string className);

        /// <summary>
        /// Get all subclasses (derived classes) for a specific class (all descendants)
        /// </summary>
        List<string> GetAllSubClassses(SCBCdrProject project, string className);

        /// <summary>
        /// Get only direct (immediate) child classes for a specific class
        /// </summary>
        List<string> GetDirectSubClasses(SCBCdrProject project, string className);

        /// <summary>
        /// Get the WinWrap script content for a specific class
        /// </summary>
        string GetScriptPage(SCBCdrProject project, string className);
    }
}
