using System.Collections.Generic;
using SCBCdrPROJLib;

namespace InvoiceBA.ProjectFileUpgrade
{
    /// <summary>
    /// Interface for Brainware SDP project file operations
    /// In production, this wraps the Brainware COM library
    /// </summary>
    public interface IProjectFileUtil
    {
        /// <summary>
        /// Load a Brainware Cedar project file
        /// </summary>
        /// <param name="filePath">Path to the .SDP file</param>
        /// <param name="loadMode">Load mode (read-only or read-write)</param>
        /// <returns>Loaded Cedar project object</returns>
        SCBCdrProject Get_LoadCedarProject(string filePath, CdrLoadMode loadMode);

        /// <summary>
        /// Get all root class names from the project
        /// </summary>
        /// <param name="project">Cedar project object</param>
        /// <returns>List of class names</returns>
        List<string> GetAllClassNames(SCBCdrProject project);

        /// <summary>
        /// Get all field names for a specific class
        /// </summary>
        /// <param name="project">Cedar project object</param>
        /// <param name="className">Name of the class</param>
        /// <returns>List of field names</returns>
        List<string> GetAllFieldNames(SCBCdrProject project, string className);

        /// <summary>
        /// Get all subclasses (derived classes) for a specific class
        /// </summary>
        /// <param name="project">Cedar project object</param>
        /// <param name="className">Name of the parent class</param>
        /// <returns>List of subclass names</returns>
        List<string> GetAllSubClassses(SCBCdrProject project, string className);

        /// <summary>
        /// Get the WinWrap script content for a specific class
        /// </summary>
        /// <param name="project">Cedar project object</param>
        /// <param name="className">Name of the class</param>
        /// <returns>Script content as string</returns>
        string GetScriptPage(SCBCdrProject project, string className);
    }
}
