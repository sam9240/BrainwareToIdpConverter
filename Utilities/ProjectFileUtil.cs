using System;
using System.Collections.Generic;
using SCBCdrPROJLib;

namespace InvoiceBA.ProjectFileUpgrade
{
    /// <summary>
    /// Stub implementation of ProjectFileUtil for development/testing
    /// In production, this would interact with the actual Brainware COM library
    /// All methods throw NotImplementedException as they require the COM library
    /// </summary>
    public class ProjectFileUtil : IProjectFileUtil
    {
        /// <summary>
        /// Load a Brainware Cedar project file
        /// </summary>
        /// <remarks>
        /// STUB: In production, this would call the Brainware COM library to load the .SDP file
        /// </remarks>
        public SCBCdrProject Get_LoadCedarProject(string filePath, CdrLoadMode loadMode)
        {
            throw new NotImplementedException(
                "COM library not available - stub implementation. " +
                "In production, this would load the Brainware SDP project file using the COM library.");
        }

        /// <summary>
        /// Get all root class names from the project
        /// </summary>
        /// <remarks>
        /// STUB: In production, this would extract class names from the loaded project
        /// </remarks>
        public List<string> GetAllClassNames(SCBCdrProject project)
        {
            throw new NotImplementedException(
                "COM library not available - stub implementation. " +
                "In production, this would retrieve all class names from the Brainware project.");
        }

        /// <summary>
        /// Get all field names for a specific class
        /// </summary>
        /// <remarks>
        /// STUB: In production, this would extract field definitions from the class
        /// </remarks>
        public List<string> GetAllFieldNames(SCBCdrProject project, string className)
        {
            throw new NotImplementedException(
                "COM library not available - stub implementation. " +
                $"In production, this would retrieve field names for class '{className}'.");
        }

        /// <summary>
        /// Get all subclasses (derived classes) for a specific class
        /// </summary>
        /// <remarks>
        /// STUB: In production, this would traverse the class hierarchy
        /// </remarks>
        public List<string> GetAllSubClassses(SCBCdrProject project, string className)
        {
            throw new NotImplementedException(
                "COM library not available - stub implementation. " +
                $"In production, this would retrieve subclasses for class '{className}'.");
        }

        /// <summary>
        /// Get the WinWrap script content for a specific class
        /// </summary>
        /// <remarks>
        /// STUB: In production, this would extract the WinWrap Basic script from the class
        /// </remarks>
        public string GetScriptPage(SCBCdrProject project, string className)
        {
            throw new NotImplementedException(
                "COM library not available - stub implementation. " +
                $"In production, this would retrieve the script for class '{className}'.");
        }
    }
}
